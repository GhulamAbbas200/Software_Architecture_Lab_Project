using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LMS.DesignPatterns.Factory.ViewModels;
using LMS.Data.Repositories;
using LMS.Models;

namespace LMS.DesignPatterns.Factory
{
    public class DashboardFactory
    {
        private readonly IRepository<Student> _studentRepo;
        private readonly IRepository<Instructor> _instructorRepo;
        private readonly IRepository<Course> _courseRepo;
        private readonly IRepository<Enrollment> _enrollmentRepo;
        private readonly IRepository<Grade> _gradeRepo;

        public DashboardFactory(
            IRepository<Student> studentRepo,
            IRepository<Instructor> instructorRepo,
            IRepository<Course> courseRepo,
            IRepository<Enrollment> enrollmentRepo,
            IRepository<Grade> gradeRepo)
        {
            _studentRepo = studentRepo;
            _instructorRepo = instructorRepo;
            _courseRepo = courseRepo;
            _enrollmentRepo = enrollmentRepo;
            _gradeRepo = gradeRepo;
        }

        public IDashboardViewModel CreateDashboard(string role, int userId)
        {
            switch (role.Trim())
            {
                case "Admin":
                    return new AdminDashboardViewModel
                    {
                        TotalStudents = _studentRepo.GetAll().Count(),
                        TotalInstructors = _instructorRepo.GetAll().Count(),
                        TotalCourses = _courseRepo.GetAll().Count()
                    };

                case "Instructor":
                    var instructor = _instructorRepo.GetAll()
                        .FirstOrDefault(i => i.UserId == userId);
                    return new InstructorDashboardViewModel
                    {
                        WelcomeMessage = $"Welcome back, {instructor?.Name ?? "Instructor"}",
                        Department = instructor?.Department ?? "General",
                        AssignedCourses = instructor != null 
                            ? _courseRepo.GetAll().Where(c => c.InstructorId == instructor.InstructorId).ToList()
                            : new()
                    };

                case "Student":
                    var student = _studentRepo.GetAll()
                        .FirstOrDefault(s => s.UserId == userId);
                    
                    var enrollments = student != null 
                        ? _enrollmentRepo.GetAll()
                            .Include(e => e.Course)
                            .Where(e => e.StudentId == student.StudentId)
                            .ToList()
                        : new();

                    decimal avgGrade = 0;
                    if (student != null)
                    {
                        var studentGrades = _gradeRepo.GetAll().Where(g => g.StudentId == student.StudentId).Select(g => g.Score).ToList();
                        if (studentGrades.Any())
                        {
                            avgGrade = studentGrades.Average();
                        }
                    }

                    return new StudentDashboardViewModel
                    {
                        WelcomeMessage = $"Welcome back, {student?.Name ?? "Student"}",
                        Enrollments = enrollments,
                        AverageGrade = avgGrade
                    };

                default:
                    throw new ArgumentException("Invalid user role for dashboard creation", nameof(role));
            }
        }
    }
}
