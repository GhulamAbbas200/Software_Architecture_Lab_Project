using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMS.Services.Interfaces;
using LMS.Models;
using LMS.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LMS.Controllers
{
    public class StudentController : Controller
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly ICourseService _courseService;
        private readonly IGradeService _gradeService;
        private readonly IAttendanceService _attendanceService;
        private readonly IRepository<Student> _studentRepo;
        private readonly IRepository<Enrollment> _enrollmentRepo;

        public StudentController(
            IEnrollmentService enrollmentService,
            ICourseService courseService,
            IGradeService gradeService,
            IAttendanceService attendanceService,
            IRepository<Student> studentRepo,
            IRepository<Enrollment> enrollmentRepo)
        {
            _enrollmentService = enrollmentService;
            _courseService = courseService;
            _gradeService = gradeService;
            _attendanceService = attendanceService;
            _studentRepo = studentRepo;
            _enrollmentRepo = enrollmentRepo;
        }

        private bool IsStudent()
        {
            var role = HttpContext.Session.GetString("Role");
            return role == "Student";
        }

        private async Task<Student?> GetCurrentStudentAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return null;
            return await _studentRepo.GetAll().FirstOrDefaultAsync(s => s.UserId == userId.Value);
        }

        public async Task<IActionResult> MyCourses()
        {
            if (!IsStudent()) return RedirectToAction("Login", "Account");
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound("Student record not found.");

            var enrollments = await _enrollmentService.GetStudentEnrollmentsAsync(student.StudentId);
            return View(enrollments);
        }

        public async Task<IActionResult> Enroll()
        {
            if (!IsStudent()) return RedirectToAction("Login", "Account");
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound("Student record not found.");

            var courses = await _courseService.GetAllCoursesAsync();
            var enrollments = await _enrollmentService.GetStudentEnrollmentsAsync(student.StudentId);
            var enrolledCourseIds = enrollments.Select(e => e.CourseId).ToList();

            ViewBag.EnrolledCourseIds = enrolledCourseIds;
            return View(courses);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(int courseId)
        {
            if (!IsStudent()) return RedirectToAction("Login", "Account");
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound("Student record not found.");

            bool success = await _enrollmentService.EnrollStudentAsync(student.StudentId, courseId);
            if (!success)
            {
                TempData["ErrorMessage"] = "Enrollment failed: You are already enrolled in this course!";
                return RedirectToAction(nameof(Enroll));
            }

            TempData["SuccessMessage"] = "Enrollment successful!";
            return RedirectToAction("Dashboard", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DropCourse(int id)
        {
            if (!IsStudent()) return RedirectToAction("Login", "Account");
            var enrollment = await _enrollmentRepo.GetByIdAsync(id);
            if (enrollment != null)
            {
                _enrollmentRepo.Delete(enrollment);
                await _enrollmentRepo.SaveChangesAsync();
                TempData["SuccessMessage"] = "Successfully dropped the course.";
            }
            return RedirectToAction(nameof(MyCourses));
        }

        public async Task<IActionResult> Grades()
        {
            if (!IsStudent()) return RedirectToAction("Login", "Account");
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound("Student record not found.");

            var grades = await _gradeService.GetGradesByStudentIdAsync(student.StudentId);
            decimal average = grades.Any() ? grades.Average(g => g.Score) : 0m;

            ViewBag.AverageGrade = average;
            return View(grades);
        }

        public async Task<IActionResult> Attendance()
        {
            if (!IsStudent()) return RedirectToAction("Login", "Account");
            var student = await GetCurrentStudentAsync();
            if (student == null) return NotFound("Student record not found.");

            var attendance = await _attendanceService.GetStudentAttendanceRecordsAsync(student.StudentId);
            var enrollments = await _enrollmentService.GetStudentEnrollmentsAsync(student.StudentId);

            ViewBag.Enrollments = enrollments;
            return View(attendance);
        }
    }
}
