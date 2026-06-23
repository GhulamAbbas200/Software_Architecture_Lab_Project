using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LMS.Models;

namespace LMS.Services.Interfaces
{
    public interface IAttendanceService
    {
        Task<List<Attendance>> GetAttendanceForCourseOnDateAsync(int courseId, DateTime date);
        Task<List<Attendance>> GetStudentAttendanceRecordsAsync(int studentId);
        Task RecordAttendanceAsync(int courseId, DateTime date, Dictionary<int, string> studentStatuses);
    }
}
