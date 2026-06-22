using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class IncidentMessage
{
    [Key]
    public int MessageId { get; set; }

    public int IncidentId { get; set; }

    [ForeignKey("IncidentId")]
    public virtual Incident? Incident { get; set; }

    public int SenderId { get; set; }

    [ForeignKey("SenderId")]
    public virtual User? Sender { get; set; }

    [Required(ErrorMessage = "Message is required")]
    [StringLength(300, ErrorMessage = "Message cannot exceed 300 characters")]
    [MinLength(1, ErrorMessage = "Message cannot be empty")]
    public string? Message { get; set; }

    public DateTime SentAt { get; set; }
}