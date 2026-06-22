using System.ComponentModel.DataAnnotations;

public class KnowledgeBase
{
    [Key]
    public int ArticleId { get; set; }

    public string? Title { get; set; }     // ✅ nullable
    public string? Content { get; set; }   // ✅ nullable

    public int CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }

    public int? CategoryId { get; set; }

    public KnowledgeCategory? Category { get; set; }   // ✅ nullable

    public int Likes { get; set; }
}