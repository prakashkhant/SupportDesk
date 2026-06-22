using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Salary
{
    [Key]
    public int SalaryId { get; set; }

    public int UserId { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal BasicSalary { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Bonus { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Deduction { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal FinalSalary { get; set; }

    [Required]
    public string Month { get; set; }

    [Range(2000, 2100)]
    public int Year { get; set; }

    public DateTime CreatedDate { get; set; }

    // Navigation
    public virtual User User { get; set; }
}