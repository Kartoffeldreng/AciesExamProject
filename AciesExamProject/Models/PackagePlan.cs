namespace AciesExamProject.Models;

public class PackagePlan {
    public int Id { get; set; }
    public DateTime CreatedDate { get; set; }
    public bool Completed { get; set; }

    //Collection navigation properties
    public ICollection<Order> Orders { get; set; } = [];
    public ICollection<Pallet> Pallets { get; set; } = [];

    //Reference navigation properties
    public Settings Settings { get; set; }

    public PackagePlanViewModel convertToViewModel(bool includeId) {
        PackagePlanViewModel packagePlan = new() {
            CreatedDate = this.CreatedDate,
            Completed = this.Completed
        };

        if (includeId) {
            packagePlan.Id = this.Id;
        }

        return packagePlan;
    }
}