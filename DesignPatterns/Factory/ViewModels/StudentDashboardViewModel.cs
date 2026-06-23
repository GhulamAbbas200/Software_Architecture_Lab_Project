using System.Collections.Generic;
using LMS.Models;

namespace LMS.DesignPatterns.Factory.ViewModels
{
    public class StudentDashboardViewModel : IDashboardViewModel
    {
        public string Role => "Student";
        public string WelcomeMessage { get; set; } = "Welcome to your Student Space.";
        public List<Enrollment> Enrollments { get; set; } = new();
        public decimal AverageGrade { get; set; }
    }
}
