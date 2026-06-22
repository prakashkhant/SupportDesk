using System.ComponentModel.DataAnnotations;

public class ServiceCategory
{
    [Key]   // ✅ ADD THIS
    public int CategoryId { get; set; }

    public string CategoryName { get; set; }

    public ICollection<Service> Services { get; set; }
}