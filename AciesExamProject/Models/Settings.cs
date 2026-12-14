namespace AciesExamProject.Models;

public class Settings {
    public int Id { get; set; }
    public int MaxLayers { get; set; }
    public int MaxSpaces { get; set; }
    public double MaxRotatableWeight { get; set; }
    public double MaxStackingHeight { get; set; }
    public double EndPlateAddition { get; set; }
    public double MaxElementStackingWeight { get; set; }

    //Foreign keys
    public int? PackagePlanId { get; set; }

    //Reference navigation properties
    public PackagePlan? PackagePlan { get; set; } = null;

    public SettingsViewModel convertToViewModel (bool includeId) {
        SettingsViewModel settings = new() {
            MaxLayers = this.MaxLayers,
            MaxSpaces = this.MaxSpaces,
            MaxRotatableWeight = this.MaxRotatableWeight,
            MaxStackingHeight = this.MaxStackingHeight,
            EndPlateAddition = this.EndPlateAddition,
            MaxElementStackingWeight = this.MaxElementStackingWeight
        };

        if(includeId) {
            settings.Id = this.Id;
        }

        return settings;
    }
}