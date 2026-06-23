# Implementation Plan - UCMS (Attendance, Password Change, and Auto-Linking Profiles)

This plan maps the development steps to add student attendance tracking, allow users to change passwords, resolve the instructor course assignments loading bug, and improve the Admin profile creation flow by automatically registering login credentials instead of requiring manual User ID mapping.

---

## User Review Required

> [!IMPORTANT]
> **Attendance Status Definition**
> We propose using three attendance statuses: **Present**, **Absent**, and **Late**. Instructors will be able to select these for any student on a given date (defaulting to today's date).

> [!IMPORTANT]
> **Profile Account Linking Improvement**
> Currently, to create a Student or Instructor, the Admin has to register a User login first, write down the `UserId`, and then paste it into the Student/Instructor profile form. We will replace this with a unified profile creation screen where the Admin enters Name, Email/Department, Username, and Password in a single form, automatically linking them in the database.

---

## Proposed Changes

### 1. Database & Model Layer (`Models/`, `Data/`)

#### [NEW] [Attendance.cs](file:///c:/Users/Abbas/Desktop/MAJU/Semester%20No%203%20at%20MAJU(6th)/System%20Architecture%20Lab/Project/LMS/Models/Attendance.cs)
```csharp
using System;

namespace LMS.Models
{
    public class Attendance
    {
        public int AttendanceId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } = "Present"; // "Present", "Absent", "Late"

        // Navigation Properties
        public Student? Student { get; set; }
        public Course? Course { get; set; }
    }
}
```

#### [MODIFY] [LmsDbContext.cs](file:///c:/Users/Abbas/Desktop/MAJU/Semester%20No%203%20at%20MAJU(6th)/System%20Architecture%20Lab/Project/LMS/Data/LmsDbContext.cs)
* Add `public DbSet<Attendance> Attendances => Set<Attendance>();`.
* Configure composite mappings or restrictions:
  ```csharp
  modelBuilder.Entity<Attendance>()
      .HasOne(a => a.Student)
      .WithMany()
      .HasForeignKey(a => a.StudentId)
      .OnDelete(DeleteBehavior.Cascade);
  ```

---

### 2. Business Services Layer (`Services/`)

#### [NEW] [IAttendanceService.cs](file:///c:/Users/Abbas/Desktop/MAJU/Semester%20No%203%20at%20MAJU(6th)/System%20Architecture%20Lab/Project/LMS/Services/Interfaces/IAttendanceService.cs)
```csharp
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
```

#### [NEW] [AttendanceService.cs](file:///c:/Users/Abbas/Desktop/MAJU/Semester%20No%203%20at%20MAJU(6th)/System%20Architecture%20Lab/Project/LMS/Services/Implementations/AttendanceService.cs)
Saves or updates attendance records and logs successfully recorded sessions.

#### [MODIFY] [ICourseService.cs / CourseService.cs](file:///c:/Users/Abbas/Desktop/MAJU/Semester%20No%203%20at%20MAJU(6th)/System%20Architecture%20Lab/Project/LMS/Services/Implementations/CourseService.cs)
Fix the assignment loading bug: Ensure course retrievals include `.Include(c => c.Assignments)` in queries.

---

### 3. Controller Actions & Views (`Controllers/`, `Views/`)

#### Account Controller (`AccountController.cs` & `Views/Account/ChangePassword.cshtml`)
* `ChangePassword()` (GET & POST) endpoints. Allows logged-in users to update their credentials.
* Re-hash new passwords using the SHA-256 algorithm.

#### Admin Controller (`AdminController.cs` & Views)
* Update `CreateStudent(Student student, string username, string password)` and `CreateInstructor(Instructor instructor, string username, string password)` to automatically register the login account first, link the `UserId`, and save the profile.

#### Instructor Controller (`InstructorController.cs` & `Views/Instructor/Attendance.cshtml`)
* `Attendance(int courseId, DateTime? date)`: Render student list with radio buttons to log "Present", "Absent", or "Late".
* `SubmitAttendance(int courseId, DateTime date, Dictionary<int, string> statuses)`: Save logs and redirect to course view.

#### Student Controller (`StudentController.cs` & `Views/Student/Attendance.cshtml`)
* `Attendance()`: Show attendance statistics per course (e.g. total present days / total attendance logs).

---

## Verification Plan

### Automated Tests
* Unit test coverage checking that saving duplicate attendance updates the existing row instead of adding a new one.

### Manual Verification
* Log in as an Admin, register a student directly with username/password, and verify they can log in immediately.
* Log in as an Instructor, go to a course, click **Mark Attendance**, log attendance statuses, and verify they save.
* Log in as a Student, click **My Attendance**, and verify the stats and percentage match.
* Test the **Change Password** flow for all three user roles.
