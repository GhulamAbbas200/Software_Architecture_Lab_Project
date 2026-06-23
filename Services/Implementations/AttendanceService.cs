using System;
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
    public class AttendanceService : IAttendanceService
    {
        private readonly IRepository<Attendance> _attendanceRepo;
        private readonly CourseManagementLogger _logger;

        public AttendanceService(IRepository<Attendance> attendanceRepo)
        {
            _attendanceRepo = attendanceRepo;
            _logger = CourseManagementLogger.GetInstance();
        }

        public async Task<List<Attendance>> GetAttendanceForCourseOnDateAsync(int courseId, DateTime date)
        {
            return await _attendanceRepo.GetAll()
                .Include(a => a.Student)
                .Where(a => a.CourseId == courseId && a.Date == date.Date)
                .ToListAsync();
        }

        public async Task<List<Attendance>> GetStudentAttendanceRecordsAsync(int studentId)
        {
            return await _attendanceRepo.GetAll()
                .Include(a => a.Course)
                .Where(a => a.StudentId == studentId)
                .ToListAsync();
        }

        public async Task RecordAttendanceAsync(int courseId, DateTime date, Dictionary<int, string> studentStatuses)
        {
            if (studentStatuses == null || !studentStatuses.Any())
            {
                return;
            }
            foreach (var statusPair in studentStatuses)
            {
                int studentId = statusPair.Key;
                string status = statusPair.Value; // "Present", "Absent", "Late"

                // Check if attendance already recorded for this student, course, and date
                var existing = await _attendanceRepo.GetAll()
                    .FirstOrDefaultAsync(a => a.StudentId == studentId && a.CourseId == courseId && a.Date == date.Date);

                if (existing != null)
                {
                    existing.Status = status;
                    _attendanceRepo.Update(existing);
                }
                else
                {
                    var newAttendance = new Attendance
                    {
                        StudentId = studentId,
                        CourseId = courseId,
                        Date = date.Date,
                        Status = status
                    };
                    await _attendanceRepo.AddAsync(newAttendance);
                }
            }

            await _attendanceRepo.SaveChangesAsync();
            _logger.Log($"Attendance Recorded: Course ID {courseId} for Date {date:yyyy-MM-dd} with {studentStatuses.Count} records.");
        }
    }
}
