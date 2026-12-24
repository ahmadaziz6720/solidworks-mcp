using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>S182: the order a move of a feature is to give, and what it passes on the way.</summary>
public class FeatureOrderTests
{
    private static readonly string[] Tree = ["Boss1", "Cut1", "Mirror1", "Cut2"];

    [Theory]
    [InlineData("Cut2", "Mirror1", true, "Boss1,Cut1,Cut2,Mirror1", "Mirror1", true)]
    [InlineData("Cut2", "Boss1", false, "Boss1,Cut2,Cut1,Mirror1", "Cut1,Mirror1", true)]
    [InlineData("Boss1", "Mirror1", false, "Cut1,Mirror1,Boss1,Cut2", "Cut1,Mirror1", false)]
    [InlineData("Cut1", "Cut2", false, "Boss1,Mirror1,Cut2,Cut1", "Mirror1,Cut2", false)]
    [InlineData("Mirror1", "Cut2", true, "Boss1,Cut1,Mirror1,Cut2", "", false)] // already there
    [InlineData("Mirror1", "Cut1", false, "Boss1,Cut1,Mirror1,Cut2", "", false)]
    public void A_move_gives_the_order_and_names_what_it_passes(string moved, string target, bool before, string order, string passed, bool up)
    {
        var to = FeatureOrder.Moved(Tree, moved, target, before);
        Assert.Equal(order.Split(','), to);
        var way = FeatureOrder.Passed(Tree, to, moved);
        Assert.Equal(passed.Split(',', StringSplitOptions.RemoveEmptyEntries), way.Passed);
        Assert.Equal(up, way.Up);
    }

    [Fact]
    public void A_folder_holds_the_features_up_to_its_end_mark()
    {
        FeatureOrder.Row[] rows =
        [
            new("Boss1", false), new("Outer", true), new("Cut1", false), new("Inner", true), new("Cut2", false),
            new("Inner" + FeatureOrder.EndTag, true), new("Cut3", false), new("Outer" + FeatureOrder.EndTag, true), new("Cut4", false),
        ];
        Assert.Equal(new[] { null, "Outer", "Inner", "Outer", null },
            new[] { "Boss1", "Cut1", "Cut2", "Cut3", "Cut4" }.Select(n => FeatureOrder.FolderOf(rows, n)));
        Assert.Equal(new[] { "Boss1", "Cut1", "Cut2", "Cut3", "Cut4" }, FeatureOrder.Features(rows));
    }

    [Fact]
    public void A_place_is_named_by_the_feature_before_it()
    {
        Assert.Equal("first", FeatureOrder.Place(Tree, "Boss1"));
        Assert.Equal("after Cut1", FeatureOrder.Place(Tree, "Mirror1"));
    }
}
