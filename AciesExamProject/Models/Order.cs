namespace AciesExamProject.Models;

public class Order {
    public int Id { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public bool Completed { get; set; } = false;

    //Foreigns keys
    public string UserId { get; set; }
    public int? PackagePlanId { get; set; }
    public string? StreetAddress { get; set; }
    public int? PostalCodeId { get; set; }

    //Reference navigation properties
    public PackagePlan? PackagePlan { get; set; }
    public PostalCode? PostalCode { get; set; }

    //Collection navigation properties
    public ICollection<Element> Elements { get; set; } = [];

    public OrderViewModel convertToViewModel(bool includeId) {
        OrderViewModel order = new() {
            CreatedDate = this.CreatedDate,
            Completed = this.Completed,
            UserId = this.UserId,
            PackagePlanId = this.PackagePlanId,
            StreetAddress = this.StreetAddress,
            PostalCode = this.PostalCode?.ZipCode,
            CityName = this.PostalCode?.CityName
        };

        if (includeId) {
            order.Id = this.Id;
        }

        return order;
    }
}