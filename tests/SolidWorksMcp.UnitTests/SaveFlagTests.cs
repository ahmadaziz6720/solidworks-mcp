using SolidWorksMcp.Core.Documents;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>
/// S251: a save flag set by a call of the server's that changes nothing it saves is named while the document stays dirty
/// and its update stamp reads as the call left it; a read that moved the stamp or may edit is not named.
/// </summary>
public class SaveFlagTests
{
    private const string Call = "asm_interference";

    [Fact]
    public void A_read_that_set_the_flag_without_moving_the_stamp_is_named()
    {
        var r = SaveFlag.AfterRead(null, held: false, dirtyBefore: false, stampBefore: 106, dirty: true, stamp: 106, Call, mayEdit: false);
        Assert.Equal((SaveFlag.Read(Call), 106), r);
        Assert.Contains(Call, SaveFlag.OnlyFrom(r, true, 106));
    }

    [Fact]
    public void A_read_that_moved_the_stamp_or_may_edit_or_left_it_clean_is_not_named()
    {
        Assert.Null(SaveFlag.AfterRead(null, false, false, 106, true, 107, Call, false)); // a rebuild inside it
        Assert.Null(SaveFlag.AfterRead(null, false, false, 106, true, 106, "vba_run", true));
        Assert.Null(SaveFlag.AfterRead(null, false, false, 106, false, 106, Call, false));
    }

    [Fact]
    public void A_flag_already_set_keeps_its_name_only_while_it_held()
    {
        (string, int)? held = (SaveFlag.Opened, 107);
        Assert.Equal(held, SaveFlag.AfterRead(held, held: true, dirtyBefore: true, 107, true, 107, Call, false));
        // Dirty at the start from something not on record (an edit): a read does not take it in.
        Assert.Null(SaveFlag.AfterRead(null, held: false, dirtyBefore: true, 107, true, 107, Call, false));
        Assert.Null(SaveFlag.AfterRead(held, held: false, dirtyBefore: true, 108, true, 108, Call, false));
    }

    [Fact]
    public void In_a_drawing_the_name_says_an_edit_since_is_not_ruled_out()
    {
        // S139: a drawing's edits leave its update stamp as it was, so the stamp cannot end the name there.
        var r = SaveFlag.AfterRead(null, false, false, 104, true, 104, "model_export", false, drawing: true);
        Assert.Contains("model_export", r!.Value.By);
        Assert.Contains("not ruled out", r.Value.By);
        Assert.DoesNotContain("not ruled out", SaveFlag.AfterRead(null, false, false, 104, true, 104, "model_export", false)!.Value.By);
    }

    [Fact]
    public void A_change_since_or_a_save_ends_the_name()
    {
        (string, int)? r = (SaveFlag.Read(Call), 106);
        Assert.Null(SaveFlag.OnlyFrom(r, dirty: true, stamp: 107)); // changed since
        Assert.Null(SaveFlag.OnlyFrom(r, dirty: false, stamp: 106)); // saved
        Assert.Null(SaveFlag.OnlyFrom(null, dirty: true, stamp: 106));
    }

    [Fact]
    public void A_switch_on_a_read_only_document_names_the_flag_it_set_and_takes_in_nobody_s_change()
    {
        string by = SaveFlag.Switch("config_activate", "a.SLDASM");
        Assert.Contains("config_activate", by);
        Assert.Contains("read-only", by);
        Assert.DoesNotContain("read-only", SaveFlag.Switch("model_export_all", "a.SLDASM", readOnly: false)); // S344
        // Clean before it: named by the stamp it left, which the switch itself moved.
        Assert.Equal((by, 110), SaveFlag.AfterSwitch(null, held: false, dirtyBefore: false, 106, dirty: true, 110, by));
        Assert.Null(SaveFlag.AfterSwitch(null, false, false, 106, dirty: false, 110, by));
        // Dirty before it from a change nobody named: a switch does not take it in, moved stamp or not.
        Assert.Null(SaveFlag.AfterSwitch(null, held: false, dirtyBefore: true, 106, true, 110, by));
        Assert.Null(SaveFlag.AfterSwitch((SaveFlag.Opened, 105), held: false, dirtyBefore: true, 106, true, 106, by));
        // Dirty by name before it: kept when the switch changed nothing, else this call's.
        (string, int)? opened = (SaveFlag.Opened, 106);
        Assert.Equal(opened, SaveFlag.AfterSwitch(opened, held: true, dirtyBefore: true, 106, true, 106, by));
        Assert.Equal((by, 110), SaveFlag.AfterSwitch(opened, held: true, dirtyBefore: true, 106, true, 110, by));
    }
}
