using System.ComponentModel.DataAnnotations;

namespace Restaurant_Management_System_Backend_API.Model
{
    public class MenuItemsTDO
    {
        public int MenuItemId { get; set; }
        public string? MenuName { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public string? Category { get; set; }
        public bool? IsAvailable { get; set; }


    }
}
