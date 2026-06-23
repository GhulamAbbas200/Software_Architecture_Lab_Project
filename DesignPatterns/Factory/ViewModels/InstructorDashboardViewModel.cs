using System.Collections.Generic;
using LMS.Models;

namespace LMS.DesignPatterns.Factory.ViewModels
{
    public class InstructorDashboardViewModel : IDashboardViewModel
    {
        public string Role => "Instructor";
        public string WelcomeMessage { get; set; } = "Welcome to your Instructor Hub.";
        public string Department { get; set; } = string.Empty;
        public List<Course> AssignedCourses { get; set; } = new();
    }
}
