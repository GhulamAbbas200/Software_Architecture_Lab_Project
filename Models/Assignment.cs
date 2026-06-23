using System;
using System.Collections.Generic;

namespace LMS.Models
{
    public class Assignment
    {
        public int AssignmentId { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }

        // Navigation Properties
        public Course? Course { get; set; }
        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }
}
