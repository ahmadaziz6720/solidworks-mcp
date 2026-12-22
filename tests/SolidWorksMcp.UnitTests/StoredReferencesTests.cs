using System.IO.Compression;
using System.Text;
using SolidWorksMcp.Core.Files;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>
/// S211: the paths an assembly's file stores, and which file SOLIDWORKS loads for one with nothing open. The search cases are the
/// ones probed on SOLIDWORKS 2023 SP3 (2026-12-23), their outcome included.
/// </summary>
public class StoredReferencesTests
{
    private static byte[] Text(string s) => [0xFF, 0xFE, 0xFF, .. s.Length < 255 ? new[] { (byte)s.Length } : [0xFF, (byte)s.Length, (byte)(s.Length >> 8)], .. Encoding.Unicode.GetBytes(s)];

    private static byte[] Record(string name, byte[] content, int? size = null)
    {
        var to = new MemoryStream();
        using (var d = new DeflateStream(to, CompressionLevel.Optimal, leaveOpen: true)) d.Write(content);
        byte[] n = [.. Encoding.ASCII.GetBytes(name).Select(b => (byte)((b << 4) | (b >> 4)))];
        return [0x14, 0, 6, 0, 8, 0, 1, 2, 3, 4, 9, 9, 9, 9, .. BitConverter.GetBytes((int)to.Length), .. BitConverter.GetBytes(size ?? content.Length), .. BitConverter.GetBytes(n.Length), .. n, .. to.ToArray()];
    }

    [Fact]
    public void The_paths_are_read_from_the_stream_that_holds_them_past_records_that_only_look_like_it()
    {
        string deep = @"C:\" + string.Join(@"\", Enumerable.Repeat("a long folder name", 16)) + @"\far.SLDPRT";
        byte[] stream = [7, 0, 0, .. Text("Default"), .. Text(@"C:\jobs\one\plate.SLDPRT"), 1, 0, .. Text("plate"), .. Text(deep), .. Text("loose.sldprt"), .. Text(@"C:\jobs\one\top.SLDASM")];
        byte[] other = [.. Text(@"C:\old\plate.SLDPRT")];
        byte[] file = [1, 2, 3, .. Record("swXml", other), .. Record("Header2", other, size: 999), .. Record("Header2", stream), .. Record("Preview", other)];
        Assert.Equal([@"C:\jobs\one\plate.SLDPRT", deep, @"C:\jobs\one\top.SLDASM"], StoredReferences.Parse(file));
        Assert.Null(StoredReferences.Parse(Record("Preview", stream)));
        Assert.Null(StoredReferences.Parse([]));
        Assert.Null(StoredReferences.Parse(file.AsSpan(0, 90)));
        Assert.Null(StoredReferences.Read(@"C:\no such folder\none.sldasm"));
    }

    private const string Stored = @"C:\O\lib\bolt.sldprt", Assembly = @"C:\w\C\asm.sldasm";

    [Theory]
    [InlineData(@"C:\w\C\lib\bolt.sldprt", @"C:\w\bolt.sldprt")]
    [InlineData(@"C:\w\C\bolt.sldprt", @"C:\w\C\lib\bolt.sldprt", Stored)]
    [InlineData(@"C:\w\C\O\lib\bolt.sldprt", @"C:\w\lib\bolt.sldprt")]
    [InlineData(@"C:\w\C\lib\bolt.sldprt", @"C:\w\C\O\lib\bolt.sldprt")]
    [InlineData(@"C:\w\lib\bolt.sldprt", @"C:\w\O\lib\bolt.sldprt", @"C:\w\bolt.sldprt", Stored)]
    [InlineData(@"C:\w\O\lib\bolt.sldprt", @"C:\lib\bolt.sldprt", Stored)]
    [InlineData(@"C:\lib\bolt.sldprt", Stored)]
    [InlineData(Stored, @"C:\w\bolt.sldprt", @"C:\bolt.sldprt")]
    public void The_file_an_assembly_loads_with_nothing_open_is_the_one_SOLIDWORKS_took(string taken, params string[] alsoThere)
    {
        bool Exists(string p) => alsoThere.Append(taken).Contains(p, StringComparer.OrdinalIgnoreCase);
        Assert.Null(StoredReferences.InsteadOf(taken, Assembly, Stored, stands: false, Exists));
        Assert.Equal(taken, StoredReferences.InsteadOf(@"D:\elsewhere\bolt.sldprt", Assembly, Stored, stands: true, Exists), ignoreCase: true);
    }

    [Fact]
    public void No_file_is_named_where_none_is_there_or_the_stored_one_is_loaded()
    {
        Assert.Null(StoredReferences.InsteadOf(@"D:\elsewhere\bolt.sldprt", Assembly, Stored, stands: false, _ => false));
        // The original's part shown by the original is right, a nearer one of the name or not; shown by a copy it is not.
        Assert.Null(StoredReferences.InsteadOf(Stored.ToUpperInvariant(), Assembly, Stored, stands: true, _ => true));
        Assert.Equal(@"C:\w\C\bolt.sldprt", StoredReferences.InsteadOf(Stored, Assembly, Stored, stands: false, _ => true));
        Assert.True(StoredReferences.Beneath(@"D:\std\Bolts\m3.sldprt", @"C:\x; d:\STD\"));
        Assert.False(StoredReferences.Beneath(@"D:\std2\m3.sldprt", @"C:\x;D:\std"));
        Assert.False(StoredReferences.Beneath(@"D:\std\m3.sldprt", ""));
    }

    [Fact]
    public void Many_files_give_one_warning_that_names_a_few()
    {
        var others = Enumerable.Range(1, 40).Select(i => new StoredReferences.Other($@"D:\b\p{i}.sldprt", $@"D:\a\p{i}.sldprt", @"D:\a\top.sldasm", i == 1, [$"p{i}-1", $"p{i}-2"])).ToList();
        string w = StoredReferences.Warning(others)!;
        Assert.Contains(@"'D:\b\p1.sldprt' instead of 'D:\a\p1.sldprt' ('p1-1' and 1 more)", w, StringComparison.Ordinal);
        Assert.Contains("and 37 more", w, StringComparison.Ordinal);
        Assert.InRange(w.Length, 1, 900);
        Assert.Null(StoredReferences.Warning([]));
        Assert.Contains("on purpose", StoredReferences.Issue(others[0]), StringComparison.Ordinal);
        Assert.DoesNotContain("on purpose", StoredReferences.Issue(others[1]), StringComparison.Ordinal);
    }
}
