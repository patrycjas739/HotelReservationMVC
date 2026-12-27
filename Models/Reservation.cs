using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace HotelReservationMVC.Models
{
    public class Reservation
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "Check-in date is required.")]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; }

        [Required(ErrorMessage = "Check-out date is required.")]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; }

        [Required(ErrorMessage = "Guest name is required.")]
        [StringLength(100)]
        public string GuestName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalPrice { get; set; }

        [StringLength(30)]
        public string Status { get; set; } = "Confirmed";

        public int RoomId { get; set; }
        public Room? Room { get; set; }

        public string? UserId { get; set; }
        public IdentityUser? User { get; set; }
    }
}
