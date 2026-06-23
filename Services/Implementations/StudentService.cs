using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LMS.Data.Repositories;
using LMS.Models;
using LMS.Services.Interfaces;

namespace LMS.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private readonly IRepository<Student> _studentRepo;

        public StudentService(IRepository<Student> studentRepo)
        {
            _studentRepo = studentRepo;
        }

        public async Task<List<Student>> GetAllStudentsAsync()
        {
            return await _studentRepo.GetAll().Include(s => s.User).ToListAsync();
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await _studentRepo.GetAll()
                .Include(s => s.User)
                .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
                .FirstOrDefaultAsync(s => s.StudentId == id);
        }

        public async Task<Student?> GetStudentByUserIdAsync(int userId)
        {
            return await _studentRepo.GetAll()
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task CreateStudentAsync(Student student)
        {
            await _studentRepo.AddAsync(student);
            await _studentRepo.SaveChangesAsync();
        }

        public async Task UpdateStudentAsync(Student student)
        {
            _studentRepo.Update(student);
            await _studentRepo.SaveChangesAsync();
        }

        public async Task DeleteStudentAsync(int id)
        {
            var student = await _studentRepo.GetByIdAsync(id);
            if (student != null)
            {
                _studentRepo.Delete(student);
                await _studentRepo.SaveChangesAsync();
            }
        }
    }
}
