using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>S348: no two models of a release package write the same file.</summary>
public class PackageNamesTests
{
    [Fact]
    public void Names_of_their_own_stay() =>
        Assert.Equal(["frame", "leg", "foot"], PackageNames.Of([("frame", false), ("leg", true), ("foot", true)]));

    [Fact]
    public void A_part_keeps_the_name_it_shares_with_its_assembly() =>
        Assert.Equal(["box_asm", "box", "lid"], PackageNames.Of([("box", false), ("box", true), ("lid", true)]));

    [Fact]
    public void Upper_and_lower_case_are_one_file() =>
        Assert.Equal(["Box_asm", "BOX"], PackageNames.Of([("Box", false), ("BOX", true)]));

    [Fact]
    public void Two_parts_or_two_assemblies_of_one_name_are_numbered() =>
        Assert.Equal(["a", "a_2", "a_3", "s", "s_asm", "s_asm_2"],
            PackageNames.Of([("a", true), ("a", true), ("a", true), ("s", false), ("s", false), ("s", false)]));

    [Fact]
    public void A_name_another_model_has_is_passed_over() =>
        Assert.Equal(["x_asm_2", "x", "x_asm", "x_3", "x_2"],
            PackageNames.Of([("x", false), ("x", true), ("x_asm", true), ("x", true), ("x_2", true)]));
}
