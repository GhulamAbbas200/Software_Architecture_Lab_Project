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
    public class InstructorController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly IAssignmentService _assignmentService;
        private readonly IGradeService _gradeService;
        private readonly IAttendanceService _attendanceService;
        private readonly IRepository<Instructor> _instructorRepo;
        private readonly IRepository<Student> _studentRepo;
        private readonly IRepository<Grade> _gradeRepo;

        public InstructorController(
            ICourseService courseService,
            IAssignmentService assignmentService,
            IGradeService gradeService,
            IAttendanceService attendanceService,
            IRepository<Instructor> instructorRepo,
            IRepository<Student> studentRepo,
            IRepository<Grade> gradeRepo)
        {
            _courseService = courseService;
            _assignmentService = assignmentService;
            _gradeService = gradeService;
            _attendanceService = attendanceService;
            _instructorRepo = instructorRepo;
            _studentRepo = studentRepo;
            _gradeRepo = gradeRepo;
        }

        private bool IsInstructor()
        {
            var role = HttpContext.Session.GetString("Role");
            return role == "Instructor";
        }

        private async Task<Instructor?> GetCurrentInstructorAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return null;
            return await _instructorRepo.GetAll().FirstOrDefaultAsync(i => i.UserId == userId.Value);
        }

        public async Task<IActionResult> Index()
        {
            if (!IsInstructor()) return RedirectToAction("Login", "Account");
            var instructor = await GetCurrentInstructorAsync();
            if (instructor == null) return NotFound("Instructor record not found.");

            var courses = await _courseService.GetAllCoursesAsync();
            var myCourses = courses.Where(c => c.InstructorId == instructor.InstructorId).ToList();

            return View(myCourses);
        }

        [HttpGet]
        public IActionResult CreateAssignment(int courseId)
        {
            if (!IsInstructor()) return RedirectToAction("Login", "Account");
            return View(new Assignment { CourseId = courseId, DueDate = DateTime.Now.AddDays(7) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAssignment(Assignment assignment)
        {
            if (!IsInstructor()) return RedirectToAction("Login", "Account");
            if (ModelState.IsValid)
            {
                await _assignmentService.CreateAssignmentAsync(assignment);
                return RedirectToAction(nameof(Index));
            }
            return View(assignment);
        }

        [HttpGet]
        public async Task<IActionResult> EditAssignment(int id)
        {
            if (!IsInstructor()) return RedirectToAction("Login", "Account");
            var assignment = await _assignmentService.GetAssignmentByIdAsync(id);
            if (assignment == null) return NotFound();
            return View(assignment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAssignment(Assignment assignment)
        {
            if (!IsInstructor()) return RedirectToAction("Login", "Account");
            if (ModelState.IsValid)
            {
                await _assignmentService.UpdateAssignmentAsync(assignment);
                return RedirectToAction(nameof(Index));
            }
            return View(assignment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAssignment(int id)
        {
            if (!IsInstructor()) return RedirectToAction("Login", "Account");
            await _assignmentService.DeleteAssignmentAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Grade(int assignmentId)
        {
            if (!IsInstructor()) return RedirectToAction("Login", "Account");
            
            var assignment = await _assignmentService.GetAssignmentByIdAsync(assignmentId);
            if (assignment == null) return NotFound("Assignment not found.");

            var students = await _studentRepo.GetAll()
                .Include(s => s.Enrollments)
                .Where(s => s.Enrollments.Any(e => e.CourseId == assignment.CourseId))
                .ToListAsync();

            ViewBag.Assignment = assignment;

            var grades = await _gradeRepo.GetAll()
                .Where(g => g.AssignmentId == assignmentId)
                .ToDictionaryAsync(g => g.StudentId, g => g);

            ViewBag.Grades = grades;

            return View(students);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitGrade(int assignmentId, int studentId, decimal score)
        {
            if (!IsInstructor()) return RedirectToAction("Login", "Account");

            var grade = new Grade
            {
                AssignmentId = assignmentId,
                StudentId = studentId,
                Score = score
            };

            await _gradeService.AssignGradeAsync(grade);
            TempData["SuccessMessage"] = "Grade submitted successfully.";
            return RedirectToAction(nameof(Grade), new { assignmentId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteGrade(int id, int assignmentId)
        {
            if (!IsInstructor()) return RedirectToAction("Login", "Account");
            await _gradeService.DeleteGradeAsync(id);
            TempData["SuccessMessage"] = "Grade reset successfully.";
            return RedirectToAction(nameof(Grade), new { assignmentId });
        }

        [HttpGet]
        public async Task<IActionResult> Attendance(int courseId, DateTime? date)
        {
            if (!IsInstructor()) return RedirectToAction("Login", "Account");

            var course = await _courseService.GetCourseByIdAsync(courseId);
            if (course == null) return NotFound("Course not found.");

            var selectedDate = date ?? DateTime.Today;

            var students = await _studentRepo.GetAll()
                .Include(s => s.Enrollments)
                .Where(s => s.Enrollments.Any(e => e.CourseId == courseId))
                .ToListAsync();

            var records = await _attendanceService.GetAttendanceForCourseOnDateAsync(courseId, selectedDate);
            var attendanceMap = records
                .GroupBy(r => r.StudentId)
                .ToDictionary(g => g.Key, g => g.First().Status);

            ViewBag.Course = course;
            ViewBag.SelectedDate = selectedDate;
            ViewBag.AttendanceMap = attendanceMap;

            return View(students);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitAttendance(int courseId, DateTime date, Dictionary<int, string> statuses)
        {
            if (!IsInstructor()) return RedirectToAction("Login", "Account");

            await _attendanceService.RecordAttendanceAsync(courseId, date, statuses);
            TempData["SuccessMessage"] = "Attendance recorded successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
