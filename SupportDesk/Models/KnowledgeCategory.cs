using System.ComponentModel.DataAnnotations;
public class KnowledgeCategory
{
    [Key]
    public int CategoryId { get; set; }

    public string? CategoryName { get; set; }   // ✅ nullable

    public ICollection<KnowledgeBase>? Articles { get; set; }
}