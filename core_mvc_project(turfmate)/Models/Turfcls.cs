
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace core_mvc_project_turfmate_.Models
{
    public class Turfcls
    {
        public int TurfId { get; set; }

        public int OwnerId { get; set; }

        [Required(ErrorMessage = "Please enter turf name")]
        [StringLength(100)]
        public string? TurfName { get; set; }

        [Required(ErrorMessage = "Please select sport type")]
        [StringLength(50)]
        public string? SportType { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Please enter location")]
        [StringLength(250)]
        public string? Location { get; set; }

        [Required(ErrorMessage = "Please enter price per hour")]
        [Range(1, 100000, ErrorMessage = "Enter a valid price")]
        public decimal PricePerHour { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedOn { get; set; }

        public List<IFormFile>? Images { get; set; }

        public string? msg { get; set; }
        public string? PrimaryImage { get; set; }
    }
}
