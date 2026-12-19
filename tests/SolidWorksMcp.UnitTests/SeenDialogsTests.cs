using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Win32;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>S240: "Dialogs seen" in a TIMEOUT names a dialog, never a window with no title and no button.</summary>
public class SeenDialogsTests
{
    private static DialogButton Button(string caption) => new(caption, 2, true, new IntPtr(0x99));

    private static DialogInfo Window(long handle, string title, string text, params string[] buttons) =>
        new(new IntPtr(handle), title, "#32770", text, buttons.Select(Button).ToList());

    [Fact]
    public void A_window_with_no_title_and_no_button_is_left_out_beside_a_real_dialog()
    {
        var ctx = new OperationContext("face_list", null);
        ctx.RecordSeen(Window(0x10, "", "Title / Description / Button1 / Button2"));
        ctx.RecordSeen(Window(0x20, "Rebuild Errors", "Rebuild failed.", "Close"));

        var text = ctx.DescribeSeenDialogs();

        Assert.Contains("Rebuild Errors", text);
        Assert.DoesNotContain("Button1", text);
        Assert.DoesNotContain("''", text);
    }

    [Fact]
    public void Only_such_windows_seen_leave_no_Dialogs_seen_text()
    {
        var ctx = new OperationContext("face_list", null);
        ctx.RecordSeen(Window(0x10, "", "Title / Description / Button1 / Button2"));

        Assert.Equal("", ctx.DescribeSeenDialogs());
    }

    [Fact]
    public void The_dialogs_sw_status_and_dialog_list_read_leave_out_such_a_window()
    {
        var placeholder = Window(0x10, "", "Title / Description / Button1 / Button2");
        var real = Window(0x20, "Rebuild Errors", "Rebuild failed.", "Close");

        var kept = Dialogs.Named([placeholder, real]);

        Assert.Equal([real], kept);
        Assert.True(placeholder.IsPlaceholder);
        Assert.False(real.IsPlaceholder);
    }

    [Theory]
    [InlineData("", "Close")]            // no title but a button: a dialog
    [InlineData("Warning", null)]        // a title but no button: a dialog
    public void A_window_with_a_title_or_a_button_is_still_named(string title, string? button)
    {
        var ctx = new OperationContext("face_list", null);
        ctx.RecordSeen(button is null ? Window(0x30, title, "x") : Window(0x30, title, "x", button));

        Assert.StartsWith(" Dialogs seen: ", ctx.DescribeSeenDialogs());
    }
}
