using System.ComponentModel.DataAnnotations;

namespace HotelReservationMVC.Models
{
    public class Hotel
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa hotelu jest wymagana.")]
        [StringLength(100, ErrorMessage = "Nazwa hotelu nie może przekraczać 100 znaków.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Miasto jest wymagane.")]
        [StringLength(60)]
        public string City { get; set; }

        [Required(ErrorMessage = "Adres hotelu jest wymagany.")]
        [StringLength(200, ErrorMessage = "Adres hotelu nie może przekraczać 200 znaków.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Liczba gwiazdek jest wymagana.")]
        [Range(1, 5, ErrorMessage = "Liczba gwiazdek musi być z zakresu 1-5.")]
        public int Stars { get; set; }

        [StringLength(1000, ErrorMessage = "Opis hotelu nie może przekraczać 1000 znaków.")]
        public string? Description { get; set; }

        public ICollection<Room> Rooms { get; set; } = new List<Room>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();

    }
}
