using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelReservationMVC.Models
{
    public class Room
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Room number is required.")]
        [StringLength(10)]
        public string RoomNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Type is required.")]
        [StringLength(100)]
        public string Type { get; set; } = string.Empty;

        [Range(50,20000, ErrorMessage = "Price per night must be between 50 and 20000.")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal PricePerNight { get; set; }

        [Range(1,10, ErrorMessage = "Capacity must be between 1 and 10.")]
        public int Capacity { get; set; }

        public int HotelId { get; set; }

        public Hotel? Hotel { get; set; }

        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
