namespace SolidWorksMcp.Core.Services;

/// <summary>
/// S182: where a feature stands in the tree and where a move is to put it, by name (feature names are unique). The rows are
/// the model history without the sketches features absorb; a folder is two rows, its own and its end mark's.
/// </summary>
internal static class FeatureOrder
{
    internal readonly record struct Row(string Name, bool Folder);

    /// <summary>What SOLIDWORKS adds to a folder's name for the row that ends it.</summary>
    internal const string EndTag = "___EndTag___";

    internal static List<string> Features(IEnumerable<Row> rows) => rows.Where(r => !r.Folder).Select(r => r.Name).ToList();

    /// <summary><paramref name="order"/> with <paramref name="moved"/> just before or after <paramref name="target"/>.</summary>
    internal static List<string> Moved(IReadOnlyList<string> order, string moved, string target, bool before)
    {
        var list = order.Where(n => n != moved).ToList();
        list.Insert(list.IndexOf(target) + (before ? 0 : 1), moved);
        return list;
    }

    /// <summary>The features <paramref name="moved"/> passes on its way from one order to the other, and whether it goes up.</summary>
    internal static (List<string> Passed, bool Up) Passed(IReadOnlyList<string> from, IReadOnlyList<string> to, string moved)
    {
        int a = from.ToList().IndexOf(moved), b = to.ToList().IndexOf(moved);
        return b < a ? (from.Skip(b).Take(a - b).ToList(), true) : (from.Skip(a + 1).Take(b - a).ToList(), false);
    }

    /// <summary>The innermost folder that holds <paramref name="name"/>, or null.</summary>
    internal static string? FolderOf(IEnumerable<Row> rows, string name)
    {
        var open = new Stack<string>();
        foreach (var r in rows)
        {
            if (!r.Folder)
            {
                if (r.Name == name) return open.Count > 0 ? open.Peek() : null;
            }
            else if (!r.Name.EndsWith(EndTag, StringComparison.Ordinal)) open.Push(r.Name);
            else if (open.Count > 0) open.Pop();
        }
        return null;
    }

    /// <summary>"after X", or "first" for the first feature of the history.</summary>
    internal static string Place(IReadOnlyList<string> order, string name)
    {
        int i = order.ToList().IndexOf(name);
        return i > 0 ? $"after {order[i - 1]}" : "first";
    }
}
