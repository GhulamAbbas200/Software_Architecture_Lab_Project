using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using LMS.Models;

namespace LMS.Data
{
    public static class DbInitializer
    {
        public static void Initialize(LmsDbContext context)
        {
            context.Database.EnsureCreated();

            // Look for any users.
            if (context.Users.Any())
            {
                return;   // DB has been seeded
            }

            // Create default admin user
            var adminUser = new User
            {
                Username = "admin",
                PasswordHash = HashPassword("admin123"),
                Role = "Admin"
            };
            context.Users.Add(adminUser);

            // Create default instructor user & instructor record
            var instructorUser = new User
            {
                Username = "instructor",
                PasswordHash = HashPassword("instructor123"),
                Role = "Instructor"
            };
            context.Users.Add(instructorUser);
            context.SaveChanges();

            var instructor = new Instructor
            {
                UserId = instructorUser.UserId,
                Name = "Dr. Robert Hill",
                Department = "Computer Science"
            };
            context.Instructors.Add(instructor);

            // Create default student user & student record
            var studentUser = new User
            {
                Username = "student",
                PasswordHash = HashPassword("student123"),
                Role = "Student"
            };
            context.Users.Add(studentUser);
            context.SaveChanges();

            var student = new Student
            {
                UserId = studentUser.UserId,
                Name = "Alice Smith",
                Email = "alice.smith@university.edu"
            };
            context.Students.Add(student);
            context.SaveChanges();

            // Seed courses
            var course1 = new Course
            {
                Title = "System Architecture Lab",
                Description = "Lab work demonstrating design patterns (Singleton, Factory, Adapter), SOLID principles, and layered architectures.",
                InstructorId = instructor.InstructorId
            };
            var course2 = new Course
            {
                Title = "Enterprise Web Development",
                Description = "Building enterprise software with ASP.NET Core MVC, Entity Framework, and MS SQL Server.",
                InstructorId = instructor.InstructorId
            };
            context.Courses.Add(course1);
            context.Courses.Add(course2);
            context.SaveChanges();

            // Seed assignments
            var assignment1 = new Assignment
            {
                CourseId = course1.CourseId,
                Title = "Design Patterns Lab Submission",
                DueDate = DateTime.Now.AddDays(7)
            };
            var assignment2 = new Assignment
            {
                CourseId = course2.CourseId,
                Title = "Entity Framework Schema Mapping",
                DueDate = DateTime.Now.AddDays(10)
            };
            context.Assignments.Add(assignment1);
            context.Assignments.Add(assignment2);
            context.SaveChanges();

            // Seed enrollment for student in course1
            var enrollment = new Enrollment
            {
                StudentId = student.StudentId,
                CourseId = course1.CourseId,
                EnrollmentDate = DateTime.Now
            };
            context.Enrollments.Add(enrollment);
            context.SaveChanges();

            // Seed Grade
            var grade = new Grade
            {
                AssignmentId = assignment1.AssignmentId,
                StudentId = student.StudentId,
                Score = 95.5m
            };
            context.Grades.Add(grade);
            context.SaveChanges();
        }

        private static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                var builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
