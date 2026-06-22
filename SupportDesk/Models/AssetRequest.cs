using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupportDesk.Models
{
    public class AssetRequest
    {
        [Key]
        public int RequestId { get; set; }

        public int UserId { get; set; }

        public string AssetType { get; set; }

        public string Reason { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime RequestDate { get; set; }

        public int? ApprovedBy { get; set; }

        // OPTIONAL ASSIGNED ASSET
        public int? AssetId { get; set; }

        // USER RELATION
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        // APPROVED BY MANAGER/ADMIN
        [ForeignKey("ApprovedBy")]
        public virtual User ApprovedUser { get; set; }

        // ASSET RELATION
        [ForeignKey("AssetId")]
        public virtual Asset Asset { get; set; }
    }
}