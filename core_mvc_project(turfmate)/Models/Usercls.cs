
namespace core_mvc_project_turfmate_.Models
{
    public class Usercls
    {
        public int UserId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? PasswordHash { get; set; }
        public string? UserType { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; }

        public string? msg { get; set; }
    }
}
