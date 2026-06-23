using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMS.Services.Interfaces;
using LMS.Models;
using System.Linq;

namespace LMS.Controllers
{
    public class AdminController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly IInstructorService _instructorService;
        private readonly ICourseService _courseService;
        private readonly IUserService _userService;
        private readonly ILegacyStudentService _legacyStudentService;

        public AdminController(
            IStudentService studentService,
            IInstructorService instructorService,
            ICourseService courseService,
            IUserService userService,
            ILegacyStudentService legacyStudentService)
        {
            _studentService = studentService;
            _instructorService = instructorService;
            _courseService = courseService;
            _userService = userService;
            _legacyStudentService = legacyStudentService;
        }

        private bool IsAdmin()
        {
            var role = HttpContext.Session.GetString("Role");
            return role == "Admin";
        }

        // ================= USER CRUD =================
        public async Task<IActionResult> Users()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var users = await _userService.GetAllUsersAsync();
            return View(users);
        }

        [HttpGet]
        public IActionResult CreateUser()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View(new User());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(User user, string password)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            if (string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("PasswordHash", "Password is required.");
                return View(user);
            }
            var created = await _userService.RegisterUserAsync(user.Username, password, user.Role);
            if (created == null)
            {
                ModelState.AddModelError("Username", "Username already exists.");
                return View(user);
            }
            return RedirectToAction(nameof(Users));
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(User user, string? newPassword)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            await _userService.UpdateUserAsync(user, newPassword);
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            await _userService.DeleteUserAsync(id);
            return RedirectToAction(nameof(Users));
        }


        // ================= STUDENT CRUD =================
        public async Task<IActionResult> Students()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var students = await _studentService.GetAllStudentsAsync();
            return View(students);
        }

        [HttpGet]
        public IActionResult CreateStudent()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View(new Student());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStudent(Student student, string username, string password)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError(string.Empty, "Username and password are required.");
                return View(student);
            }

            if (await _userService.UserExistsAsync(username))
            {
                ModelState.AddModelError("Name", "Username already exists.");
                return View(student);
            }

            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                var user = await _userService.RegisterUserAsync(username, password, "Student");
                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Failed to register user account.");
                    return View(student);
                }

                var autoStudent = await _studentService.GetStudentByUserIdAsync(user.UserId);
                if (autoStudent != null)
                {
                    autoStudent.Name = student.Name;
                    autoStudent.Email = student.Email;
                    await _studentService.UpdateStudentAsync(autoStudent);
                }
                else
                {
                    student.UserId = user.UserId;
                    await _studentService.CreateStudentAsync(student);
                }

                return RedirectToAction(nameof(Students));
            }
            return View(student);
        }

        [HttpGet]
        public async Task<IActionResult> EditStudent(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditStudent(Student student)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            if (ModelState.IsValid)
            {
                await _studentService.UpdateStudentAsync(student);
                return RedirectToAction(nameof(Students));
            }
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            
            try
            {
                var student = await _studentService.GetStudentByIdAsync(id);
                if (student != null)
                {
                    if (student.UserId > 0)
                    {
                        await _userService.DeleteUserAsync(student.UserId);
                    }
                    else
                    {
                        await _studentService.DeleteStudentAsync(id);
                    }
                    TempData["SuccessMessage"] = "Student deleted successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Student not found.";
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Cannot delete this student because they have recorded grades or active courses. Please remove their records first.";
            }
            return RedirectToAction(nameof(Students));
        }


        // ================= INSTRUCTOR CRUD =================
        public async Task<IActionResult> Instructors()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var instructors = await _instructorService.GetAllInstructorsAsync();
            return View(instructors);
        }

        [HttpGet]
        public IActionResult CreateInstructor()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View(new Instructor());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateInstructor(Instructor instructor, string username, string password)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError(string.Empty, "Username and password are required.");
                return View(instructor);
            }

            if (await _userService.UserExistsAsync(username))
            {
                ModelState.AddModelError("Name", "Username already exists.");
                return View(instructor);
            }

            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                var user = await _userService.RegisterUserAsync(username, password, "Instructor");
                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Failed to register user account.");
                    return View(instructor);
                }

                var autoInstructor = await _instructorService.GetInstructorByUserIdAsync(user.UserId);
                if (autoInstructor != null)
                {
                    autoInstructor.Name = instructor.Name;
                    autoInstructor.Department = instructor.Department;
                    await _instructorService.UpdateInstructorAsync(autoInstructor);
                }
                else
                {
                    instructor.UserId = user.UserId;
                    await _instructorService.CreateInstructorAsync(instructor);
                }

                return RedirectToAction(nameof(Instructors));
            }
            return View(instructor);
        }

        [HttpGet]
        public async Task<IActionResult> EditInstructor(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var instructor = await _instructorService.GetInstructorByIdAsync(id);
            if (instructor == null) return NotFound();
            return View(instructor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditInstructor(Instructor instructor)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            if (ModelState.IsValid)
            {
                await _instructorService.UpdateInstructorAsync(instructor);
                return RedirectToAction(nameof(Instructors));
            }
            return View(instructor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteInstructor(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            try
            {
                var instructor = await _instructorService.GetInstructorByIdAsync(id);
                if (instructor != null)
                {
                    if (instructor.UserId > 0)
                    {
                        await _userService.DeleteUserAsync(instructor.UserId);
                    }
                    else
                    {
                        await _instructorService.DeleteInstructorAsync(id);
                    }
                    TempData["SuccessMessage"] = "Instructor deleted successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Instructor not found.";
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Cannot delete this instructor because they are assigned to one or more courses. Please reassign or delete their courses first.";
            }
            return RedirectToAction(nameof(Instructors));
        }


        // ================= COURSE CRUD =================
        public async Task<IActionResult> Courses()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var courses = await _courseService.GetAllCoursesAsync();
            return View(courses);
        }

        [HttpGet]
        public async Task<IActionResult> CreateCourse()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            ViewBag.Instructors = await _instructorService.GetAllInstructorsAsync();
            return View(new Course());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCourse(Course course)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            if (ModelState.IsValid)
            {
                await _courseService.CreateCourseAsync(course);
                return RedirectToAction(nameof(Courses));
            }
            ViewBag.Instructors = await _instructorService.GetAllInstructorsAsync();
            return View(course);
        }

        [HttpGet]
        public async Task<IActionResult> EditCourse(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var course = await _courseService.GetCourseByIdAsync(id);
            if (course == null) return NotFound();
            ViewBag.Instructors = await _instructorService.GetAllInstructorsAsync();
            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCourse(Course course)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            if (ModelState.IsValid)
            {
                await _courseService.UpdateCourseAsync(course);
                return RedirectToAction(nameof(Courses));
            }
            ViewBag.Instructors = await _instructorService.GetAllInstructorsAsync();
            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            await _courseService.DeleteCourseAsync(id);
            return RedirectToAction(nameof(Courses));
        }


        // ================= LEGACY MIGRATIONS & STATS =================
        [HttpGet]
        public async Task<IActionResult> Migration()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var legacyStudents = await _legacyStudentService.GetLegacyStudentsAsync();
            return View(legacyStudents);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MigrateStudent(int id)
        {
            if (!IsAdmin()) return Json(new { success = false, message = "Unauthorized access." });
            
            bool result = await _legacyStudentService.MigrateStudentAsync(id);
            if (result)
            {
                return Json(new { success = true, message = $"Legacy Student ID {id} has been migrated successfully via StudentAdapter." });
            }
            else
            {
                return Json(new { success = false, message = $"Failed to migrate Legacy Student ID {id}. Check if already migrated." });
            }
        }

        public async Task<IActionResult> Reports()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            
            var courses = await _courseService.GetAllCoursesAsync();
            
            // Generate some statistics
            ViewBag.TotalStudentsCount = (await _studentService.GetAllStudentsAsync()).Count;
            ViewBag.TotalInstructorsCount = (await _instructorService.GetAllInstructorsAsync()).Count;
            ViewBag.TotalCoursesCount = courses.Count;

            return View(courses);
        }
    }
}
