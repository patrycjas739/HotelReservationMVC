using System.ComponentModel.DataAnnotations;

namespace HotelReservationMVC.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Author name is required.")]
        [StringLength(60)]
        public string AuthorName { get; set; } = string.Empty;

        [Range(1,5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }

        [StringLength(500, ErrorMessage = "Comment cannot exceed 500 characters.")]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int HotelId { get; set; }
        public Hotel? Hotel { get; set; }
    }
}
