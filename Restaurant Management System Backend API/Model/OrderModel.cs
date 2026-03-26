using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurant_Management_System_Backend_API.Model
{
    public class OrderModel
    {
        [Key]
        public int OrderId { get; set; }
        [ForeignKey("Tables")]
        public int TableId { get; set; }
        public Tables Tables { get; set; }
        public DateTime OrderTime { get; set; }
        public string Status { get; set; }
    }
}
