using System.Collections.Generic;
using System.Threading.Tasks;
using LMS.Models;

namespace LMS.Services.Interfaces
{
    public interface IEnrollmentService
    {
        Task<bool> EnrollStudentAsync(int studentId, int courseId);
        Task<List<Enrollment>> GetStudentEnrollmentsAsync(int studentId);
        Task<List<Enrollment>> GetCourseEnrollmentsAsync(int courseId);
        Task<bool> IsAlreadyEnrolledAsync(int studentId, int courseId);
    }
}
