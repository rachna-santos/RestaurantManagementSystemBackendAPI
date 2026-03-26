using System.ComponentModel.DataAnnotations;

namespace Restaurant_Management_System_Backend_API.Model
{
    public class Login
    {
        [Key]
        public string Email { get; set; }
        public string Password { get; set; }
    }
}

