using System.ComponentModel.DataAnnotations;

public class Message
{
    [Key]
    public int MessageId { get; set; }
    public int SenderId { get; set; }
    public int ReceiverId { get; set; }

    public string MessageText { get; set; }
    public DateTime SentDate { get; set; }

    public bool IsRead { get; set; }
}