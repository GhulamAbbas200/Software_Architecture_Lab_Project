namespace LMS.Models
{
    public class Grade
    {
        public int GradeId { get; set; }
        public int AssignmentId { get; set; }
        public int StudentId { get; set; }
        public decimal Score { get; set; }

        // Navigation Properties
        public Assignment? Assignment { get; set; }
        public Student? Student { get; set; }
    }
}
