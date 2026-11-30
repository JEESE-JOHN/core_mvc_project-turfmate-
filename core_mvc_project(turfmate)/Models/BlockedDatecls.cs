
namespace core_mvc_project_turfmate_.Models
{
    public class BlockedDatecls
    {
        public int BlockId { get; set; }

        public int TurfId { get; set; }

        public DateTime BlockDate { get; set; }

        public string? Reason { get; set; }
    }
}
