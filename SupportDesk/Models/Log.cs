using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupportDesk.Models
{
    public class Log
    {
        [Key]
        public int LogId { get; set; }

        public int UserId { get; set; }

        public string Action { get; set; }

        public string Details { get; set; }

        public DateTime CreatedDate { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}