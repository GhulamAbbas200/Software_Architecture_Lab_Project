using System.Collections.Generic;
using System.Threading.Tasks;
using LMS.Models;

namespace LMS.Services.Interfaces
{
    public interface ICourseService
    {
        Task<List<Course>> GetAllCoursesAsync();
        Task<List<Course>> GetAvailableCoursesAsync();
        Task<Course?> GetCourseByIdAsync(int id);
        Task CreateCourseAsync(Course course);
        Task UpdateCourseAsync(Course course);
        Task DeleteCourseAsync(int id);
    }
}
