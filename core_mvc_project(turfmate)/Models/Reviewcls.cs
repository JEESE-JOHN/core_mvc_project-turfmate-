using System.ComponentModel.DataAnnotations;

namespace core_mvc_project_turfmate_.Models
{
    public class Reviewcls
    {
        public int ReviewId { get; set; }

        public int BookingId { get; set; }

        public int TurfId { get; set; }

        public int CustomerId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Please select a rating between 1 and 5.")]
        public int Rating { get; set; }

        public string? Comment { get; set; }

        public DateTime CreatedOn { get; set; }

        public string? CustomerName { get; set; }

        public string? TurfName { get; set; }
    }
}