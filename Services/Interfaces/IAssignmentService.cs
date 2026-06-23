using System.Collections.Generic;
using System.Threading.Tasks;
using LMS.Models;

namespace LMS.Services.Interfaces
{
    public interface IAssignmentService
    {
        Task<List<Assignment>> GetAssignmentsByCourseIdAsync(int courseId);
        Task<Assignment?> GetAssignmentByIdAsync(int id);
        Task CreateAssignmentAsync(Assignment assignment);
        Task UpdateAssignmentAsync(Assignment assignment);
        Task DeleteAssignmentAsync(int id);
    }
}
