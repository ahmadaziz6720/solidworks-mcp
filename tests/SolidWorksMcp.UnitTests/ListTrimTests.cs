using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>S149 (b), (c): the filters and counts that keep sw_status, doc_list, asm_component_list and doc_rebuild short.</summary>
public class ListTrimTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("all")]
    public void No_filter_keeps_every_document(string? filter)
    {
        var f = ListTrim.DocFilter(filter);
        Assert.Null(f);
        Assert.True(ListTrim.Keeps(f, foreign: true, dirty: false));
    }

    [Theory]
    // filter, foreign, dirty, kept
    [InlineData("owned", false, false, true)]
    [InlineData("owned", true, true, false)]
    [InlineData("dirty", true, true, true)]
    [InlineData("dirty", false, false, false)]
    [InlineData("owned,dirty", true, true, true)]
    [InlineData("owned,dirty", false, false, true)]
    [InlineData("Dirty, Owned", true, false, false)]
    public void A_filter_keeps_the_server_s_or_the_unsaved_documents(string filter, bool foreign, bool dirty, bool kept) =>
        Assert.Equal(kept, ListTrim.Keeps(ListTrim.DocFilter(filter), foreign, dirty));

    [Fact]
    public void An_unknown_filter_is_refused()
    {
        var ex = Assert.Throws<SwException>(() => ListTrim.DocFilter("mine"));
        Assert.Equal(ErrorCodes.InvalidArgument, ex.Code);
        Assert.Contains("owned", ex.Hint);
    }

    [Fact]
    public void The_documents_not_listed_are_counted_and_doc_list_named()
    {
        Assert.Null(ListTrim.MoreOpenNote(0));
        Assert.Equal("31 more open (the user's, saved): doc_list lists them.", ListTrim.MoreOpenNote(31));
    }

    [Fact]
    public void The_documents_this_server_loaded_are_not_called_the_user_s()
    {
        // S282: two parts that the server's own read-only open of an assembly loaded read "the user's".
        Assert.Equal("2 more open (loaded by this server with the documents it opened, saved): doc_list lists them.",
            ListTrim.MoreOpenNote(2, loaded: 2));
        Assert.Equal("5 more open (3 the user's, 2 loaded by this server with the documents it opened, saved): doc_list lists them.",
            ListTrim.MoreOpenNote(5, loaded: 2));
        Assert.Equal("4 more open (the user's, saved): doc_list lists them.", ListTrim.MoreOpenNote(4, loaded: 0));
    }

    [Fact]
    public void Five_names_are_kept_of_a_long_list_and_a_short_one_whole()
    {
        Assert.Null(ListTrim.First([]));
        string[] three = ["a", "b", "c"];
        Assert.Equal(three, ListTrim.First(three));
        var many = Enumerable.Range(1, 100).Select(i => $"p{i}").ToList();
        Assert.Equal(["p1", "p2", "p3", "p4", "p5"], ListTrim.First(many));
    }

    [Theory]
    // name, prefix, unconstrained, fixed, constrained, kept
    [InlineData("bracket-1", null, false, false, "under", true)]
    [InlineData("bracket-1", "BRACK", false, false, "under", true)]
    [InlineData("frame-1", "brack", false, false, "under", false)]
    [InlineData("sub-1/bolt-2", "sub-1/", false, true, "fully", true)]
    [InlineData("bracket-1", null, true, false, "under", true)]
    [InlineData("bracket-1", null, true, false, "fully", false)]
    [InlineData("bracket-1", null, true, true, "fully", false)]
    [InlineData("bracket-1", null, true, true, null, false)]
    [InlineData("bracket-1", null, true, false, "over", true)]
    [InlineData("bracket-1", null, true, false, null, true)]
    [InlineData("frame-1", "brack", true, false, "under", false)]
    public void A_component_is_kept_by_its_name_prefix_and_when_not_fully_constrained(string name, string? prefix, bool unconstrained,
        bool isFixed, string? constrained, bool kept) =>
        Assert.Equal(kept, ListTrim.KeepsComponent(name, prefix, unconstrained, () => (isFixed, constrained)));

    [Fact]
    public void The_constrained_state_is_read_only_for_that_filter() =>
        Assert.True(ListTrim.KeepsComponent("a-1", "a", false, () => throw new InvalidOperationException("read")));

    [Fact]
    public void Status_that_ran_past_its_limit_says_what_it_skipped_not_TIMEOUT()
    {
        var timeout = new SwException(ErrorCodes.Timeout, "'sw_status' has been running for 15 s and exceeded its 15 s limit.", "Check dialog_list ...");
        string note = ListTrim.StatusSkipped(timeout);
        Assert.False(note.StartsWith("TIMEOUT", StringComparison.Ordinal), note);
        Assert.Contains("skipped", note);
        var busy = new SwException(ErrorCodes.Busy, "'sw_status' could not start within 20 s.");
        Assert.StartsWith("BUSY:", ListTrim.StatusSkipped(busy));
    }
}
