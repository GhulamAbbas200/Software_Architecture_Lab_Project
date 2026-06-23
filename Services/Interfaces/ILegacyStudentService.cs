using System.Collections.Generic;
using System.Threading.Tasks;
using LMS.Models;

namespace LMS.Services.Interfaces
{
    public interface ILegacyStudentService
    {
        Task<List<LegacyStudent>> GetLegacyStudentsAsync();
        Task<bool> MigrateStudentAsync(int legacyId);
    }
}
