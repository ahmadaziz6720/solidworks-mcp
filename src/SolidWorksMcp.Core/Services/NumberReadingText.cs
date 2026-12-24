namespace SolidWorksMcp.Core.Services;

/// <summary>
/// What a STEP export's result says of the state it can leave SOLIDWORKS in (S336): numbers in text read only up to the
/// decimal point. Interop-free; the reading and the cure are NumberReading's.
/// </summary>
internal static class NumberReadingText
{
    /// <summary>
    /// Whether to put the number reading back: when it reads cut, and when it can't be read (<paramref name="cut"/> null) on a
    /// system whose decimal separator is not a point.
    /// </summary>
    public static bool NeedsCure(bool? cut, string decimalSeparator) => cut ?? decimalSeparator != ".";

    /// <summary>The check for the result once the cure ran and held; null otherwise (see <see cref="Warning"/>).</summary>
    public static string? Check(bool? cutAfter, string? addin) => cutAfter == false && addin is not null
        ? $"SOLIDWORKS read numbers only up to the decimal point after the STEP export; put back (the {addin} add-in loaded and unloaded again)"
        : null;

    /// <summary>The warning where the state is still there after the cure, or may be; null when numbers read right.</summary>
    public static string? Warning(bool? cutAfter) => cutAfter == false ? null :
        (cutAfter == true
            ? "The file is written, but this STEP export left SOLIDWORKS reading numbers in text only up to the decimal point, and that could not be put back"
            : "The file is written, but this STEP export may have left SOLIDWORKS reading numbers in text only up to the decimal point (it could not be read)") +
        ": until it is restarted it refuses equations, applies database materials at 1 kg/m³ and gives library appearances wrong colors. " +
        "Save the open documents and restart SOLIDWORKS before equation_set or material_set.";
}
