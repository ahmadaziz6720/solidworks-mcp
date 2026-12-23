namespace SolidWorksMcp.Core.Model;

/// <summary>One rename of feature_rename's <c>renames</c> (S149 (a)).</summary>
public sealed class FeatureRenameInput
{
    public required string Name { get; set; }

    public required string To { get; set; }
}
