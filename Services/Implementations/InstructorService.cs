using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LMS.Data.Repositories;
using LMS.Models;
using LMS.Services.Interfaces;

namespace LMS.Services.Implementations
{
    public class InstructorService : IInstructorService
    {
        private readonly IRepository<Instructor> _instructorRepo;

        public InstructorService(IRepository<Instructor> instructorRepo)
        {
            _instructorRepo = instructorRepo;
        }

        public async Task<List<Instructor>> GetAllInstructorsAsync()
        {
            return await _instructorRepo.GetAll().Include(i => i.User).ToListAsync();
        }

        public async Task<Instructor?> GetInstructorByIdAsync(int id)
        {
            return await _instructorRepo.GetAll()
                .Include(i => i.User)
                .Include(i => i.Courses)
                .FirstOrDefaultAsync(i => i.InstructorId == id);
        }

        public async Task<Instructor?> GetInstructorByUserIdAsync(int userId)
        {
            return await _instructorRepo.GetAll()
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.UserId == userId);
        }

        public async Task CreateInstructorAsync(Instructor instructor)
        {
            await _instructorRepo.AddAsync(instructor);
            await _instructorRepo.SaveChangesAsync();
        }

        public async Task UpdateInstructorAsync(Instructor instructor)
        {
            _instructorRepo.Update(instructor);
            await _instructorRepo.SaveChangesAsync();
        }

        public async Task DeleteInstructorAsync(int id)
        {
            var instructor = await _instructorRepo.GetByIdAsync(id);
            if (instructor != null)
            {
                _instructorRepo.Delete(instructor);
                await _instructorRepo.SaveChangesAsync();
            }
        }
    }
}
