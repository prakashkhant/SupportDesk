using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Incident
{
    [Key]
    public int IncidentId { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(100)]
    [MinLength(5)]
    public string? Title { get; set; }

    [Required(ErrorMessage = "Description is required")]
    [StringLength(500)]
    [MinLength(10)]
    public string? Description { get; set; }

    [Required]
    public string? Priority { get; set; }

    public string? Status { get; set; }

    public DateTime CreatedDate { get; set; }

    public int CreatedBy { get; set; }

    [ForeignKey("CreatedBy")]
    public virtual User? User { get; set; }

    public int? AssignedTo { get; set; }

    [ForeignKey("AssignedTo")]
    public virtual User? AssignedEmployee { get; set; }

    public string? ImagePath { get; set; }

    public virtual ICollection<IncidentMessage>? Messages { get; set; }
}