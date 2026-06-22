using System.ComponentModel.DataAnnotations;

public class Service
{
    [Key]
    public int ServiceId { get; set; }
    public string ServiceName { get; set; }
    public string Description { get; set; }

    public int? CategoryId { get; set; }   // NEW
    public ServiceCategory Category { get; set; }
}