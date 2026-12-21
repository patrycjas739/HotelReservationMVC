using System.ComponentModel.DataAnnotations;

namespace HotelReservationMVC.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa autora jest wymagana.")]
        [StringLength(60)]
        public string AuthorName { get; set; } = string.Empty;

        [Range(1,5, ErrorMessage = "Ocena musi być z zakresu 1-5.")]
        public int Rating { get; set; }

        [StringLength(500, ErrorMessage = "Komentarz nie może przekraczać 500 znaków.")]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int HotelId { get; set; }
        public Hotel? Hotel { get; set; }
    }
}
