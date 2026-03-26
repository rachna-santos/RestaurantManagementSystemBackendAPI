using System.ComponentModel.DataAnnotations;

namespace Restaurant_Management_System_Backend_API.Model
{
    public class OrderitemsModel
    {
        [Key]
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int MenuItemId { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
