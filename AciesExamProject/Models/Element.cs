namespace AciesExamProject.Models;

public class Element {
    public int Id { get; set; }
    public double Height { get; set; }
    public double Width { get; set; }
    public double Length { get; set; }
    public double Weight { get; set; }
    public bool Rotatable { get; set; } = true;
    public bool SpecialElement { get; set; } = false;
    public string PalletType { get; set; }
    public int BatchNumber { get; set; }
    public bool IsGeometry { get; set; }
    public string Brand { get; set; }
    public int? SlotNumber { get; set; }

    //Foreign keys
    public int? PalletId { get; set; }
    public int OrderId { get; set; }

    //Reference navigation properties
    public Pallet? Pallet { get; set; }
    public Order Order { get; set; }

    public ElementViewModel convertToViewModel(bool includeId) {
        ElementViewModel element = new() {
            Height = this.Height,
            Width = this.Width,
            Length = this.Length,
            Weight = this.Weight,
            Rotatable = this.Rotatable,
            SpecialElement = this.SpecialElement,
            PalletType = this.PalletType,
            BatchNumber = this.BatchNumber,
            IsGeometry = this.IsGeometry,
            Brand = this.Brand,
            SlotNumber = this.SlotNumber,
            //Foreign keys
            PalletId = this.PalletId,
            OrderId = this.OrderId,
        };

        if (includeId) {
            element.Id = this.Id;
        }
        return element;
    }
}