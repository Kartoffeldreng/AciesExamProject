namespace AciesExamProject.Models;

public class Settings {
    public int Id { get; set; }
    public int MaxLayers { get; set; }
    public int MaxSpaces { get; set; }
    public double MaxRotatableWeight { get; set; }
    public double HeightWidthFactor { get; set; }
    public double HeightWidthFactorSingleElement { get; set; }
    public double MaxStackingHeight { get; set; }
    public double EndPlateAddition { get; set; }
    public double MaxElementStackingWeight { get; set; }
    public bool AllowRotateGeometryOverMaxHeight { get; set; }

    //Foreign keys
    public int? PackagePlanId { get; set; }

    //Reference navigation properties
    public PackagePlan? PackagePlan { get; set; } = null;
}