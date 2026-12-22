using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>S282: messages that say whose a document is, or why a save flag stays, say what the record says.</summary>
public class OwnerWordingTests
{
    [Fact]
    public void A_refusal_of_a_document_opened_again_outside_says_so_not_that_the_server_did_not_open_it()
    {
        string text = OwnerWording.NotOwned("part1.SLDPRT", "D1", "owned");
        Assert.Equal("'part1.SLDPRT' (D1) was closed and opened again outside this server, so it is foreign now, no longer owned: " +
                     "this server won't modify it.", text);
        Assert.DoesNotContain("did not create or open", text);
        Assert.Contains("no longer adopted", OwnerWording.NotOwned("a", "D2", "adopted"));
    }

    [Fact]
    public void A_refused_discard_of_an_adopted_document_says_why()
    {
        Assert.Contains("a window this server did not open", OwnerWording.DiscardRefused("a.SLDPRT", usersWindow: true));
        Assert.Contains("unsaved changes this server did not make", OwnerWording.DiscardRefused("a.SLDPRT", usersWindow: false));
        Assert.Contains("doc_save", OwnerWording.DiscardHint);
    }

    [Fact]
    public void A_refused_close_of_a_document_the_server_loaded_says_why()
    {
        // S230
        Assert.Contains("a window this server did not open", OwnerWording.LoadedCloseRefused("a.SLDPRT", usersWindow: true));
        Assert.Contains("unsaved changes this server did not make", OwnerWording.LoadedCloseRefused("a.SLDPRT", usersWindow: false));
        Assert.Contains("the user's file", OwnerWording.LoadedNotSaved("a.SLDPRT"));
    }

    [Fact]
    public void What_a_run_closed_is_told_with_the_bound_document_first_and_five_others_by_name()
    {
        // S230
        Assert.Null(OwnerWording.ClosedInRun(null, []));
        Assert.Equal("'a' (D1), the document the run was bound to, was closed during the run.", OwnerWording.ClosedInRun("'a' (D1)", []));
        Assert.Equal("'a' (D1), the document the run was bound to, was closed during the run, and so were 'b' (D2).",
            OwnerWording.ClosedInRun("'a' (D1)", ["'b' (D2)"]));
        Assert.Equal("Closed during the run: 1, 2, 3, 4, 5 and 2 more.", OwnerWording.ClosedInRun(null, ["1", "2", "3", "4", "5", "6", "7"]));
        Assert.Contains("keeps its handle and its access (foreign)", OwnerWording.ReopenedInRun("'a' (D1)", "foreign"));
    }

    [Fact]
    public void A_refusal_of_the_user_s_own_document_keeps_its_words()
    {
        Assert.Equal("'a.SLDPRT' (D3) is a document this server did not create or open, so it won't modify it.",
            OwnerWording.NotOwned("a.SLDPRT", "D3", null));
    }

    [Fact]
    public void The_note_and_the_close_refusal_of_a_document_opened_again_outside_say_so_too()
    {
        // S286: doc_activate's note and doc_close's refusal worded as the refusal of a write is.
        string note = OwnerWording.ActivatedForeign("owned");
        Assert.Equal("Active and targeted for reading. It was closed and opened again outside this server, so it is foreign now, " +
                     "no longer owned: pass allowEdit=true (only if the user asked) to modify it.", note);
        Assert.DoesNotContain("the user's document", note);
        string refusal = OwnerWording.CloseRefused("a.SLDPRT", "owned");
        Assert.Equal("'a.SLDPRT' was closed and opened again outside this server, so it is foreign now, no longer owned: " +
                     "this server won't close it.", refusal);
        Assert.Contains("allowEdit=true", OwnerWording.CloseHint("owned"));
    }

    [Fact]
    public void The_note_and_the_close_refusal_of_the_user_s_own_document_keep_their_words()
    {
        Assert.Equal("Active and targeted for reading. It is the user's document: pass allowEdit=true (only if the user asked) to modify it.",
            OwnerWording.ActivatedForeign(null));
        Assert.Equal("'a.SLDPRT' is the user's document; the server doesn't close it.", OwnerWording.CloseRefused("a.SLDPRT", null));
        Assert.Equal("Leave it open, or ask the user to close it.", OwnerWording.CloseHint(null));
    }

    [Theory]
    // access, readOnly, file on disk, the reason's start (null: it may be saved again)
    [InlineData("owned", true, true, "it was opened read-only")]
    [InlineData("foreign", false, true, "it is the user's document")]
    [InlineData("adopted", false, true, "it is the user's document")]
    [InlineData("owned", false, false, "it has no file on disk")]
    [InlineData("owned", false, true, null)]
    public void Why_an_export_s_flag_stays(string access, bool readOnly, bool file, string? why)
    {
        string? got = OwnerWording.WhyNotSavedAgain(access, readOnly, file);
        if (why is null) Assert.Null(got);
        else Assert.StartsWith(why, got);
    }

    [Fact]
    public void The_export_names_the_flag_it_left_and_why()
    {
        string text = OwnerWording.FlagLeftByExport(OwnerWording.WhyNotSavedAgain("owned", true, true)!);
        Assert.StartsWith("left unsaved: SOLIDWORKS marked the drawing changed during the export", text);
        Assert.Contains("opened read-only, so this server cannot save it again", text);
        Assert.EndsWith("so it reads dirty", text);
    }

    [Fact]
    public void A_switch_on_a_read_only_document_says_what_stays_and_whose_the_figures_are()
    {
        // S250
        string cfg = OwnerWording.SwitchedReadOnly("Long", "'Long' was already active.");
        Assert.StartsWith("'Long' was already active. The document is open read-only: 'Long' stays active", cfg);
        string back = OwnerWording.FlattenedReadOnly(foldedBack: true, flat: true);
        Assert.StartsWith("The part is folded now", back);
        Assert.Contains("every later call read the folded part", back);
        Assert.Contains("still shows its flat pattern", OwnerWording.FlattenedReadOnly(false, true));
        Assert.Contains("it stays flat", OwnerWording.FlattenedReadOnly(null, true));
        Assert.Contains("it stays folded", OwnerWording.FlattenedReadOnly(null, false));
    }
}
