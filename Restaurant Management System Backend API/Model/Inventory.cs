using System.ComponentModel.DataAnnotations;

namespace Restaurant_Management_System_Backend_API.Model
{
    public class Inventory
    {
        [Key]
        public int InventoryId { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public int  MinimumLevel { get; set; }
    }
}

