using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurant_Management_System_Backend_API.Model
{
    public class Reservations
    {
        [Key]
        public int ReservationId { get; set; }
        [ForeignKey("IdentityUser")]
        public string UserId { get; set; }
        public IdentityUser User { get; set; }
        public DateTime ReservationDate { get; set; }
        public int NumberOfGuests { get; set; }
        [ForeignKey("Orders")]
        public int OrderId { get; set; }
        public Orders Orders { get; set; }

    }
}

