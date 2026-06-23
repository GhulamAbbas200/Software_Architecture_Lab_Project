namespace LMS.DesignPatterns.Factory.ViewModels
{
    public class AdminDashboardViewModel : IDashboardViewModel
    {
        public string Role => "Admin";
        public string WelcomeMessage { get; set; } = "Welcome to the Administration Console.";
        public int TotalStudents { get; set; }
        public int TotalInstructors { get; set; }
        public int TotalCourses { get; set; }
    }
}
