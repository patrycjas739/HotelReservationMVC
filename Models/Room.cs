using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelReservationMVC.Models
{
    public class Room
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Numer pokoju jest wymagany.")]
        [StringLength(10)]
        public string RoomNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Typ pokoju jest wymagany.")]
        [StringLength(100)]
        public string Type { get; set; } = string.Empty;

        [Range(50,20000, ErrorMessage = "Cena za noc musi być z zakresu 50-20000.")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal PricePerNight { get; set; }

        [Range(1,10, ErrorMessage = "Liczba osób musi być z zakresu 1-10.")]
        public int Capacity { get; set; }

        public int HotelId { get; set; }

        public Hotel? Hotel { get; set; }

        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
