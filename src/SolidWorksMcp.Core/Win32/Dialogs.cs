using System.Text.RegularExpressions;

namespace SolidWorksMcp.Core.Win32;

/// <summary>A button on a dialog.</summary>
public sealed record DialogButton(string Caption, int ControlId, bool Enabled, IntPtr Handle)
{
    /// <summary>S309: false for a check box, a radio button, a group box, and the part a control draws of itself.</summary>
    public bool Answers { get; init; } = true;
}

/// <summary>
/// How an answer is given (S309): <see cref="Click"/> true clicks the button's own window, false sends the dialog the
/// command <see cref="ControlId"/>. <see cref="Handle"/> is the button's window, zero for "ok"/"cancel" sent by id alone.
/// </summary>
public sealed record DialogPress(string Caption, int ControlId, IntPtr Handle, bool Click);

/// <summary>A visible top-level dialog window owned by the SOLIDWORKS process.</summary>
public sealed record DialogInfo(IntPtr Handle, string Title, string ClassName, string Text, IReadOnlyList<DialogButton> Buttons)
{
    /// <summary>The visible buttons without a caption (a toolbar button, an icon): never named, but they take a control id (S309).</summary>
    public IReadOnlyList<DialogButton> Unnamed { get; init; } = [];

    /// <summary>S309: true for a dialog that draws its content itself (DirectUI: a task dialog, a file dialog).</summary>
    public bool DrawsContent { get; init; }

    public string HandleHex => $"0x{Handle.ToInt64():X}";

    /// <summary>S240: a window with no title and no button is no dialog (nothing to read, nothing to answer).</summary>
    public bool IsPlaceholder => string.IsNullOrWhiteSpace(Title) && Buttons.Count == 0;

    public string Describe()
    {
        var buttons = string.Join(", ", Buttons.Select(b => b.Caption));
        var text = Text.Length > 300 ? Text[..300] + "…" : Text;
        return $"'{Title}'{(text.Length > 0 ? $": \"{text}\"" : "")} [buttons: {buttons}]";
    }
}

/// <summary>
/// An automatic answer the watchdog may give to a dialog while a specific operation runs.
/// <see cref="Button"/> is a caption (ampersands ignored, case-insensitive) or the special values "ok"/"cancel"
/// (sent as IDOK/IDCANCEL to a dialog that names no buttons, such as the owner-drawn Modify box).
/// </summary>
public sealed record DialogRule(string TitlePattern, string? TextPattern, string Button, string Reason, bool IsError = false)
{
    /// <summary>
    /// The <see cref="Button"/> that presses nothing: the watchdog brings SOLIDWORKS to the front while the dialog is up and
    /// no other rule of the call has answered a dialog yet (S285).
    /// </summary>
    public const string Front = "front";

    public bool BringsToFront => Button == Front;

    public bool Matches(DialogInfo dialog) =>
        Regex.IsMatch(dialog.Title, TitlePattern, RegexOptions.IgnoreCase) &&
        (TextPattern is null || Regex.IsMatch(dialog.Text, TextPattern, RegexOptions.IgnoreCase | RegexOptions.Singleline));
}

/// <summary>A dialog the watchdog answered automatically.</summary>
public sealed record HandledDialog(DialogInfo Dialog, DialogRule Rule, string Pressed, DateTime AtUtc);

/// <summary>
/// Win32 discovery of, and responses to, SOLIDWORKS dialogs. Needs no COM, so it works while the STA thread is blocked
/// by the very dialog being inspected.
/// </summary>
public static class Dialogs
{
    /// <summary>S240: <paramref name="dialogs"/> without the windows that are no dialog (<see cref="DialogInfo.IsPlaceholder"/>).</summary>
    public static IReadOnlyList<DialogInfo> Named(IEnumerable<DialogInfo> dialogs) => dialogs.Where(d => !d.IsPlaceholder).ToList();

    /// <summary>Visible top-level <c>#32770</c> dialogs of the given process.</summary>
    public static IReadOnlyList<DialogInfo> List(int processId)
    {
        var handles = new List<IntPtr>();
        NativeMethods.EnumWindows((h, _) =>
        {
            NativeMethods.GetWindowThreadProcessId(h, out uint pid);
            if (pid == (uint)processId && NativeMethods.IsWindowVisible(h) && NativeMethods.GetClass(h) == "#32770")
                handles.Add(h);
            return true;
        }, IntPtr.Zero);
        return handles.Select(Describe).ToList();
    }

    public static DialogInfo Describe(IntPtr dialog)
    {
        var texts = new List<string>();
        var buttons = new List<DialogButton>();
        var unnamed = new List<DialogButton>();
        bool drawsContent = false;
        NativeMethods.EnumChildWindows(dialog, (h, _) =>
        {
            if (!NativeMethods.IsWindowVisible(h)) return true;
            string cls = NativeMethods.GetClass(h);
            if (cls == "Button")
            {
                string caption = NativeMethods.GetTextSafe(h);
                (caption.Length > 0 ? buttons : unnamed).Add(
                    new DialogButton(caption.Replace("&", ""), NativeMethods.GetDlgCtrlID(h), NativeMethods.IsWindowEnabled(h), h)
                    {
                        Answers = Answers(NativeMethods.ButtonType(h), NativeMethods.GetParent(h) == dialog),
                    });
            }
            else if (cls == "DirectUIHWND") drawsContent = true;
            else if (cls is "Static" or "Edit" or "RichEdit20W" or "RICHEDIT50W")
            {
                string t = NativeMethods.GetTextSafe(h).Trim();
                if (t.Length > 0) texts.Add(t.Replace("\r\n", " ").Replace('\n', ' '));
            }
            return true;
        }, IntPtr.Zero);
        return new DialogInfo(dialog, NativeMethods.GetTextSafe(dialog), NativeMethods.GetClass(dialog),
            string.Join(" / ", texts), buttons) { Unnamed = unnamed, DrawsContent = drawsContent };
    }

    /// <summary>
    /// Whether a Button window of the BS_* kind <paramref name="type"/> answers its dialog: a push, split or command-link
    /// button, or an owner-drawn one that is the dialog's own (the Modify box's number field has one inside itself).
    /// </summary>
    public static bool Answers(int type, bool dialogsOwn) => type is 0x0 or 0x1 or 0xC or 0xD or 0xE or 0xF || (type == 0xB && dialogsOwn);

    /// <summary>
    /// The way to press <paramref name="button"/> (a caption, or "ok"/"cancel") on <paramref name="dialog"/>, and the caption
    /// really pressed; refused where it can't be told (S309). WM_COMMAND names a button by its control id alone, so a
    /// button whose id is 0 (all of a task dialog's: "Cancel" acted as "Save all") or another button's too is clicked
    /// through its own window. "ok"/"cancel" go by IDOK/IDCANCEL only to a dialog that names no button to answer it: on
    /// others that id is another button's, or acts as the default one ("ok" on that task dialog: "Save all").
    /// </summary>
    public static DialogPress Choose(DialogInfo dialog, string button)
    {
        string want = button.Replace("&", "").Trim();
        var named = dialog.Buttons.Where(b => string.Equals(b.Caption.Trim(), want, StringComparison.OrdinalIgnoreCase)).ToList();
        int Holders(int id) => dialog.Buttons.Concat(dialog.Unnamed).Count(b => (b.ControlId & 0xFFFF) == id);
        if (named.Count > 1)
            throw new SwException(ErrorCodes.InvalidArgument,
                $"Dialog '{dialog.Title}' has {named.Count} buttons '{named[0].Caption}'; which one is meant can't be told, so none was pressed.",
                "Ask the user to answer it in SOLIDWORKS.");
        if (named.Count == 1)
        {
            int id = named[0].ControlId & 0xFFFF;
            return new DialogPress(named[0].Caption, id, named[0].Handle, Click: id == 0 || Holders(id) > 1);
        }
        bool ok = want.Equals("ok", StringComparison.OrdinalIgnoreCase);
        if (ok || want.Equals("cancel", StringComparison.OrdinalIgnoreCase))
        {
            int id = ok ? NativeMethods.IDOK : NativeMethods.IDCANCEL;
            bool told = !dialog.DrawsContent && !dialog.Buttons.Any(b => b.Answers || (b.ControlId & 0xFFFF) == id) && Holders(id) <= 1;
            if (told) return new DialogPress(want.ToUpperInvariant(), id, IntPtr.Zero, Click: false);
        }
        throw new SwException(ErrorCodes.InvalidArgument,
            $"Dialog '{dialog.Title}' has no button '{button}'; none was pressed.",
            dialog.Buttons.Any(b => b.Answers) ? $"Buttons: {string.Join(", ", dialog.Buttons.Select(b => b.Caption))}."
            : dialog.DrawsContent ? "It draws its buttons itself, so they can't be read or pressed: ask the user to answer it in SOLIDWORKS."
            : "It names no buttons that answer it; 'ok' and 'cancel' can be tried.");
    }

    private static readonly string[] Destructive = ["don't save", "dont save", "do not save", "discard", "delete", "replace", "overwrite", "no to all"];

    /// <summary>
    /// Refuses, for dialog_respond without confirm, an answer that can discard the user's work: a caption that says so, "No" on
    /// a question about saving, and "No" on a question whose text can't be read (none, or drawn by the dialog itself: S309).
    /// </summary>
    public static void RefuseWithoutConfirm(DialogInfo dialog, string caption)
    {
        string want = caption.Replace('’', '\'').Trim().ToLowerInvariant();
        bool no = want == "no";
        bool discards = Destructive.Any(want.Contains) || (no && dialog.Text.Contains("save", StringComparison.OrdinalIgnoreCase));
        bool unread = string.IsNullOrWhiteSpace(dialog.Text) || dialog.DrawsContent;
        if (!discards && !(no && unread)) return;
        string says = dialog.Text.Length <= 200 ? dialog.Text : dialog.Text[..200] + "…";
        throw new SwException(ErrorCodes.InvalidArgument,
            $"'{caption}' on '{dialog.Title}' can discard the user's work " +
            (unread ? "(the dialog's text can't be read, so what it asks is not known)." : $"(dialog says: \"{says}\")."),
            unread ? "Ask the user to look at the dialog in SOLIDWORKS and say how to answer it; pass confirm=true only with their approval."
            : "Ask the user first; pass confirm=true only with their approval.");
    }

    /// <summary>
    /// Presses <paramref name="button"/> on <paramref name="dialog"/> the way <see cref="Choose"/> gives. Returns the caption
    /// that was pressed. The message is posted, never sent: the answer can put up the next modal dialog.
    /// </summary>
    public static string Press(DialogInfo dialog, string button) => Press(dialog, Choose(dialog, button));

    /// <summary>Presses what <see cref="Choose"/> gave for <paramref name="dialog"/>.</summary>
    public static string Press(DialogInfo dialog, DialogPress press)
    {
        // WM_COMMAND's wParam: BN_CLICKED (0) in the high word, control id in the low word; lParam: the button window (or zero).
        bool posted = press.Click
            ? NativeMethods.PostMessage(press.Handle, NativeMethods.BM_CLICK, IntPtr.Zero, IntPtr.Zero)
            : NativeMethods.PostMessage(dialog.Handle, NativeMethods.WM_COMMAND, press.ControlId, press.Handle);
        if (!posted) throw new SwException(ErrorCodes.Internal, "PostMessage to the dialog failed (it may have just closed).");
        return press.Caption;
    }

    /// <summary>True when the foreground window belongs to process <paramref name="processId"/>.</summary>
    public static bool ProcessInFront(int processId)
    {
        IntPtr front = NativeMethods.GetForegroundWindow();
        if (front == IntPtr.Zero) return false;
        NativeMethods.GetWindowThreadProcessId(front, out uint pid);
        return pid == (uint)processId;
    }

    /// <summary>
    /// S285: restores (when minimized) and activates the window that owns <paramref name="dialog"/> (SOLIDWORKS' main
    /// window), or the dialog itself when it has no owner. True when process <paramref name="processId"/> is in front after.
    /// </summary>
    public static bool BringOwnerToFront(DialogInfo dialog, int processId)
    {
        const uint GW_OWNER = 4;
        IntPtr owner = NativeMethods.GetWindow(dialog.Handle, GW_OWNER);
        IntPtr target = owner != IntPtr.Zero ? owner : dialog.Handle;
        if (NativeMethods.IsIconic(target)) NativeMethods.ShowWindow(target, NativeMethods.SW_RESTORE);
        NativeMethods.SetForegroundWindow(target);
        return ProcessInFront(processId);
    }

    /// <summary>True when the window still exists and is visible.</summary>
    public static bool IsOpen(IntPtr handle) => NativeMethods.IsWindow(handle) && NativeMethods.IsWindowVisible(handle);
}
