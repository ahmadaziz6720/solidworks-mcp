namespace SolidWorksMcp.Core.Services;

/// <summary>
/// What a result says of the state a STEP export can leave SOLIDWORKS in (S336, S337): numbers in text read only up to the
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

    /// <summary>
    /// What a tool that met the state says once it is put back; null when it was not there, or stays (the tool then says what it
    /// says today). Hedged where it can't be read.
    /// </summary>
    public static string? Met(bool? cutBefore, bool? cutAfter, string? addin) => addin is null || cutBefore == false || cutAfter == true ? null
        : $"SOLIDWORKS {(cutBefore == true ? "read" : "may have read")} numbers in text only up to the decimal point, as a STEP export made in its window or by a macro leaves it; " +
          $"put back (the {addin} add-in loaded and unloaded again)";

    /// <summary>The warning for a file written as text while the state stayed, or may have (S338); null when numbers read right.</summary>
    public static string? CommaWarning(bool? cutAfter) => cutAfter == false ? null :
        (cutAfter == true
            ? "The file holds numbers with a decimal comma, which other programs refuse or read wrong: a STEP export left SOLIDWORKS writing them so, and that could not be put back"
            : "The file may hold numbers with a decimal comma, which other programs refuse or read wrong (SOLIDWORKS' number reading could not be read)") +
        ". Save the open documents, restart SOLIDWORKS and export again.";

    /// <summary>The warning where the state is still there after the cure, or may be; null when numbers read right.</summary>
    public static string? Warning(bool? cutAfter) => cutAfter == false ? null :
        (cutAfter == true
            ? "The file is written, but this STEP export left SOLIDWORKS reading numbers in text only up to the decimal point, and that could not be put back"
            : "The file is written, but this STEP export may have left SOLIDWORKS reading numbers in text only up to the decimal point (it could not be read)") +
        ": until it is restarted it refuses equations, applies database materials at 1 kg/m³ and gives library appearances wrong colors. " +
        "Save the open documents and restart SOLIDWORKS before equation_set or material_set.";
}
