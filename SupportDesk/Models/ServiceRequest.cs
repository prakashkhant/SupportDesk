using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class ServiceRequest
{
    [Key]
    public int RequestId { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    public int ServiceId { get; set; }

    [Required(ErrorMessage = "Description is required")]
    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    [MinLength(10, ErrorMessage = "Description must be at least 10 characters")]
    public string Description { get; set; }

    [Required]
    public string Status { get; set; } = "Pending";

    public DateTime CreatedDate { get; set; }

    public int? AssignedTo { get; set; }

    // Employee who created request
    public virtual User User { get; set; }

    // Assigned employee/manager
    [ForeignKey("AssignedTo")]
    public virtual User AssignedEmployee { get; set; }

    public virtual Service Service { get; set; }
}