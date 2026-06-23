using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LMS.Data.Repositories;
using LMS.Models;
using LMS.Services.Interfaces;
using LMS.DesignPatterns.Singleton;

namespace LMS.Services.Implementations
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IRepository<Assignment> _assignmentRepo;
        private readonly CourseManagementLogger _logger;

        public AssignmentService(IRepository<Assignment> assignmentRepo)
        {
            _assignmentRepo = assignmentRepo;
            _logger = CourseManagementLogger.GetInstance();
        }

        public async Task<List<Assignment>> GetAssignmentsByCourseIdAsync(int courseId)
        {
            return await _assignmentRepo.GetAll()
                .Where(a => a.CourseId == courseId)
                .ToListAsync();
        }

        public async Task<Assignment?> GetAssignmentByIdAsync(int id)
        {
            return await _assignmentRepo.GetByIdAsync(id);
        }

        public async Task CreateAssignmentAsync(Assignment assignment)
        {
            await _assignmentRepo.AddAsync(assignment);
            await _assignmentRepo.SaveChangesAsync();
            _logger.Log($"Assignment Created: '{assignment.Title}' for Course ID {assignment.CourseId}.");
        }

        public async Task UpdateAssignmentAsync(Assignment assignment)
        {
            _assignmentRepo.Update(assignment);
            await _assignmentRepo.SaveChangesAsync();
            _logger.Log($"Assignment Updated: '{assignment.Title}' (ID {assignment.AssignmentId}).");
        }

        public async Task DeleteAssignmentAsync(int id)
        {
            var assignment = await _assignmentRepo.GetByIdAsync(id);
            if (assignment != null)
            {
                _assignmentRepo.Delete(assignment);
                await _assignmentRepo.SaveChangesAsync();
                _logger.Log($"Assignment Deleted: ID {id}.");
            }
        }
    }
}
