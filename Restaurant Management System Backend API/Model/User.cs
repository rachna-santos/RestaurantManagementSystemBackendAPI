using System.ComponentModel.DataAnnotations;

namespace Restaurant_Management_System_Backend_API.Model
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? RoleName { get; set; }
    }
}

