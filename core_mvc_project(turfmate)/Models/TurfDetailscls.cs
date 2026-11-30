
namespace core_mvc_project_turfmate_.Models
{
    public class TurfDetailscls
    {
        public int TurfId { get; set; }

        public int OwnerId { get; set; }

        public string? TurfName { get; set; }

        public string? SportType { get; set; }

        public string? Description { get; set; }

        public string? Location { get; set; }

        public decimal PricePerHour { get; set; }

        public string? OwnerName { get; set; }

        public string? OwnerPhone { get; set; }

        public List<string> Images { get; set; } = new List<string>();
    }
}
