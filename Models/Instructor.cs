using System.Collections.Generic;

namespace LMS.Models
{
    public class Instructor
    {
        public int InstructorId { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;

        // Navigation Properties
        public User? User { get; set; }
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
