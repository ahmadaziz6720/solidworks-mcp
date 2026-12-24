namespace SolidWorksMcp.Core.Services;

/// <summary>The name each model's files get in a release package, no two the same (S348). Interop-free.</summary>
internal static class PackageNames
{
    /// <summary>
    /// The base names as they are where only one model has it. Of several with one (a part and its assembly, or files of two
    /// folders) the first part keeps it, with no part the first assembly; another assembly gets "_asm", another part "_2",
    /// "_3", …, passing over a name some other model has. The same models in the same order get the same names again.
    /// </summary>
    public static string[] Of(IReadOnlyList<(string Name, bool IsPart)> models)
    {
        var names = models.Select(m => m.Name).ToArray();
        var taken = new HashSet<string>(names, StringComparer.OrdinalIgnoreCase);
        foreach (var same in Enumerable.Range(0, models.Count).GroupBy(i => models[i].Name, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1))
        {
            int keeps = same.Where(i => models[i].IsPart).DefaultIfEmpty(same.First()).First();
            foreach (int i in same.Where(i => i != keeps))
            {
                string stem = models[i].IsPart ? models[i].Name : $"{models[i].Name}_asm";
                string name = stem;
                for (int n = 2; !taken.Add(name); n++) name = $"{stem}_{n}";
                names[i] = name;
            }
        }
        return names;
    }
}
