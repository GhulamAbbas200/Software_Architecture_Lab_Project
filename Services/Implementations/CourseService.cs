using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LMS.Data.Repositories;
using LMS.Models;
using LMS.Services.Interfaces;

namespace LMS.Services.Implementations
{
    public class CourseService : ICourseService
    {
        private readonly IRepository<Course> _courseRepo;

        public CourseService(IRepository<Course> courseRepo)
        {
            _courseRepo = courseRepo;
        }

        public async Task<List<Course>> GetAllCoursesAsync()
        {
            return await _courseRepo.GetAll()
                .Include(c => c.Instructor)
                .Include(c => c.Assignments)
                .ToListAsync();
        }

        public async Task<List<Course>> GetAvailableCoursesAsync()
        {
            return await _courseRepo.GetAll().Include(c => c.Instructor).ToListAsync();
        }

        public async Task<Course?> GetCourseByIdAsync(int id)
        {
            return await _courseRepo.GetAll()
                .Include(c => c.Instructor)
                .Include(c => c.Assignments)
                .FirstOrDefaultAsync(c => c.CourseId == id);
        }

        public async Task CreateCourseAsync(Course course)
        {
            await _courseRepo.AddAsync(course);
            await _courseRepo.SaveChangesAsync();
        }

        public async Task UpdateCourseAsync(Course course)
        {
            _courseRepo.Update(course);
            await _courseRepo.SaveChangesAsync();
        }

        public async Task DeleteCourseAsync(int id)
        {
            var course = await _courseRepo.GetByIdAsync(id);
            if (course != null)
            {
                _courseRepo.Delete(course);
                await _courseRepo.SaveChangesAsync();
            }
        }
    }
}
