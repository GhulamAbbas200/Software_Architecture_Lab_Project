namespace LMS.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // "Admin", "Instructor", "Student"
        
        // Navigation Properties
        public Student? Student { get; set; }
        public Instructor? Instructor { get; set; }
    }
}
