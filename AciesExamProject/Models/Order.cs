namespace AciesExamProject.Models;

public class Order {
    public int Id { get; set; }
    public DateTime CreatedDate { get; set; }
    public bool Completed { get; set; }
    
    //Foreigns keys
    public string UserId { get; set; }
    public int? PackagePlanId { get; set; }

    //Reference navigation properties
        //public User User { get; set; }
    public PackagePlan? PackagePlan { get; set; }

    //Collection navigation properties
    public ICollection<Element> Elements { get; set; } = [];
}