using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using LMS.Services.Interfaces;
using LMS.Data.Repositories;
using LMS.Models;
using LMS.DesignPatterns.Singleton;

namespace LMS.Services.Implementations
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IRepository<Enrollment> _enrollmentRepo;
        private readonly CourseManagementLogger _logger;

        public EnrollmentService(IRepository<Enrollment> enrollmentRepo)
        {
            _enrollmentRepo = enrollmentRepo;
            _logger = CourseManagementLogger.GetInstance();
        }

        public async Task<bool> IsAlreadyEnrolledAsync(int studentId, int courseId)
        {
            return await _enrollmentRepo.GetAll()
                .AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId);
        }

        public async Task<bool> EnrollStudentAsync(int studentId, int courseId)
        {
            if (await IsAlreadyEnrolledAsync(studentId, courseId))
            {
                _logger.Log($"Enrollment FAILED: Student ID {studentId} is already enrolled in Course ID {courseId}.");
                return false;
            }

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrollmentDate = DateTime.Now
            };

            await _enrollmentRepo.AddAsync(enrollment);
            await _enrollmentRepo.SaveChangesAsync();

            _logger.Log($"Enrollment SUCCESS: Student ID {studentId} enrolled in Course ID {courseId}.");
            return true;
        }

        public async Task<List<Enrollment>> GetStudentEnrollmentsAsync(int studentId)
        {
            return await _enrollmentRepo.GetAll()
                .Include(e => e.Course)
                .Where(e => e.StudentId == studentId)
                .ToListAsync();
        }

        public async Task<List<Enrollment>> GetCourseEnrollmentsAsync(int courseId)
        {
            return await _enrollmentRepo.GetAll()
                .Include(e => e.Student)
                .Where(e => e.CourseId == courseId)
                .ToListAsync();
        }
    }
}
