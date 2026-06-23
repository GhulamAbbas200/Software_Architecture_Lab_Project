using System.Collections.Generic;
using System.Threading.Tasks;
using LMS.Models;

namespace LMS.Services.Interfaces
{
    public interface IGradeService
    {
        Task<List<Grade>> GetGradesByStudentIdAsync(int studentId);
        Task<Grade?> GetGradeByStudentAndAssignmentAsync(int studentId, int assignmentId);
        Task AssignGradeAsync(Grade grade);
        Task DeleteGradeAsync(int id);
    }
}
