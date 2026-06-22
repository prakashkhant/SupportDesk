using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

public class TicketComment
{
    [Key]
    public int CommentId { get; set; }
    public int UserId { get; set; }

    public string CommentText { get; set; }
    public DateTime CreatedDate { get; set; }

    public int? IncidentId { get; set; }
    public int? RequestId { get; set; }
}