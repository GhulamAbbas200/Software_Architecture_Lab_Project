using LMS.Models;

namespace LMS.DesignPatterns.Adapter
{
    public class StudentAdapter
    {
        private readonly LegacyStudent _legacyStudent;

        public StudentAdapter(LegacyStudent legacyStudent)
        {
            _legacyStudent = legacyStudent;
        }

        public Student GetStudent()
        {
            return new Student
            {
                // Note: Legacy IDs can be mapped directly to StudentId or used to link records
                StudentId = _legacyStudent.Std_ID,
                Name = _legacyStudent.Std_Name,
                Email = _legacyStudent.Std_Email
            };
        }
    }
}
