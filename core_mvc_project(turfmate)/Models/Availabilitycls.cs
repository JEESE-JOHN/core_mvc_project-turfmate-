
namespace core_mvc_project_turfmate_.Models
{
    public class Availabilitycls
    {
        public int AvailabilityId { get; set; }

        public int TurfId { get; set; }

        public byte DayOfWeek { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public int SlotDuration { get; set; }

        public bool IsAvailable { get; set; }
    }
}
