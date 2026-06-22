using System.ComponentModel.DataAnnotations;

public class Notification
{
    [Key]
    public int NotificationId { get; set; }

    public int UserId { get; set; }

    public string Title { get; set; }

    public string Message { get; set; }

    public string Url { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedDate { get; set; }
}