
namespace core_mvc_project_turfmate_.Models
{
    public class Bookingcls
    {
        public int BookingId { get; set; }

        public int TurfId { get; set; }

        public int CustomerId { get; set; }

        public DateTime BookingDate { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public decimal TotalAmount { get; set; }

        public string? BookingStatus { get; set; }

        public DateTime BookedOn { get; set; }

        // Additional fields from JOIN
        public string? TurfName { get; set; }

        public string? CustomerName { get; set; }

        public string? Phone { get; set; }
        public decimal PricePerHour { get; set; }
        public string? Location { get; set; }
    }
}
