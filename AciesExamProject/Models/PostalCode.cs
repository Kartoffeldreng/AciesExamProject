namespace AciesExamProject.Models;

public class PostalCode
{
    public int Id { get; set; }
    public string ZipCode { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;

    public ICollection<Order> Orders { get; set; } = [];
}
