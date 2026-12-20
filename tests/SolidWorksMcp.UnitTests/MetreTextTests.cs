using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>
/// S284: a weldment's cut-list values that SOLIDWORKS resolved in metres, as a raw double with 16 decimals, in a part
/// of mm units. The state is SOLIDWORKS' and is not made on demand, so the rule is tested here.
/// </summary>
public class MetreTextTests
{
    private const string Fix = "restart SOLIDWORKS, update the part's cut list (model_cut_list update:true) and add the table again.";

    [Fact]
    public void Cells_in_metres_with_16_decimals_are_named_with_their_millimetres()
    {
        // The scenario's table: the description and the length cells in metres.
        string[] cells = ["1", "1", "TUBE, SQUARE 0,0200000000000000 X 0,0200000000000000 X 0,0020000000000000", "0,2100000000000000",
                          "2", "1", "TUBE, SQUARE 0,0200000000000000 X 0,0200000000000000 X 0,0020000000000000", "0,1100000000000000"];
        var w = MetreText.Warning(cells, "cell(s)", Fix);
        Assert.NotNull(w);
        Assert.StartsWith("4 cell(s) read in metres with 16 decimals ('0,0200000000000000' is 20 mm)", w);
        Assert.Contains("until it is restarted", w);
        Assert.EndsWith("To have them in mm: " + Fix, w);
    }

    [Fact]
    public void A_point_decimal_separator_is_read_too()
    {
        var w = MetreText.Warning(["0.2100000000000000"], "propert(ies)", "x");
        Assert.NotNull(w);
        Assert.Contains("('0.2100000000000000' is 210 mm)", w);
    }

    [Fact]
    public void Cells_in_millimetres_give_no_warning()
    {
        string[] cells = ["1", "2", "TUBE, SQUARE 20,00 X 20,00 X 2,00", "210", "130", "45°", "0,5", "12.125", "Material <not specified>", ""];
        Assert.Null(MetreText.Warning(cells, "cell(s)", Fix));
        Assert.Null(MetreText.Warning([], "cell(s)", Fix));
    }

    [Fact]
    public void Angle_properties_in_radians_are_not_counted_as_metres()
    {
        // S288: ANGLE1 and ANGLE2 hold radians (45 degrees is 0,785...), with 16 decimals as a raw double.
        var props = new Dictionary<string, string>
        {
            ["ANGLE1"] = "0,7853981633974482", ["ANGLE2"] = "0,0000000000000069", ["Angle3"] = "1.5707963267948966",
            ["LENGTH"] = "210", ["DESCRIPTION"] = "TUBE, SQUARE 20,00 X 20,00 X 2,00",
        };
        Assert.Null(MetreText.Warning(MetreText.PropertyValues(props), "name(s) or value(s)", Fix));

        // With a value in metres beside them only that one is counted.
        props["LENGTH"] = "0,2100000000000000";
        var w = MetreText.Warning(MetreText.PropertyValues(props), "name(s) or value(s)", Fix);
        Assert.NotNull(w);
        Assert.StartsWith("1 name(s) or value(s) read in metres with 16 decimals ('0,2100000000000000' is 210 mm)", w);
    }

    [Fact]
    public void Eleven_decimals_or_a_longer_integer_part_are_not_taken_for_metres()
    {
        // A value someone typed with many decimals stays below the rule; SOLIDWORKS' raw double has 16.
        Assert.Null(MetreText.Warning(["3,14159265358"], "cell(s)", "x"));
        Assert.Null(MetreText.Warning(["PART-20261220085932"], "cell(s)", "x"));
        Assert.NotNull(MetreText.Warning(["0,320000000000"], "cell(s)", "x"));
    }
}
