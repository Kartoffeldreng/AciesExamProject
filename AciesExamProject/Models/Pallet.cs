using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace AciesExamProject.Models;

public class Pallet {
    public int Id { get; set; }
    public double Height { get; set; }
    public double Length { get; set; }
    public double Width { get; set; }
    public double Weight { get; set; }
    public string Type { get; set; }
    public double MaxHeight { get; set; }
    public double MaxWeight { get; set; }
    public double ExcessLength { get; set; }
    public bool SpecialPallet { get; set; }
    public double SpaceBuffer { get; set; }
    public bool Active { get; set; }

    //Foreign keys
    public int? PackagePlanId { get; set; }

    //Reference navigation properties
    public PackagePlan? PackagePlan { get; set; }

    //Collection navigation properties
    public ICollection<Element> Elements { get; set; } = [];

    public PalletViewModel convertToViewModel (bool includeId) {
        PalletViewModel pallet = new() {
            Height = this.Height,
            Length = this.Length,
            Width = this.Width,
            Weight = this.Weight,
            Type = this.Type,
            MaxHeight = this.MaxHeight,
            MaxWeight = this.MaxWeight,
            ExcessLength = this.ExcessLength,
            SpecialPallet = this.SpecialPallet,
            SpaceBuffer = this.SpaceBuffer,
            Active = this.Active,
            PackagePlanId = this.PackagePlanId
        };

        if(includeId) {
            pallet.Id = this.Id;
        }

        return pallet;
    }
}