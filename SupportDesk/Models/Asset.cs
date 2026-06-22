using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupportDesk.Models
{
    public class Asset
    {
        [Key]
        public int AssetId { get; set; }

        [Required(ErrorMessage = "Asset name is required")]
        public string AssetName { get; set; }

        [Required(ErrorMessage = "Asset type is required")]
        public string AssetType { get; set; }

        [Required(ErrorMessage = "Serial number is required")]
        public string SerialNumber { get; set; }

        public int? AssignedTo { get; set; }

        [Required(ErrorMessage = "Purchase date is required")]
        public DateTime? PurchaseDate { get; set; }

        [Required(ErrorMessage = "Price is required")]
        public decimal? Price { get; set; }

        public string? Status { get; set; }

        [ForeignKey("AssignedTo")]
        public virtual User? User { get; set; }
    }
}