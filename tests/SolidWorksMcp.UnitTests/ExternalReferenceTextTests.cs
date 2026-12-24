using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>S185: SOLIDWORKS' texts of external references, taken apart.</summary>
public class ExternalReferenceTextTests
{
    [Theory]
    [InlineData("Point1@Sketch2 of plate<1>", "C:\\a\\plate.SLDPRT", "Point1@Sketch2", "plate-1")]
    [InlineData("Face of sub<1>/plate<12>", "", "Face", "sub-1/plate-12")]
    [InlineData("SketchEntity of plate<1>", null, "SketchEntity", "plate-1")] // gone: no file is given
    [InlineData("Point1@Sketch1 of top", "C:\\a\\top.SLDASM", "Point1@Sketch1", null)] // the assembly's own sketch
    [InlineData("Point1@Sketch2 of box of tools<1>", "C:\\a\\box of tools.SLDPRT", "Point1@Sketch2", "box of tools-1")]
    [InlineData("Point1@Hole of lid of plate<1>", "C:\\a\\plate.SLDPRT", "Point1@Hole of lid", "plate-1")]
    [InlineData("Point1@Sketch1  of  Boss-Extrude1 of plate<1>", "C:\\a\\plate.SLDPRT", "Point1@Sketch1", "plate-1")] // an absorbed sketch
    [InlineData("Face von plate<1>", "C:\\a\\plate.SLDPRT", "Face von plate<1>", null)] // another UI language stays whole
    public void An_entity_and_its_component(string text, string? file, string entity, string? component) =>
        Assert.Equal((entity, component), ExternalReferenceText.Split(text, file));

    [Fact]
    public void Statuses_as_observed()
    {
        Assert.Equal(["broken", "locked", "status 2", "in_context", "out_of_context", "dangling"], Enumerable.Range(0, 6).Select(ExternalReferenceText.StatusName));
    }

    [Fact]
    public void A_lock_changes_what_is_not_locked_and_an_unlock_what_is_and_neither_a_broken_one()
    {
        Assert.Equal([false, false, true, true, true, true], Enumerable.Range(0, 6).Select(s => ExternalReferenceText.LockDiffers(s, on: true)));
        Assert.Equal([false, true, false, false, false, false], Enumerable.Range(0, 6).Select(s => ExternalReferenceText.LockDiffers(s, on: false)));
    }

    [Fact]
    public void What_a_deleted_component_or_feature_takes()
    {
        Assert.True(ExternalReferenceText.Within("sub-1/plate-1", "sub-1"));
        Assert.True(ExternalReferenceText.Within("Plate-1", "plate-1"));
        Assert.False(ExternalReferenceText.Within("sub-10/plate-1", "sub-1"));
        Assert.False(ExternalReferenceText.Within(null, "sub-1"));
        Assert.True(ExternalReferenceText.OnFeature("Point1@Sketch2", "Sketch2"));
        Assert.False(ExternalReferenceText.OnFeature("Point1@Sketch21", "Sketch2"));
        Assert.False(ExternalReferenceText.OnFeature("Face", "Boss-Extrude1"));
        Assert.Equal("my-plate", ExternalReferenceText.PartOf("sub-1/my-plate-3"));
    }

    [Fact]
    public void The_review_counts_them_with_why_some_are_out_of_context()
    {
        ExternalReferenceInfo R(string status, string? note = null) => new() { Entity = "Face", Status = status, Note = note };
        Assert.Equal("7 external reference(s): 4 in context, 1 locked, 2 out of context ('a.SLDASM' is not open)",
            ExternalReferenceText.Counted([new() { Entity = "Edge", Status = "in_context", Count = 4 }, R("out_of_context", "'a.SLDASM' is not open"), R("locked"), R("out_of_context", "'a.SLDASM' is not open")]));
    }
}
