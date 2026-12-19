namespace SolidWorksMcp.Core.Services;

/// <summary>
/// S188 (b): what a doc_open left, in a few words, for recentOps when its caller gave up before it ended and so never
/// read its result: the document it opened, or that none is open from it. Interop-free, for the offline tests.
/// </summary>
public static class OpenOutcome
{
    /// <param name="handle">The document the call reported (null when it failed).</param>
    /// <param name="title">Its title.</param>
    /// <param name="type">part, assembly or drawing.</param>
    /// <param name="alreadyOpen">It was open before the call.</param>
    /// <param name="stillOpen">That document is among SOLIDWORKS' open documents when the call ended.</param>
    /// <param name="leftOpen">A failed call: the documents open now that were not before it; null when they could not be read.</param>
    public static string Describe(string? handle, string? title, string? type, bool alreadyOpen, bool stillOpen, IReadOnlyList<string>? leftOpen)
    {
        if (handle is not null && stillOpen)
            return alreadyOpen ? $"{handle} '{title}' ({type}) was already open; it is the target" : $"opened {handle} '{title}' ({type}); it is the target";
        if (handle is not null) return $"no document is open from it: {handle} '{title}' was no longer open when it ended";
        if (leftOpen is null) return "it failed; which documents it left open could not be read (doc_list shows them)";
        return leftOpen.Count == 0 ? "no document is open from it" : $"it failed and left open {string.Join(", ", leftOpen)}";
    }
}
