using System.Globalization;
using System.Text.RegularExpressions;

namespace SolidWorksMcp.Core.Services;

// Interop-free half of the cut-list checks of drw_table_add and model_cut_list (linked into the offline unit tests).

/// <summary>
/// S284: cut-list values SOLIDWORKS resolved in metres. A weldment's cut-list properties are linked to the profile's
/// dimensions and the member lengths; a SOLIDWORKS process can come to resolve such links in metres, written as a raw
/// double with 16 decimals ("0,2100000000000000" for 210 mm) in a part of mm units, until it is restarted (S72's
/// linked property in metres). The same part reads mm in a fresh process once its cut list is updated. A number with
/// 12 or more decimals is taken for such a value: one typed in or formatted by a document has far fewer.
/// </summary>
internal static class MetreText
{
    private static readonly Regex Raw = new(@"(?<![\d.,])\d{1,4}[.,](\d{12,})(?![\d.,])", RegexOptions.CultureInvariant);

    /// <summary>
    /// S288: the values of cut-list properties to check for metres. An angle property (ANGLE1, ANGLE2, ...) is left out:
    /// SOLIDWORKS gives it in radians as a raw double ("0,7853981633974482" is 45 degrees), which is no length.
    /// </summary>
    public static IEnumerable<string> PropertyValues(IReadOnlyDictionary<string, string> properties) =>
        properties.Where(p => !p.Key.StartsWith("ANGLE", StringComparison.OrdinalIgnoreCase)).Select(p => p.Value);

    /// <summary>A warning naming the texts that hold a value in metres, its millimetres and <paramref name="fix"/>; null when none does.</summary>
    public static string? Warning(IEnumerable<string?> texts, string what, string fix)
    {
        int count = 0;
        Match? first = null;
        foreach (var t in texts)
        {
            if (string.IsNullOrEmpty(t)) continue;
            var m = Raw.Match(t);
            if (!m.Success) continue;
            count++;
            first ??= m;
        }
        if (first is null) return null;
        string v = first.Value;
        double mm = double.Parse(v.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture) * 1000;
        return $"{count} {what} read in metres with {first.Groups[1].Length} decimals ('{v}' is {mm.ToString("0.###", CultureInfo.InvariantCulture)} mm): " +
               "SOLIDWORKS resolved the weldment's cut-list properties in metres, as a SOLIDWORKS process can come to do until it is " +
               $"restarted. To have them in mm: {fix}";
    }
}
