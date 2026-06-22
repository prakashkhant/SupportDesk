using System.ComponentModel.DataAnnotations;

namespace SupportDesk.Models;

public class Leave
{
    [Key]
    public int LeaveId { get; set; }

    public int UserId { get; set; }

    [Required(ErrorMessage = "From Date is required")]
    public DateTime FromDate { get; set; }

    [Required(ErrorMessage = "To Date is required")]
    public DateTime ToDate { get; set; }

    [Required(ErrorMessage = "Reason is required")]
    [MinLength(5, ErrorMessage = "Reason minimum 5 characters")]
    public string? Reason { get; set; }

    // MAKE NULLABLE
    public string? Status { get; set; }

    public string? LeaveType { get; set; }

    public int? ApprovedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual User? User { get; set; }
}