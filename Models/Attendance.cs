using System;

namespace LMS.Models
{
    public class Attendance
    {
        public int AttendanceId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } = "Present"; // "Present", "Absent", "Late"

        // Navigation Properties
        public Student? Student { get; set; }
        public Course? Course { get; set; }
    }
}
