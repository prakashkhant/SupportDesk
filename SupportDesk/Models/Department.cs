using System.ComponentModel.DataAnnotations;

public class Department
{
    [Key]
    public int DepartmentId { get; set; }

    [Required]
    public string DepartmentName { get; set; }

    public virtual ICollection<User> Users { get; set; }
        = new List<User>();
}