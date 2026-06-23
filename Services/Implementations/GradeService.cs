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
    public class GradeService : IGradeService
    {
        private readonly IRepository<Grade> _gradeRepo;
        private readonly CourseManagementLogger _logger;

        public GradeService(IRepository<Grade> gradeRepo)
        {
            _gradeRepo = gradeRepo;
            _logger = CourseManagementLogger.GetInstance();
        }

        public async Task<List<Grade>> GetGradesByStudentIdAsync(int studentId)
        {
            return await _gradeRepo.GetAll()
                .Include(g => g.Assignment)
                .Where(g => g.StudentId == studentId)
                .ToListAsync();
        }

        public async Task<Grade?> GetGradeByStudentAndAssignmentAsync(int studentId, int assignmentId)
        {
            return await _gradeRepo.GetAll()
                .FirstOrDefaultAsync(g => g.StudentId == studentId && g.AssignmentId == assignmentId);
        }

        public async Task AssignGradeAsync(Grade grade)
        {
            var existing = await GetGradeByStudentAndAssignmentAsync(grade.StudentId, grade.AssignmentId);
            if (existing != null)
            {
                existing.Score = grade.Score;
                _gradeRepo.Update(existing);
                _logger.Log($"Grade Updated: Student ID {grade.StudentId}, Assignment ID {grade.AssignmentId}, Score {grade.Score}.");
            }
            else
            {
                await _gradeRepo.AddAsync(grade);
                _logger.Log($"Grade Assigned: Student ID {grade.StudentId}, Assignment ID {grade.AssignmentId}, Score {grade.Score}.");
            }
            await _gradeRepo.SaveChangesAsync();
        }

        public async Task DeleteGradeAsync(int id)
        {
            var grade = await _gradeRepo.GetByIdAsync(id);
            if (grade != null)
            {
                _gradeRepo.Delete(grade);
                await _gradeRepo.SaveChangesAsync();
                _logger.Log($"Grade Deleted: ID {id}.");
            }
        }
    }
}
