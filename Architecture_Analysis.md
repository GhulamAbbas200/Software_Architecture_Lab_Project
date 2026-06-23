# 🏗️ LMS Project — Software Architecture Analysis

> **System Architecture Lab — Project Evaluation Document**  
> **Project:** Learning Management System (LMS)  
> **Technology:** ASP.NET Core 8.0 MVC, Entity Framework Core, SQL Server

---

## Table of Contents

1. [MVC Structure](#1--mvc-structure-model-view-controller)
2. [Entity Framework](#2--entity-framework-orm)
3. [Singleton Pattern](#3--singleton-pattern)
4. [Factory Method Pattern](#4--factory-method-pattern)
5. [Adapter Pattern](#5--adapter-pattern)
6. [DRY Principle](#6--dry-principle-dont-repeat-yourself)
7. [YAGNI Principle](#7--yagni-principle-you-arent-gonna-need-it)
8. [SOLID Principles (All 5)](#8--solid-principles)
9. [Additional Architectures Found](#9--additional-architectures-found)
   - Repository Pattern
   - Dependency Injection
   - Layered (N-Tier) Architecture
   - Separation of Concerns
10. [Database — Everything You Need to Know](#10--database--everything-you-need-to-know)
    - How the Database is Connected
    - All 8 Database Tables
    - Entity Relationship Diagram (ERD)
    - Fluent API Relationships
    - Navigation Properties
    - Eager Loading
    - Code-First Approach
    - Database Seeding
    - Data Flow (User → Database)

---

## 1. 📐 MVC Structure (Model-View-Controller)

### What is it?

MVC splits the application into three separate parts so each part has one clear job:

- **Model** = The data (what information exists — students, courses, grades)
- **View** = The UI (what the user actually sees on the screen — HTML pages)
- **Controller** = The brain (handles user actions and decides what data to show)

Think of it like a restaurant: the **Model** is the food ingredients, the **Controller** is the waiter who takes your order, and the **View** is the plate the food is served on.

### Where is it implemented?

| Layer | Folder | Files |
|-------|--------|-------|
| **Models** | `Models/` | `User.cs`, `Student.cs`, `Course.cs`, `Instructor.cs`, `Enrollment.cs`, `Assignment.cs`, `Grade.cs`, `Attendance.cs` |
| **Views** | `Views/` | `Views/Admin/`, `Views/Student/`, `Views/Instructor/`, `Views/Account/`, `Views/Home/`, `Views/Shared/` |
| **Controllers** | `Controllers/` | `AdminController.cs`, `StudentController.cs`, `InstructorController.cs`, `AccountController.cs`, `HomeController.cs` |

### How it works in this project

The MVC routing is configured in **Program.cs** (Lines 83–85):

```csharp
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

When a user visits `/Admin/Students`, ASP.NET Core calls the `Students()` method in `AdminController`, which fetches the student data (Model), and sends it to the `Students.cshtml` View to display.

---

## 2. 🗄️ Entity Framework (ORM)

### What is it?

Entity Framework (EF) lets you talk to your SQL Server database using C# code instead of writing raw SQL queries. You create C# classes (models), and EF automatically maps them to database tables.

It's like having a translator between your C# code and the database.

### Where is it implemented?

| File | Purpose |
|------|---------|
| `Data/LmsDbContext.cs` | **The database context** — tells EF which tables exist (`DbSet<User>`, `DbSet<Student>`, `DbSet<Course>`, etc.) and how they are related (foreign keys, cascade delete rules) |
| `Data/DbInitializer.cs` | **Database seeder** — automatically fills the database with sample data (admin user, instructor, student, courses) when the app first runs |
| `LMS.csproj` (Lines 10–19) | EF NuGet packages: `Microsoft.EntityFrameworkCore` v8.0.4 + `SqlServer` + `Design` + `Tools` |
| `Program.cs` (Lines 19–20) | Registers DbContext with SQL Server connection string |
| All **Model** files | Each model class = one database table (e.g., `Student` class → `Students` table) |

### Key EF features used

- **Fluent API** for relationships in `LmsDbContext.cs` (Lines 19–108) — e.g., `HasOne`, `WithMany`, `HasForeignKey`, `OnDelete`
- **Navigation Properties** in models — e.g., `Student.Enrollments`, `Course.Instructor`
- **Eager Loading** with `.Include()` in services — e.g., `_courseRepo.GetAll().Include(c => c.Instructor)`
- **Code-First approach** — the database schema is generated from C# classes, not the other way around

### Example — LmsDbContext.cs:

```csharp
public class LmsDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Course> Courses => Set<Course>();
    // ... more DbSets

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Fluent API relationship: A Student belongs to one User
        modelBuilder.Entity<Student>()
            .HasOne(s => s.User)
            .WithOne(u => u.Student)
            .HasForeignKey<Student>(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
```

---

## 3. 🔒 Singleton Pattern

### What is it?

Singleton means: **only ONE copy of this class can ever exist in the entire application**. No matter how many times you ask for it, you always get the same single object.

Think of it like a school having only one principal — everyone talks to the same principal, not a new one each time.

### Where is it implemented?

**File:** `DesignPatterns/Singleton/CourseManagementLogger.cs`

```csharp
public sealed class CourseManagementLogger
{
    // Only ONE instance is ever created (using Lazy<T> for thread-safety)
    private static readonly Lazy<CourseManagementLogger> _instance = 
        new Lazy<CourseManagementLogger>(() => new CourseManagementLogger());

    // Constructor is PRIVATE — nobody outside can do "new CourseManagementLogger()"
    private CourseManagementLogger()
    {
        _logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lms_audit.log");
    }

    // Everyone calls this to get the SAME single instance
    public static CourseManagementLogger GetInstance() => _instance.Value;

    public void Log(string message)
    {
        lock (_lockObj)  // Thread-safe file writing
        {
            using var writer = new StreamWriter(_logFilePath, true);
            writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}");
        }
    }
}
```

### Singleton characteristics visible in the code

| # | Characteristic | How it's implemented |
|---|---------------|---------------------|
| 1 | `sealed` class | Cannot be inherited (Line 6) |
| 2 | `private` constructor | Prevents `new CourseManagementLogger()` from outside (Line 14) |
| 3 | `static readonly Lazy<T>` | Guarantees only one instance, even with multiple threads (Lines 8–9) |
| 4 | `GetInstance()` method | The only way to access the single instance (Line 19) |
| 5 | `lock` object | Ensures thread-safe file writes (Line 23) |

### Where is the Singleton used?

| File | Line |
|------|------|
| `Services/Implementations/UserService.cs` | `_logger = CourseManagementLogger.GetInstance();` (Line 29) |
| `Services/Implementations/EnrollmentService.cs` | `_logger = CourseManagementLogger.GetInstance();` (Line 21) |
| `Services/Implementations/LegacyStudentService.cs` | `_logger = CourseManagementLogger.GetInstance();` (Line 32) |

All three services share the **exact same logger instance**, and all log messages go to the same `lms_audit.log` file.

---

## 4. 🏭 Factory Method Pattern

### What is it?

The Factory Method creates **different types of objects** based on some input, without the caller needing to know which exact class is being created.

Think of it like a vending machine — you press a button (Admin, Student, Instructor) and the machine gives you a different product each time, but you don't need to know how it's made inside.

### Where is it implemented?

| File | Role |
|------|------|
| `DesignPatterns/Factory/IDashboardViewModel.cs` | **Common Interface** — defines what every dashboard must have (`Role`, `WelcomeMessage`) |
| `DesignPatterns/Factory/DashboardFactory.cs` | **The Factory** — `CreateDashboard(role, userId)` returns a different dashboard based on role |
| `DesignPatterns/Factory/ViewModels/AdminDashboardViewModel.cs` | **Product A** — Admin dashboard with total counts |
| `DesignPatterns/Factory/ViewModels/InstructorDashboardViewModel.cs` | **Product B** — Instructor dashboard with assigned courses |
| `DesignPatterns/Factory/ViewModels/StudentDashboardViewModel.cs` | **Product C** — Student dashboard with enrollments & grades |

### How it works

```csharp
// DashboardFactory.cs — CreateDashboard() method:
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
            return new InstructorDashboardViewModel { ... };

        case "Student":
            return new StudentDashboardViewModel { ... };

        default:
            throw new ArgumentException("Invalid user role");
    }
}
```

### Where is the Factory used?

In **HomeController.cs** (Lines 35–36):

```csharp
// The controller doesn't care WHICH dashboard type is returned — the factory handles it
var viewModel = _dashboardFactory.CreateDashboard(role, userId.Value);
return View(viewModel);
```

The `HomeController` doesn't need `if/else` blocks for each role — the Factory takes care of creating the correct dashboard. If you add a new role in the future, you only modify the Factory, not the Controller.

---

## 5. 🔌 Adapter Pattern

### What is it?

The Adapter Pattern converts an **old/incompatible format into a new format** that your system can understand.

Think of it like a travel power adapter — your Pakistani plug doesn't fit in a European socket, so you use an adapter to bridge the gap. The legacy system has different field names, and the adapter translates them.

### Where is it implemented?

| File | Role |
|------|------|
| `Models/LegacyStudent.cs` | **Old system format** — uses `Std_ID`, `Std_Name`, `Std_Email` (legacy naming) |
| `Models/Student.cs` | **New system format** — uses `StudentId`, `Name`, `Email` (modern naming) |
| `DesignPatterns/Adapter/StudentAdapter.cs` | **The Adapter** — translates Legacy → Modern |

### How the mapping works

```csharp
// LegacyStudent.cs (OLD format)
public class LegacyStudent
{
    public int Std_ID { get; set; }
    public string Std_Name { get; set; }
    public string Std_Email { get; set; }
}

// Student.cs (NEW format)
public class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}

// StudentAdapter.cs (THE ADAPTER — bridges old → new)
public class StudentAdapter
{
    private readonly LegacyStudent _legacyStudent;

    public StudentAdapter(LegacyStudent legacyStudent)
    {
        _legacyStudent = legacyStudent;
    }

    public Student GetStudent()
    {
        return new Student
        {
            StudentId = _legacyStudent.Std_ID,    // Std_ID   → StudentId
            Name      = _legacyStudent.Std_Name,   // Std_Name → Name
            Email     = _legacyStudent.Std_Email    // Std_Email → Email
        };
    }
}
```

### Where is the Adapter used?

In **LegacyStudentService.cs** (Lines 79–80) during student migration:

```csharp
var adapter = new StudentAdapter(legacyStudent);
var adaptedStudent = adapter.GetStudent();

// Now we can use adaptedStudent.Name and adaptedStudent.Email 
// instead of dealing with Std_Name and Std_Email
existingStudent.Name = adaptedStudent.Name;
existingStudent.Email = adaptedStudent.Email;
```

The Admin triggers migration from **AdminController.cs** → `MigrateStudent()` action (Lines 362–377).

---

## 6. ♻️ DRY Principle (Don't Repeat Yourself)

### What is it?

DRY means: **write code once and reuse it everywhere** instead of copy-pasting the same logic in 10 places. If you need to change something, you change it in ONE place, and it's updated everywhere.

Think of it like a contact saved in your phone — you don't write the number on 5 separate papers; you save it once and refer to it whenever needed.

### Where is it implemented?

### Example 1: Generic Repository (One class for ALL database operations)

Instead of writing separate `StudentRepository`, `CourseRepository`, `InstructorRepository` (repeating the same Add/Update/Delete/GetAll code 8 times), the project uses ONE generic repository:

**Files:** `Data/Repositories/IRepository.cs` + `Data/Repositories/Repository.cs`

```csharp
// ONE class handles ALL entity types — Student, Course, Instructor, etc.
public class Repository<T> : IRepository<T> where T : class
{
    public IQueryable<T> GetAll() => _dbSet;
    public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
    public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
    public void Update(T entity) => _dbSet.Update(entity);
    public void Delete(T entity) => _dbSet.Remove(entity);
    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}
```

Without DRY, you would have 8 separate repository classes all with the same CRUD code. With DRY, it's written once and works for every entity.

### Example 2: Service Layer avoids repeating business logic in controllers

The CRUD operations are written once in service classes (`StudentService`, `CourseService`, etc.) and called from multiple places. The controller never directly accesses the database — it calls the service.

### Example 3: Role-checking helper methods

Each controller has a private helper to check authorization instead of repeating the session check code:

```csharp
// Written ONCE in AdminController (Lines 33–37)
private bool IsAdmin()
{
    var role = HttpContext.Session.GetString("Role");
    return role == "Admin";
}
// Then reused in EVERY action method:
if (!IsAdmin()) return RedirectToAction("Login", "Account");
```

Same pattern in `StudentController.cs` (`IsStudent()`) and `InstructorController.cs` (`IsInstructor()`).

### Example 4: `HashPassword()` reused

The password hashing logic exists in `UserService.cs` (Lines 139–151) and is called from `ValidateUserAsync()`, `RegisterUserAsync()`, and `UpdateUserAsync()` — written once, used three times.

---

## 7. 🚫 YAGNI Principle (You Aren't Gonna Need It)

### What is it?

YAGNI means: **don't build features you don't need right now**. Only code what's required today. Don't add extra complexity "just in case" someone might need it someday.

Think of it like packing for a trip — pack only what you'll actually wear, not your entire wardrobe "just in case."

### Where is it implemented?

### Example 1: Simple Session Authentication

Instead of implementing the full ASP.NET Identity system (with roles, claims, tokens, two-factor auth, email confirmation, password recovery, etc.), the project uses **simple session-based login** — just what's needed:

```csharp
// AccountController.cs (Lines 46–48)
HttpContext.Session.SetInt32("UserId", user.UserId);
HttpContext.Session.SetString("Username", user.Username);
HttpContext.Session.SetString("Role", user.Role);
```

Full Identity Framework would be overkill for a lab project — YAGNI in action.

### Example 2: Models have only necessary properties

The `Student.cs` model only has `StudentId`, `UserId`, `Name`, `Email` — no unnecessary fields like `Address`, `PhoneNumber`, `DateOfBirth`, `ProfilePicture`, etc. Only what the LMS actually uses.

### Example 3: No over-engineered features

- No REST API endpoints (only MVC views — because the project doesn't need an API)
- No caching layer (the data volume is small, so caching would be unnecessary complexity)
- No message queues or background job processors
- The `LoginViewModel` has only `Username` and `Password` — nothing extra

### Example 4: Simple string-based roles

Roles are stored as simple strings (`"Admin"`, `"Student"`, `"Instructor"`) in `User.cs` (Line 8), not a complex role management system with permissions tables.

---

## 8. 🏛️ SOLID Principles

### S — Single Responsibility Principle (SRP)

**What is it?** Each class should have **ONE job** and **ONE reason to change**. A class that does too many things is hard to maintain.

**Where is it implemented?**

| Class | Its ONE responsibility |
|-------|----------------------|
| `AdminController.cs` | Handle HTTP requests for admin pages only |
| `StudentService.cs` | Business logic for student operations only |
| `CourseService.cs` | Business logic for course operations only |
| `UserService.cs` | User authentication, registration, management only |
| `CourseManagementLogger.cs` | Logging to audit file only |
| `LmsDbContext.cs` | Database configuration and schema only |
| `DashboardFactory.cs` | Creating the right dashboard only |
| `StudentAdapter.cs` | Converting legacy student to modern student only |

Each service handles only ONE entity type. The controller doesn't do database work. The model doesn't do business logic. Everything has one clear job.

---

### O — Open/Closed Principle (OCP)

**What is it?** Classes should be **open for extension** (you can add new behavior) but **closed for modification** (you don't need to edit existing code to add new behavior).

**Where is it implemented?**

**Factory Pattern — Add new roles without modifying existing ViewModels:**

The `IDashboardViewModel` interface is open for extension:
- Currently: `AdminDashboardViewModel`, `InstructorDashboardViewModel`, `StudentDashboardViewModel` all implement it
- To add a **new role** (e.g., "Parent"), you **create a new class** `ParentDashboardViewModel` implementing `IDashboardViewModel` and add one case in the factory — you **never modify** the existing Admin/Student/Instructor classes

**Generic Repository — Works for any new entity:**

`Repository.cs` — If you add a new model (e.g., `Department`), you don't modify `Repository<T>`. You just register `IRepository<Department>` and it works out of the box.

**Service Interfaces:**

Adding a new service (e.g., `INotificationService`) doesn't require modifying any existing service.

---

### L — Liskov Substitution Principle (LSP)

**What is it?** Any child class should be able to **replace its parent class without breaking anything**. If your code expects a parent type, any child type should work perfectly.

**Where is it implemented?**

**Dashboard ViewModels:**

```
IDashboardViewModel (parent interface)
   ├── AdminDashboardViewModel      ← can substitute for IDashboardViewModel ✅
   ├── InstructorDashboardViewModel  ← can substitute for IDashboardViewModel ✅
   └── StudentDashboardViewModel     ← can substitute for IDashboardViewModel ✅
```

In `HomeController.cs` (Line 36):

```csharp
IDashboardViewModel viewModel = _dashboardFactory.CreateDashboard(role, userId.Value);
return View(viewModel);
```

The controller receives an `IDashboardViewModel` — it could be ANY of the three types, and it works perfectly. You can substitute any child for the parent without breaking anything.

**IRepository<T> / Repository<T>:**

Any `IRepository<Student>`, `IRepository<Course>`, `IRepository<Instructor>` can be used wherever `IRepository<T>` is expected — they all follow the same contract.

---

### I — Interface Segregation Principle (ISP)

**What is it?** Don't force a class to implement methods it doesn't need. Make **small, focused interfaces** instead of one giant interface.

Think of it like a TV remote — you don't want a universal remote with 200 buttons when you only need 5.

**Where is it implemented?**

Each service has **its own separate, focused interface**:

| Interface | Number of Methods |
|-----------|:-:|
| `ICourseService.cs` | 6 |
| `IStudentService.cs` | 6 |
| `IUserService.cs` | 7 |
| `IInstructorService.cs` | 6 |
| `IEnrollmentService.cs` | 4 |
| `IAssignmentService.cs` | 5 |
| `IGradeService.cs` | 4 |
| `IAttendanceService.cs` | 4 |
| `ILegacyStudentService.cs` | 2 |
| `IDashboardViewModel.cs` | 2 properties |

Instead of having one massive `ILmsService` with 50+ methods that every class would need to implement, the project has **9 small, focused interfaces**. A class that only needs course operations depends on `ICourseService` — it never sees student or grade methods.

---

### D — Dependency Inversion Principle (DIP)

**What is it?** High-level code (controllers) should NOT depend on low-level code (database access) directly. Both should depend on **abstractions (interfaces)**.

Think of it like a charger — your phone depends on the USB port (abstraction), not on a specific cable brand.

**Where is it implemented?**

**Controllers depend on interfaces, NOT concrete classes:**

```csharp
// AdminController.cs — depends on INTERFACES (abstractions), not implementations
public class AdminController : Controller
{
    private readonly IStudentService _studentService;    // ← Interface, not StudentService
    private readonly ICourseService _courseService;       // ← Interface, not CourseService
    private readonly IUserService _userService;           // ← Interface, not UserService
}
```

**Services depend on IRepository<T>, NOT Repository<T>:**

```csharp
// CourseService.cs — depends on the INTERFACE
public class CourseService : ICourseService
{
    private readonly IRepository<Course> _courseRepo;  // ← Interface, not concrete Repository<Course>
}
```

**Registered via Dependency Injection in Program.cs (Lines 35–46):**

```csharp
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<ICourseService, CourseService>();
// ... etc.
```

The mapping from interface → implementation is defined in ONE place. If you want to swap `StudentService` for a `MockStudentService` (for testing), you change ONE line — nothing else needs to change.

---

## 9. 🔍 Additional Architectures Found

### 9.1 Repository Pattern

**What is it?** A layer between your business logic and your database that hides all the database details. Your services don't know or care whether data comes from SQL Server, a file, or an API — they just call `GetAll()`, `AddAsync()`, etc.

**Where is it implemented?**

| File | Purpose |
|------|---------|
| `Data/Repositories/IRepository.cs` | The generic interface: `GetAll()`, `GetByIdAsync()`, `AddAsync()`, `Update()`, `Delete()`, `SaveChangesAsync()` |
| `Data/Repositories/Repository.cs` | The implementation using EF Core `DbSet<T>` |

This is a **Generic Repository** — one class works for all entities: `IRepository<Student>`, `IRepository<Course>`, `IRepository<User>`, etc.

---

### 9.2 Dependency Injection (DI) Pattern

**What is it?** Instead of a class creating its own dependencies (`new StudentService()`), the dependencies are **injected from outside** through the constructor. ASP.NET Core's built-in DI container handles this automatically.

Think of it like food delivery — you don't cook (create) the food yourself; someone brings it to your door (constructor).

**Where is it implemented?**

**Registration** in `Program.cs` (Lines 35–49):

```csharp
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IInstructorService, InstructorService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();
builder.Services.AddScoped<IGradeService, GradeService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ILegacyStudentService, LegacyStudentService>();
builder.Services.AddScoped<DashboardFactory>();
```

**Constructor Injection** used in EVERY controller and service:

- `AdminController` — receives 5 services via constructor
- `StudentController` — receives 6 dependencies via constructor
- `InstructorController` — receives 7 dependencies via constructor
- All service classes also receive their `IRepository<T>` via constructor injection

---

### 9.3 Layered (N-Tier) Architecture

**What is it?** The application is organized in stacked layers where each layer only talks to the layer directly below it.

Think of it like a burger — bun, lettuce, patty, bun — each layer sits on top of the next one.

**Where is it implemented?**

```
┌─────────────────────────────────────────────────┐
│  PRESENTATION LAYER  (Views/ + Controllers/)    │  ← User sees this
├─────────────────────────────────────────────────┤
│  BUSINESS LOGIC LAYER  (Services/)              │  ← Rules & logic live here
├─────────────────────────────────────────────────┤
│  DATA ACCESS LAYER  (Data/Repositories/ + EF)   │  ← Talks to the database
├─────────────────────────────────────────────────┤
│  DATABASE  (SQL Server)                         │  ← Stores everything
└─────────────────────────────────────────────────┘
```

| Layer | Folder | Example |
|-------|--------|---------|
| Presentation | `Controllers/` + `Views/` | `AdminController` calls `_studentService.GetAllStudentsAsync()` |
| Business Logic | `Services/` | `StudentService` calls `_studentRepo.GetAll()` |
| Data Access | `Data/Repositories/` | `Repository<T>` calls EF Core `DbSet<T>` methods |
| Database | SQL Server | Configured via `appsettings.json` connection string |

Controllers **never** access the database directly. They always go through Services → Repositories → Database.

---

### 9.4 Separation of Concerns (SoC)

**What is it?** Each part of the application deals with ONE concern (one area of functionality) and doesn't mix with others. The UI doesn't contain database code. The database layer doesn't contain HTML.

**Where is it implemented?**

| Concern | Handled by | NOT mixed with |
|---------|-----------|----------------|
| UI / Display | `Views/` (.cshtml files) | No C# business logic in views |
| Request Handling | `Controllers/` | No database code in controllers |
| Business Rules | `Services/` | No HTTP/session code in services |
| Database Access | `Data/Repositories/` | No business logic in repositories |
| Data Structure | `Models/` | Just properties, no logic |
| Design Patterns | `DesignPatterns/` | Separated into its own folder |
| Presentation Models | `ViewModels/` | Separate from database models |
| Configuration | `Program.cs` | All DI registrations and middleware in one place |

The project even separates design patterns into their own folder structure:

```
DesignPatterns/
├── Singleton/    → CourseManagementLogger.cs
├── Factory/      → DashboardFactory.cs + ViewModels/
└── Adapter/      → StudentAdapter.cs
```

---

## 10. 🗃️ Database — Everything You Need to Know

This section covers **every detail** about how the database works in this project — how it's connected, what tables exist, how they relate to each other, how data is seeded, and how the application reads/writes data.

---

### 10.1 How the Database is Connected

The database connection involves **3 files** working together:

#### Step 1: Connection String — `appsettings.json`

This file stores the address of your SQL Server database:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=DESKTOP-BSVHRGN;Database=LmsDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

**Breaking down the connection string:**

| Part | Meaning |
|------|---------|
| `Server=DESKTOP-BSVHRGN` | The name of the computer running SQL Server (your PC name) |
| `Database=LmsDb` | The database name — EF will create this if it doesn't exist |
| `Trusted_Connection=True` | Uses Windows Authentication (your Windows login) instead of a SQL password |
| `TrustServerCertificate=True` | Trusts the SSL certificate of the server (needed for local development) |
| `MultipleActiveResultSets=true` | Allows multiple queries to run at the same time on the same connection |

#### Step 2: Register DbContext — `Program.cs` (Lines 19–20)

This tells ASP.NET Core: "Use `LmsDbContext` as the database, and connect using the connection string from appsettings.json":

```csharp
builder.Services.AddDbContext<LmsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```

- `AddDbContext<LmsDbContext>` = Register the database context with the DI container
- `UseSqlServer(...)` = Use SQL Server as the database provider (not SQLite, not PostgreSQL)
- `GetConnectionString("DefaultConnection")` = Read the connection string from `appsettings.json`

#### Step 3: The DbContext Class — `Data/LmsDbContext.cs`

This is the **main bridge** between your C# code and the SQL Server database. It tells Entity Framework:
- **Which tables exist** (via `DbSet<T>` properties)
- **How tables are related** (via Fluent API in `OnModelCreating`)

```csharp
public class LmsDbContext : DbContext
{
    public LmsDbContext(DbContextOptions<LmsDbContext> options) : base(options) { }

    // Each DbSet<T> = one database table
    public DbSet<User> Users => Set<User>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Instructor> Instructors => Set<Instructor>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
}
```

#### The Connection Flow (Visual)

```
┌──────────────────┐     reads      ┌────────────────────┐
│  appsettings.json │ ──────────── → │     Program.cs      │
│  (connection      │                │ AddDbContext<       │
│   string)         │                │  LmsDbContext>()    │
└──────────────────┘                └─────────┬──────────┘
                                              │ registers
                                              ▼
                                    ┌────────────────────┐
                                    │   LmsDbContext.cs    │
                                    │  (DbSet<User>,      │
                                    │   DbSet<Student>,   │
                                    │   DbSet<Course>...) │
                                    └─────────┬──────────┘
                                              │ connects via
                                              │ EF Core SqlServer
                                              ▼
                                    ┌────────────────────┐
                                    │   SQL Server         │
                                    │   Database: LmsDb    │
                                    │   Server: DESKTOP-   │
                                    │   BSVHRGN            │
                                    └────────────────────┘
```

---

### 10.2 All Database Tables (8 Tables)

Every C# model class in `Models/` becomes a database table. Here's every table:

#### Table 1: `Users`

**File:** `Models/User.cs`  
**Purpose:** Stores login accounts (every person who can log in)

| Column | Type | Description |
|--------|------|-------------|
| `UserId` | int (PK) | Auto-generated unique ID |
| `Username` | string | Login username |
| `PasswordHash` | string | SHA-256 hashed password (never stored in plain text) |
| `Role` | string | `"Admin"`, `"Student"`, or `"Instructor"` |

```csharp
public class User
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;

    // Navigation Properties
    public Student? Student { get; set; }
    public Instructor? Instructor { get; set; }
}
```

---

#### Table 2: `Students`

**File:** `Models/Student.cs`  
**Purpose:** Stores student profile information

| Column | Type | Description |
|--------|------|-------------|
| `StudentId` | int (PK) | Auto-generated unique ID |
| `UserId` | int (FK → Users) | Links to the User login account |
| `Name` | string | Student's full name |
| `Email` | string | Student's email address |

```csharp
public class Student
{
    public int StudentId { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // Navigation Properties
    public User? User { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
```

---

#### Table 3: `Instructors`

**File:** `Models/Instructor.cs`  
**Purpose:** Stores instructor profile information

| Column | Type | Description |
|--------|------|-------------|
| `InstructorId` | int (PK) | Auto-generated unique ID |
| `UserId` | int (FK → Users) | Links to the User login account |
| `Name` | string | Instructor's full name |
| `Department` | string | Department they belong to |

---

#### Table 4: `Courses`

**File:** `Models/Course.cs`  
**Purpose:** Stores course information

| Column | Type | Description |
|--------|------|-------------|
| `CourseId` | int (PK) | Auto-generated unique ID |
| `Title` | string | Course name (e.g., "System Architecture Lab") |
| `Description` | string | Course description |
| `InstructorId` | int (FK → Instructors) | Which instructor teaches this course |

---

#### Table 5: `Enrollments`

**File:** `Models/Enrollment.cs`  
**Purpose:** Links students to courses (which student is enrolled in which course)

| Column | Type | Description |
|--------|------|-------------|
| `EnrollmentId` | int (PK) | Auto-generated unique ID |
| `StudentId` | int (FK → Students) | Which student |
| `CourseId` | int (FK → Courses) | Which course |
| `EnrollmentDate` | DateTime | When they enrolled |

This is a **junction/bridge table** — it creates a many-to-many relationship between Students and Courses.

---

#### Table 6: `Assignments`

**File:** `Models/Assignment.cs`  
**Purpose:** Stores assignments created by instructors for their courses

| Column | Type | Description |
|--------|------|-------------|
| `AssignmentId` | int (PK) | Auto-generated unique ID |
| `CourseId` | int (FK → Courses) | Which course this assignment belongs to |
| `Title` | string | Assignment name |
| `DueDate` | DateTime | Deadline |

---

#### Table 7: `Grades`

**File:** `Models/Grade.cs`  
**Purpose:** Stores grades given to students for assignments

| Column | Type | Description |
|--------|------|-------------|
| `GradeId` | int (PK) | Auto-generated unique ID |
| `AssignmentId` | int (FK → Assignments) | Which assignment |
| `StudentId` | int (FK → Students) | Which student |
| `Score` | decimal | The grade score (e.g., 95.5) |

---

#### Table 8: `Attendances`

**File:** `Models/Attendance.cs`  
**Purpose:** Tracks student attendance per course per day

| Column | Type | Description |
|--------|------|-------------|
| `AttendanceId` | int (PK) | Auto-generated unique ID |
| `StudentId` | int (FK → Students) | Which student |
| `CourseId` | int (FK → Courses) | Which course |
| `Date` | DateTime | The date |
| `Status` | string | `"Present"`, `"Absent"`, or `"Late"` |

---

### 10.3 Entity Relationship Diagram (ERD)

This shows how all 8 tables are connected to each other:

```
┌───────────────────┐
│       Users        │
│───────────────────│
│ UserId (PK)        │
│ Username           │
│ PasswordHash       │
│ Role               │
└──────┬─────┬──────┘
       │     │
       │ 1:1 │ 1:1
       │     │
       ▼     ▼
┌────────────┐  ┌──────────────┐
│  Students   │  │  Instructors  │
│────────────│  │──────────────│
│StudentId(PK)│  │InstructorId   │
│UserId (FK)  │  │  (PK)         │
│Name         │  │UserId (FK)    │
│Email        │  │Name           │
└──┬───┬───┬─┘  │Department     │
   │   │   │    └──────┬────────┘
   │   │   │           │
   │   │   │           │ 1:Many
   │   │   │           ▼
   │   │   │    ┌──────────────┐
   │   │   │    │   Courses     │
   │   │   │    │──────────────│
   │   │   │    │CourseId (PK)  │
   │   │   │    │Title          │
   │   │   │    │Description    │
   │   │   │    │InstructorId   │
   │   │   │    │  (FK)         │
   │   │   │    └──┬────┬───┬──┘
   │   │   │       │    │   │
   │   │   │       │    │   │ 1:Many
   │   │   │       │    │   ▼
   │   │   │       │    │ ┌──────────────┐
   │   │   │       │    │ │ Assignments   │
   │   │   │       │    │ │──────────────│
   │   │   │       │    │ │AssignmentId   │
   │   │   │       │    │ │  (PK)         │
   │   │   │       │    │ │CourseId (FK)  │
   │   │   │       │    │ │Title          │
   │   │   │       │    │ │DueDate        │
   │   │   │       │    │ └──────┬───────┘
   │   │   │       │    │        │
   │   │   │       │    │        │ 1:Many
   │   │   │       │    │        ▼
   │   │ Many:Many │    │  ┌───────────┐
   │   │ (via      │    │  │  Grades    │
   │   │Enrollments)    │  │───────────│
   │   │   │       │    │  │GradeId(PK)│
   │   │   ▼       ▼    │  │AssignmentId│
   │   │ ┌─────────────┐│  │  (FK)     │
   │   │ │ Enrollments  ││  │StudentId  │
   │   │ │─────────────││  │  (FK)     │
   │   │ │EnrollmentId ││  │Score      │
   │   │ │  (PK)       ││  └───────────┘
   │   │ │StudentId(FK)││
   │   │ │CourseId (FK) ││
   │   │ │EnrollmentDate││
   │   │ └─────────────┘│
   │   │                 │
   │   │    1:Many       │ 1:Many
   │   │                 │
   │   ▼                 ▼
   │ ┌───────────────────────┐
   │ │     Attendances        │
   │ │───────────────────────│
   │ │AttendanceId (PK)       │
   │ │StudentId (FK)          │
   │ │CourseId (FK)           │
   │ │Date                    │
   │ │Status                  │
   │ └───────────────────────┘
   │
   │ (Grades also FK → Students)
   ▼
```

### Relationships Summary Table

| Relationship | Type | Delete Behavior | Meaning |
|-------------|------|----------------|---------|
| User → Student | One-to-One | Cascade | One user account = one student profile. Delete user → delete student too |
| User → Instructor | One-to-One | Cascade | One user account = one instructor profile. Delete user → delete instructor too |
| Instructor → Courses | One-to-Many | Restrict | One instructor teaches many courses. Can't delete instructor if they have courses |
| Student → Enrollments | One-to-Many | Cascade | One student has many enrollments. Delete student → delete their enrollments |
| Course → Enrollments | One-to-Many | Cascade | One course has many enrollments. Delete course → delete its enrollments |
| Course → Assignments | One-to-Many | Cascade | One course has many assignments. Delete course → delete its assignments |
| Assignment → Grades | One-to-Many | Cascade | One assignment has many grades. Delete assignment → delete its grades |
| Student → Grades | One-to-Many | **Restrict** | One student has many grades. Can't delete student via grades (prevents multiple cascade paths) |
| Student → Attendances | One-to-Many | Cascade | One student has many attendance records |
| Course → Attendances | One-to-Many | Cascade | One course has many attendance records |

---

### 10.4 How Relationships are Configured (Fluent API)

All relationships are defined in `Data/LmsDbContext.cs` inside the `OnModelCreating()` method using **Fluent API**. This is how you tell Entity Framework exactly how the tables connect.

#### What is Fluent API?

Instead of using `[ForeignKey]` attributes on your models (Data Annotations), Fluent API lets you configure everything in one place inside `LmsDbContext.cs`. It keeps your model classes clean and puts all database logic together.

#### Every relationship configured:

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // ===== PRIMARY KEYS =====
    modelBuilder.Entity<User>().HasKey(u => u.UserId);
    modelBuilder.Entity<Student>().HasKey(s => s.StudentId);
    modelBuilder.Entity<Instructor>().HasKey(i => i.InstructorId);
    modelBuilder.Entity<Course>().HasKey(c => c.CourseId);
    modelBuilder.Entity<Enrollment>().HasKey(e => e.EnrollmentId);
    modelBuilder.Entity<Assignment>().HasKey(a => a.AssignmentId);
    modelBuilder.Entity<Grade>().HasKey(g => g.GradeId);
    modelBuilder.Entity<Attendance>().HasKey(a => a.AttendanceId);

    // ===== RELATIONSHIP: User ↔ Student (One-to-One) =====
    modelBuilder.Entity<Student>()
        .HasOne(s => s.User)              // A Student has ONE User
        .WithOne(u => u.Student)          // A User has ONE Student
        .HasForeignKey<Student>(s => s.UserId)  // Student.UserId is the FK
        .OnDelete(DeleteBehavior.Cascade);      // Delete User → Delete Student

    // ===== RELATIONSHIP: User ↔ Instructor (One-to-One) =====
    modelBuilder.Entity<Instructor>()
        .HasOne(i => i.User)
        .WithOne(u => u.Instructor)
        .HasForeignKey<Instructor>(i => i.UserId)
        .OnDelete(DeleteBehavior.Cascade);

    // ===== RELATIONSHIP: Instructor → Courses (One-to-Many) =====
    modelBuilder.Entity<Course>()
        .HasOne(c => c.Instructor)        // A Course has ONE Instructor
        .WithMany(i => i.Courses)         // An Instructor has MANY Courses
        .HasForeignKey(c => c.InstructorId)
        .OnDelete(DeleteBehavior.Restrict);  // Can't delete instructor with courses

    // ===== RELATIONSHIP: Student → Enrollments (One-to-Many) =====
    modelBuilder.Entity<Enrollment>()
        .HasOne(e => e.Student)
        .WithMany(s => s.Enrollments)
        .HasForeignKey(e => e.StudentId)
        .OnDelete(DeleteBehavior.Cascade);

    // ===== RELATIONSHIP: Course → Enrollments (One-to-Many) =====
    modelBuilder.Entity<Enrollment>()
        .HasOne(e => e.Course)
        .WithMany(c => c.Enrollments)
        .HasForeignKey(e => e.CourseId)
        .OnDelete(DeleteBehavior.Cascade);

    // ===== RELATIONSHIP: Course → Assignments (One-to-Many) =====
    modelBuilder.Entity<Assignment>()
        .HasOne(a => a.Course)
        .WithMany(c => c.Assignments)
        .HasForeignKey(a => a.CourseId)
        .OnDelete(DeleteBehavior.Cascade);

    // ===== RELATIONSHIP: Assignment → Grades (One-to-Many) =====
    modelBuilder.Entity<Grade>()
        .HasOne(g => g.Assignment)
        .WithMany(a => a.Grades)
        .HasForeignKey(g => g.AssignmentId)
        .OnDelete(DeleteBehavior.Cascade);

    // ===== RELATIONSHIP: Student → Grades (One-to-Many) =====
    modelBuilder.Entity<Grade>()
        .HasOne(g => g.Student)
        .WithMany(s => s.Grades)
        .HasForeignKey(g => g.StudentId)
        .OnDelete(DeleteBehavior.Restrict);  // RESTRICT to avoid multiple cascade paths

    // ===== RELATIONSHIP: Student → Attendances (One-to-Many) =====
    modelBuilder.Entity<Attendance>()
        .HasOne(a => a.Student)
        .WithMany()
        .HasForeignKey(a => a.StudentId)
        .OnDelete(DeleteBehavior.Cascade);

    // ===== RELATIONSHIP: Course → Attendances (One-to-Many) =====
    modelBuilder.Entity<Attendance>()
        .HasOne(a => a.Course)
        .WithMany()
        .HasForeignKey(a => a.CourseId)
        .OnDelete(DeleteBehavior.Cascade);
}
```

#### What does `OnDelete` mean?

| Behavior | What happens |
|----------|-------------|
| `Cascade` | When the parent is deleted, all its children are **automatically deleted** too. Example: Delete a User → their Student record is also deleted |
| `Restrict` | You **cannot delete** the parent if children exist. Example: Can't delete an Instructor if they have Courses assigned |

> **Why is Student → Grades set to `Restrict` instead of `Cascade`?**  
> Because `Grades` can be reached by two cascade paths: (1) Student → Grades and (2) Student → Enrollment → Course → Assignment → Grades. SQL Server doesn't allow two cascade paths to the same table, so one must be `Restrict`.

---

### 10.5 Navigation Properties

Navigation Properties are the C# properties that let you "navigate" from one table to a related table using dot notation, without writing SQL JOINs.

#### What are they?

Instead of writing `SELECT * FROM Courses WHERE InstructorId = 5`, you can simply access `instructor.Courses` in C# and EF will handle the SQL behind the scenes.

#### All Navigation Properties in the project:

| Model | Property | Type | Goes To |
|-------|----------|------|---------|
| `User` | `.Student` | `Student?` | The student profile for this user |
| `User` | `.Instructor` | `Instructor?` | The instructor profile for this user |
| `Student` | `.User` | `User?` | The login account for this student |
| `Student` | `.Enrollments` | `ICollection<Enrollment>` | All courses this student is enrolled in |
| `Student` | `.Grades` | `ICollection<Grade>` | All grades this student has received |
| `Instructor` | `.User` | `User?` | The login account for this instructor |
| `Instructor` | `.Courses` | `ICollection<Course>` | All courses this instructor teaches |
| `Course` | `.Instructor` | `Instructor?` | The instructor who teaches this course |
| `Course` | `.Enrollments` | `ICollection<Enrollment>` | All student enrollments in this course |
| `Course` | `.Assignments` | `ICollection<Assignment>` | All assignments for this course |
| `Enrollment` | `.Student` | `Student?` | The enrolled student |
| `Enrollment` | `.Course` | `Course?` | The course they enrolled in |
| `Assignment` | `.Course` | `Course?` | The course this assignment belongs to |
| `Assignment` | `.Grades` | `ICollection<Grade>` | All grades for this assignment |
| `Grade` | `.Assignment` | `Assignment?` | The assignment this grade is for |
| `Grade` | `.Student` | `Student?` | The student who received this grade |
| `Attendance` | `.Student` | `Student?` | The student whose attendance is recorded |
| `Attendance` | `.Course` | `Course?` | The course for which attendance is recorded |

---

### 10.6 Eager Loading with `.Include()`

#### What is it?

By default, EF Core uses **lazy loading** — it only loads the specific table you ask for. If you load a `Course`, the `Course.Instructor` property will be `null` unless you explicitly tell EF to load it too. `.Include()` tells EF: "Also load the related data in the same query."

#### Where is it used in the project?

```csharp
// CourseService.cs — Load courses WITH their instructor AND assignments
return await _courseRepo.GetAll()
    .Include(c => c.Instructor)    // Also load the Instructor for each course
    .Include(c => c.Assignments)   // Also load the Assignments for each course
    .ToListAsync();

// StudentService.cs — Load student WITH user, enrollments, and their courses
return await _studentRepo.GetAll()
    .Include(s => s.User)          // Also load the User login account
    .Include(s => s.Enrollments)   // Also load all enrollments
        .ThenInclude(e => e.Course) // AND for each enrollment, load the Course too
    .FirstOrDefaultAsync(s => s.StudentId == id);

// EnrollmentService.cs — Load enrollments WITH their course details
return await _enrollmentRepo.GetAll()
    .Include(e => e.Course)        // Also load the Course for each enrollment
    .Where(e => e.StudentId == studentId)
    .ToListAsync();

// InstructorController.cs — Load students WITH their enrollments
var students = await _studentRepo.GetAll()
    .Include(s => s.Enrollments)   // Also load enrollments to check who is in this course
    .Where(s => s.Enrollments.Any(e => e.CourseId == courseId))
    .ToListAsync();
```

#### Without `.Include()` vs With `.Include()`:

| Without Include | With Include |
|----------------|-------------|
| `course.Instructor` = `null` ❌ | `course.Instructor` = `{ Name: "Dr. Robert Hill" }` ✅ |
| Would need a separate query to get Instructor | EF joins the tables in ONE SQL query |

---

### 10.7 Code-First Approach

#### What is it?

There are two approaches to using Entity Framework:

| Approach | How it works |
|----------|-------------|
| **Database-First** | You design the database tables first in SQL Server, then EF generates C# classes from them |
| **Code-First** ✅ | You write C# classes first, then EF generates the database tables from your classes |

**This project uses Code-First.** You write models like `Student.cs`, `Course.cs`, etc., and EF creates the corresponding SQL Server tables automatically.

#### How it works in this project:

```csharp
// In Program.cs — on app startup:
var context = services.GetRequiredService<LmsDbContext>();
DbInitializer.Initialize(context);

// In DbInitializer.cs:
public static void Initialize(LmsDbContext context)
{
    context.Database.EnsureCreated();  // ← THIS LINE creates the entire database
                                       //   and all tables from your C# models
                                       //   if the database doesn't exist yet
}
```

`EnsureCreated()` looks at all your `DbSet<T>` properties in `LmsDbContext` and all the Fluent API configurations, then generates the SQL `CREATE TABLE` statements and runs them automatically.

---

### 10.8 Database Seeding (Sample Data)

#### What is it?

Seeding = filling the database with initial/sample data so the app isn't empty when it first runs.

#### Where is it implemented?

**File:** `Data/DbInitializer.cs`

#### What data is seeded?

The seeder runs only once — when the database has no users yet (`if (context.Users.Any()) return;`).

| # | Entity | Seeded Data |
|---|--------|-------------|
| 1 | **Admin User** | `username: admin`, `password: admin123`, `role: Admin` |
| 2 | **Instructor User** | `username: instructor`, `password: instructor123`, `role: Instructor` |
| 3 | **Instructor Profile** | `Dr. Robert Hill`, Department: `Computer Science` |
| 4 | **Student User** | `username: student`, `password: student123`, `role: Student` |
| 5 | **Student Profile** | `Alice Smith`, Email: `alice.smith@university.edu` |
| 6 | **Course 1** | `System Architecture Lab` — taught by Dr. Robert Hill |
| 7 | **Course 2** | `Enterprise Web Development` — taught by Dr. Robert Hill |
| 8 | **Assignment 1** | `Design Patterns Lab Submission` — for Course 1, due in 7 days |
| 9 | **Assignment 2** | `Entity Framework Schema Mapping` — for Course 2, due in 10 days |
| 10 | **Enrollment** | Alice Smith enrolled in Course 1 |
| 11 | **Grade** | Alice Smith scored `95.5` on Assignment 1 |

#### Seeding flow:

```csharp
public static void Initialize(LmsDbContext context)
{
    context.Database.EnsureCreated();    // 1. Create DB if it doesn't exist

    if (context.Users.Any()) return;     // 2. If data exists, skip seeding

    // 3. Create Admin user
    var adminUser = new User { Username = "admin", PasswordHash = HashPassword("admin123"), Role = "Admin" };
    context.Users.Add(adminUser);

    // 4. Create Instructor user + profile
    var instructorUser = new User { Username = "instructor", ... };
    context.Users.Add(instructorUser);
    context.SaveChanges();

    var instructor = new Instructor { UserId = instructorUser.UserId, Name = "Dr. Robert Hill", ... };
    context.Instructors.Add(instructor);

    // 5. Create Student user + profile
    // 6. Create Courses → Assignments → Enrollment → Grade
    // ... (each with context.SaveChanges() to generate IDs before using them as FKs)
}
```

> **Note:** Passwords are never stored in plain text. They are hashed using **SHA-256** before saving to the database. The `HashPassword()` method converts `"admin123"` → `"240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9"`.

---

### 10.9 Data Flow — From User Action to Database

Here's the complete journey of data through the application, using "Admin creates a new course" as an example:

```
User clicks "Create Course" button in the browser
        │
        ▼
┌─────────────────────────────────────────┐
│  VIEW: Views/Admin/CreateCourse.cshtml   │  ← HTML form with Title, Description,
│  Sends HTTP POST to /Admin/CreateCourse  │     InstructorId fields
└─────────────────────┬───────────────────┘
                      │ HTTP POST
                      ▼
┌─────────────────────────────────────────┐
│  CONTROLLER: AdminController.cs          │  ← CreateCourse(Course course) method
│  Validates input (ModelState.IsValid)    │     receives form data as a Course object
│  Calls: _courseService.CreateCourseAsync  │
└─────────────────────┬───────────────────┘
                      │ calls service
                      ▼
┌─────────────────────────────────────────┐
│  SERVICE: CourseService.cs               │  ← CreateCourseAsync(course) method
│  Calls: _courseRepo.AddAsync(course)     │     adds business logic if needed
│  Calls: _courseRepo.SaveChangesAsync()   │
└─────────────────────┬───────────────────┘
                      │ calls repository
                      ▼
┌─────────────────────────────────────────┐
│  REPOSITORY: Repository<Course>.cs       │  ← AddAsync → _dbSet.AddAsync(entity)
│  Calls: _dbSet.AddAsync(course)          │     SaveChanges → _context.SaveChangesAsync()
│  Calls: _context.SaveChangesAsync()      │
└─────────────────────┬───────────────────┘
                      │ EF Core generates SQL
                      ▼
┌─────────────────────────────────────────┐
│  ENTITY FRAMEWORK CORE                   │  ← Translates C# to SQL:
│  Generates: INSERT INTO Courses          │     INSERT INTO Courses (Title,
│  (Title, Description, InstructorId)      │       Description, InstructorId)
│  VALUES ('System Architecture Lab',     │     VALUES (...)
│           '...', 1)                      │
└─────────────────────┬───────────────────┘
                      │ SQL query
                      ▼
┌─────────────────────────────────────────┐
│  SQL SERVER: Database LmsDb              │  ← Row inserted into Courses table
│  Table: Courses                          │     CourseId auto-generated
│  New row created with CourseId = N       │
└─────────────────────────────────────────┘
```

---

### 10.10 NuGet Packages for Database

All database-related packages are defined in `LMS.csproj`:

| Package | Version | Purpose |
|---------|---------|---------|
| `Microsoft.EntityFrameworkCore` | 8.0.4 | Core EF framework — the ORM engine |
| `Microsoft.EntityFrameworkCore.SqlServer` | 8.0.4 | SQL Server database provider (the "translator" for SQL Server) |
| `Microsoft.EntityFrameworkCore.Design` | 8.0.4 | Design-time tools for scaffolding and migrations |
| `Microsoft.EntityFrameworkCore.Tools` | 8.0.4 | CLI tools for `dotnet ef` commands (migrations, database updates) |

---

### 10.11 Summary — Key Database Concepts in One Place

| Concept | What it means | Where in code |
|---------|-------------|---------------|
| **Connection String** | The address to find the SQL Server database | `appsettings.json` |
| **DbContext** | The main bridge between C# and the database | `Data/LmsDbContext.cs` |
| **DbSet<T>** | Each one = one database table | `LmsDbContext.cs` (Lines 10–17) |
| **Code-First** | C# classes are written first, database tables are auto-generated | All `Models/*.cs` files |
| **Fluent API** | Configure relationships and keys in `OnModelCreating()` | `LmsDbContext.cs` (Lines 19–108) |
| **Navigation Properties** | C# properties that link related tables (e.g., `student.Enrollments`) | All model classes |
| **Eager Loading** | `.Include()` to load related data in one query | Service classes |
| **Database Seeding** | Pre-fill database with sample data on first run | `Data/DbInitializer.cs` |
| **EnsureCreated()** | Create the database and tables if they don't exist | `DbInitializer.cs` (Line 13) |
| **Password Hashing** | SHA-256 encryption of passwords before storing | `DbInitializer.cs`, `UserService.cs` |
| **Cascade Delete** | Automatically delete children when parent is deleted | Fluent API `OnDelete(Cascade)` |
| **Restrict Delete** | Prevent parent deletion if children exist | Fluent API `OnDelete(Restrict)` |

---

## 📋 Quick Reference Summary Table

| # | Architecture / Pattern | Where in Code | One-Line Summary |
|---|----------------------|---------------|------------------|
| 1 | **MVC** | `Models/`, `Views/`, `Controllers/` | App split into data, UI, and request handling |
| 2 | **Entity Framework** | `Data/LmsDbContext.cs`, all Models | C# classes auto-map to SQL Server tables |
| 3 | **Singleton** | `DesignPatterns/Singleton/CourseManagementLogger.cs` | Only one logger instance exists in entire app |
| 4 | **Factory Method** | `DesignPatterns/Factory/DashboardFactory.cs` | Creates different dashboards based on user role |
| 5 | **Adapter** | `DesignPatterns/Adapter/StudentAdapter.cs` | Converts old student format to new format |
| 6 | **DRY** | Generic `Repository<T>`, service layer, helper methods | Write once, reuse everywhere |
| 7 | **YAGNI** | Simple sessions, minimal models, no over-engineering | Only build what's needed now |
| 8a | **SRP** (SOLID) | Every service = one entity, every controller = one role | Each class has one job |
| 8b | **OCP** (SOLID) | `IDashboardViewModel` + Factory pattern | Extend by adding classes, not modifying old ones |
| 8c | **LSP** (SOLID) | Dashboard VMs all substitute for `IDashboardViewModel` | Child types replace parent types seamlessly |
| 8d | **ISP** (SOLID) | 9 separate service interfaces | Small focused interfaces, not one giant one |
| 8e | **DIP** (SOLID) | Controllers → Interfaces → Implementations | Depend on abstractions, not concrete classes |
| 9 | **Repository Pattern** | `Data/Repositories/IRepository.cs` + `Repository.cs` | Hides database details behind a clean interface |
| 10 | **Dependency Injection** | `Program.cs` registrations + all constructors | Dependencies provided from outside, not created inside |
| 11 | **Layered Architecture** | Presentation → Services → Repositories → Database | Code organized in layers, each talks only to the next |
| 12 | **Separation of Concerns** | Clean folder structure, no mixing of responsibilities | Each folder handles one area of the application |

---

## 📁 Project Folder Structure Overview

```
LMS/
├── Controllers/                    ← MVC Controllers (Presentation Layer)
│   ├── AccountController.cs
│   ├── AdminController.cs
│   ├── HomeController.cs
│   ├── InstructorController.cs
│   └── StudentController.cs
│
├── Models/                         ← Entity Framework Models (Data Layer)
│   ├── User.cs
│   ├── Student.cs
│   ├── Instructor.cs
│   ├── Course.cs
│   ├── Enrollment.cs
│   ├── Assignment.cs
│   ├── Grade.cs
│   ├── Attendance.cs
│   └── LegacyStudent.cs           ← Used by Adapter Pattern
│
├── Views/                          ← MVC Views (Presentation Layer)
│   ├── Account/
│   ├── Admin/
│   ├── Home/
│   ├── Instructor/
│   ├── Student/
│   └── Shared/
│
├── ViewModels/                     ← Presentation Models
│   └── LoginViewModel.cs
│
├── Services/                       ← Business Logic Layer
│   ├── Interfaces/                 ← ISP + DIP (abstractions)
│   │   ├── ICourseService.cs
│   │   ├── IStudentService.cs
│   │   ├── IInstructorService.cs
│   │   ├── IEnrollmentService.cs
│   │   ├── IAssignmentService.cs
│   │   ├── IGradeService.cs
│   │   ├── IAttendanceService.cs
│   │   ├── IUserService.cs
│   │   └── ILegacyStudentService.cs
│   └── Implementations/           ← SRP (each service = one entity)
│       ├── CourseService.cs
│       ├── StudentService.cs
│       ├── InstructorService.cs
│       ├── EnrollmentService.cs
│       ├── AssignmentService.cs
│       ├── GradeService.cs
│       ├── AttendanceService.cs
│       ├── UserService.cs
│       └── LegacyStudentService.cs
│
├── Data/                           ← Data Access Layer
│   ├── LmsDbContext.cs             ← Entity Framework context
│   ├── DbInitializer.cs           ← Database seeder
│   └── Repositories/              ← Repository Pattern + DRY
│       ├── IRepository.cs
│       └── Repository.cs
│
├── DesignPatterns/                  ← Design Patterns (Separation of Concerns)
│   ├── Singleton/
│   │   └── CourseManagementLogger.cs
│   ├── Factory/
│   │   ├── IDashboardViewModel.cs
│   │   ├── DashboardFactory.cs
│   │   └── ViewModels/
│   │       ├── AdminDashboardViewModel.cs
│   │       ├── InstructorDashboardViewModel.cs
│   │       └── StudentDashboardViewModel.cs
│   └── Adapter/
│       └── StudentAdapter.cs
│
├── Program.cs                      ← DI Container + App Configuration
├── appsettings.json                ← Database connection string
└── LMS.csproj                      ← NuGet packages (EF Core 8.0.4)
```

---

## 11. 📦 Everything Used in This Project (Quick Cheat Sheet)

This is your **one-stop reference** — every technology, tool, framework, library, language feature, and concept used in this project, all in one place.

---

### 11.1 APIs

**This project does NOT consume any external APIs** (no calls to Google, no weather API, no payment gateway, etc.).

However, there is **one internal JSON API endpoint** inside the project:

| Endpoint | File | What it does |
|----------|------|-------------|
| `POST /Admin/MigrateStudent` | `Controllers/AdminController.cs` (Lines 362–377) | Returns **JSON** (not an HTML page) for AJAX calls from the browser |

```csharp
// This is an internal API — it returns JSON instead of a View
[HttpPost]
public async Task<IActionResult> MigrateStudent(int id)
{
    bool result = await _legacyStudentService.MigrateStudentAsync(id);
    if (result)
        return Json(new { success = true, message = "Migrated successfully via StudentAdapter." });
    else
        return Json(new { success = false, message = "Migration failed." });
}
```

**Why is this an API?**  
Normal MVC actions return `View()` (an HTML page). This action returns `Json()` — raw data that JavaScript on the page reads and uses to update the UI without reloading. This is an **AJAX pattern** (Asynchronous JavaScript and XML).

---

### 11.2 Complete Technology Stack

| Category | Technology | Version | Purpose |
|----------|-----------|---------|---------|
| **Language** | C# | 12 | Primary programming language |
| **Framework** | ASP.NET Core | 8.0 | Web application framework |
| **App Type** | MVC (Model-View-Controller) | — | Server-side rendered web app |
| **Runtime** | .NET 8.0 | 8.0 | Cross-platform runtime |
| **Database** | Microsoft SQL Server | Local | Relational database management system |
| **ORM** | Entity Framework Core | 8.0.4 | Object-Relational Mapper (C# ↔ SQL) |
| **View Engine** | Razor (.cshtml) | — | HTML templating with embedded C# |
| **IDE** | Visual Studio | — | Development environment |

---

### 11.3 All NuGet Packages (Libraries)

| Package | Version | What it does |
|---------|---------|-------------|
| `Microsoft.EntityFrameworkCore` | 8.0.4 | Core ORM engine — maps C# classes to database tables |
| `Microsoft.EntityFrameworkCore.SqlServer` | 8.0.4 | SQL Server provider — the "translator" between EF and SQL Server |
| `Microsoft.EntityFrameworkCore.Design` | 8.0.4 | Design-time tools for database migrations and scaffolding |
| `Microsoft.EntityFrameworkCore.Tools` | 8.0.4 | CLI commands like `dotnet ef migrations add` and `dotnet ef database update` |

> These are defined in `LMS.csproj` (Lines 10–19)

---

### 11.4 All C# Language Features Used

| Feature | Where used | What it does |
|---------|-----------|-------------|
| **Generics** (`<T>`) | `Repository<T>`, `IRepository<T>`, `DbSet<T>` | Write one class that works with any type |
| **Async/Await** | Every service and controller method | Non-blocking asynchronous database calls |
| **LINQ** | Service queries like `.Where()`, `.Select()`, `.Any()` | Query collections/database with clean syntax |
| **Lambda Expressions** | `s => s.UserId == userId` | Short inline functions |
| **Nullable Types** (`?`) | `Student?`, `int?`, `string?` | Variables that can be null safely |
| **Properties** | All model classes (`{ get; set; }`) | Encapsulated data fields |
| **Interfaces** | `IRepository<T>`, `ICourseService`, etc. | Contracts that define what a class must do |
| **Collections** | `List<T>`, `ICollection<T>`, `Dictionary<K,V>` | Store groups of related objects |
| **Sealed Class** | `CourseManagementLogger` | Prevents inheritance |
| **Static Members** | `Lazy<CourseManagementLogger>`, `DbInitializer` | Shared across all instances |
| **Lock Statement** | `CourseManagementLogger.Log()` | Thread-safe code execution |
| **Lazy<T>** | Singleton pattern | Delays object creation until first use |
| **String Interpolation** | `$"Welcome, {name}"` | Embed variables in strings |
| **Pattern Matching** | `switch (role)` in DashboardFactory | Match and create different types |
| **Using Statement** | `using var writer = new StreamWriter(...)` | Automatically dispose resources |
| **Namespaces** | `LMS.Models`, `LMS.Controllers`, etc. | Organize code into logical groups |
| **Expression-Bodied Members** | `public IQueryable<T> GetAll() => _dbSet;` | Short method syntax |

---

### 11.5 All ASP.NET Core Features Used

| Feature | Where used | What it does |
|---------|-----------|-------------|
| **MVC Pattern** | Entire project structure | Separates app into Models, Views, Controllers |
| **Razor Views** (.cshtml) | `Views/` folder | HTML templates with embedded C# code |
| **Routing** | `Program.cs` Line 83–85 | Maps URLs to controller actions (`/Admin/Students` → `AdminController.Students()`) |
| **Dependency Injection** | `Program.cs` Lines 35–49 | Framework auto-injects services into constructors |
| **Session State** | `AccountController.cs` | Stores logged-in user info (UserId, Role, Username) |
| **Model Binding** | Controller action parameters | Auto-maps HTML form fields to C# objects |
| **ModelState Validation** | `ModelState.IsValid` | Checks if form data meets validation rules |
| **Data Annotations** | `[Required]`, `[DataType]` in `LoginViewModel` | Validation attributes on model properties |
| **Anti-Forgery Tokens** | `[ValidateAntiForgeryToken]` | Prevents CSRF (Cross-Site Request Forgery) attacks |
| **ViewBag** | Controllers passing extra data to Views | Dynamic data transfer to views |
| **TempData** | Success/error messages after redirect | Data that survives one redirect |
| **HTTP Methods** | `[HttpGet]`, `[HttpPost]` | Specifies which HTTP method an action responds to |
| **Middleware Pipeline** | `Program.cs` Lines 68–85 | Request processing pipeline (HTTPS, static files, routing, sessions) |
| **Static Files** | `app.UseStaticFiles()` | Serves CSS, JS, images from `wwwroot/` |
| **HTTPS Redirection** | `app.UseHttpsRedirection()` | Forces secure connections |
| **HSTS** | `app.UseHsts()` | HTTP Strict Transport Security header |
| **JSON Responses** | `return Json(...)` in `MigrateStudent` | Returns JSON data for AJAX calls |
| **IHttpContextAccessor** | `Program.cs` Line 32 | Access HTTP context outside controllers |
| **Distributed Memory Cache** | `Program.cs` Line 23 | In-memory cache backing for sessions |

---

### 11.6 Database Features Used

| Feature | Where | What it does |
|---------|-------|-------------|
| **Entity Framework Core** | Entire Data layer | ORM for database operations |
| **Code-First Approach** | Models → Database | C# classes generate database tables |
| **DbContext** | `LmsDbContext.cs` | Bridge between C# and SQL Server |
| **DbSet<T>** | `LmsDbContext.cs` | Each DbSet = one database table (8 total) |
| **Fluent API** | `OnModelCreating()` | Configure keys, relationships, delete behaviors |
| **Primary Keys** | `.HasKey()` | Unique identifier for each table row |
| **Foreign Keys** | `.HasForeignKey()` | Links between related tables |
| **One-to-One Relationships** | User ↔ Student, User ↔ Instructor | One record linked to exactly one other |
| **One-to-Many Relationships** | Instructor → Courses, Course → Assignments, etc. | One parent, many children |
| **Many-to-Many** (via bridge table) | Students ↔ Courses (through Enrollments) | Many students in many courses |
| **Navigation Properties** | All model classes | C# properties to traverse relationships |
| **Eager Loading** (`.Include()`) | Service classes | Load related data in one query |
| **Nested Eager Loading** (`.ThenInclude()`) | `StudentService.cs` | Load grandchild relationships |
| **Cascade Delete** | `OnDelete(Cascade)` | Auto-delete children with parent |
| **Restrict Delete** | `OnDelete(Restrict)` | Block parent deletion if children exist |
| **Database Seeding** | `DbInitializer.cs` | Pre-populate database with sample data |
| **EnsureCreated()** | `DbInitializer.cs` | Auto-create database on first run |
| **Connection String** | `appsettings.json` | SQL Server address and auth details |
| **Windows Authentication** | `Trusted_Connection=True` | Login with Windows credentials |
| **LINQ to Entities** | Service queries | C# queries translated to SQL |

---

### 11.7 Security Features Used

| Feature | Where | What it does |
|---------|-------|-------------|
| **Password Hashing (SHA-256)** | `UserService.cs`, `DbInitializer.cs` | Converts plain text passwords to hashes before storing |
| **Session-Based Authentication** | `AccountController.cs` | Tracks logged-in user via server-side sessions |
| **Role-Based Authorization** | `IsAdmin()`, `IsStudent()`, `IsInstructor()` | Restricts access based on user role |
| **Anti-Forgery Tokens** | `[ValidateAntiForgeryToken]` on all POST actions | Prevents cross-site request forgery attacks |
| **HTTPS Enforcement** | `app.UseHttpsRedirection()` | Redirects HTTP to HTTPS for encryption |
| **HSTS Headers** | `app.UseHsts()` | Tells browsers to always use HTTPS |
| **HttpOnly Cookies** | Session config in `Program.cs` | Prevents JavaScript from accessing session cookies |
| **Session Timeout** | 30-minute idle timeout | Auto-logout after inactivity |
| **Input Validation** | `ModelState.IsValid` | Validates form data before processing |

---

### 11.8 Design Patterns Used

| Pattern | File | Purpose |
|---------|------|---------|
| **MVC** | Entire project | Separate data, logic, and UI |
| **Singleton** | `CourseManagementLogger.cs` | One shared logger instance |
| **Factory Method** | `DashboardFactory.cs` | Create different dashboards by role |
| **Adapter** | `StudentAdapter.cs` | Convert legacy format to modern format |
| **Repository** | `IRepository.cs` / `Repository.cs` | Abstract database operations |
| **Dependency Injection** | `Program.cs` + all constructors | Inject dependencies from outside |

---

### 11.9 Software Principles Applied

| Principle | Where |
|-----------|-------|
| **SRP** (Single Responsibility) | Every class has one job |
| **OCP** (Open/Closed) | Factory + interfaces allow extension |
| **LSP** (Liskov Substitution) | Dashboard VMs substitute for IDashboardViewModel |
| **ISP** (Interface Segregation) | 9 small, focused service interfaces |
| **DIP** (Dependency Inversion) | Controllers depend on interfaces, not classes |
| **DRY** (Don't Repeat Yourself) | Generic Repository, service layer, helpers |
| **YAGNI** (You Aren't Gonna Need It) | Simple auth, minimal models, no extras |
| **Separation of Concerns** | Each folder = one area of responsibility |
| **Layered Architecture** | Presentation → Business → Data → Database |

---

### 11.10 All Files at a Glance (with count)

| Category | Count | Files |
|----------|:-----:|-------|
| **Controllers** | 5 | `AccountController`, `AdminController`, `HomeController`, `InstructorController`, `StudentController` |
| **Models** | 9 | `User`, `Student`, `Instructor`, `Course`, `Enrollment`, `Assignment`, `Grade`, `Attendance`, `LegacyStudent` |
| **ViewModels** | 4 | `LoginViewModel`, `AdminDashboardViewModel`, `InstructorDashboardViewModel`, `StudentDashboardViewModel` |
| **Service Interfaces** | 9 | `ICourseService`, `IStudentService`, `IInstructorService`, `IEnrollmentService`, `IAssignmentService`, `IGradeService`, `IAttendanceService`, `IUserService`, `ILegacyStudentService` |
| **Service Implementations** | 9 | Same names without the `I` prefix |
| **Repository** | 2 | `IRepository<T>`, `Repository<T>` |
| **Design Patterns** | 4 | `CourseManagementLogger`, `DashboardFactory`, `IDashboardViewModel`, `StudentAdapter` |
| **Data Layer** | 2 | `LmsDbContext`, `DbInitializer` |
| **Config** | 3 | `Program.cs`, `appsettings.json`, `LMS.csproj` |
| **View Folders** | 6 | `Account/`, `Admin/`, `Home/`, `Instructor/`, `Student/`, `Shared/` |
| **Total Key Files** | **~47** | — |

---

### 11.11 What is NOT Used (Know this for questions)

The evaluator might ask "why didn't you use X?" — here are the answers:

| Not Used | Why Not (YAGNI) |
|----------|-----------------|
| **REST API / Web API** | Not needed — this is a server-rendered MVC app, not a SPA |
| **ASP.NET Identity** | Overkill for a lab project — simple session auth is sufficient |
| **JWT Tokens** | Only needed for stateless API auth — we use server-side sessions |
| **External APIs** | No third-party integrations needed for an LMS |
| **Migrations** (`dotnet ef migrations`) | Using `EnsureCreated()` for simplicity — migrations are for production apps |
| **AutoMapper** | Manual mapping is simpler and more transparent for a small project |
| **Redis / Distributed Cache** | In-memory cache is fine for a single-server lab project |
| **SignalR** | No real-time features needed |
| **Blazor** | Using traditional Razor Views, not SPA components |
| **Docker** | Not required for local development/lab demo |
| **Unit Tests** | Not in scope for this lab project |
| **Logging Framework (Serilog/NLog)** | Custom Singleton logger demonstrates the pattern directly |

---

> **Tip for presentation:** Open the actual files in Visual Studio and point to the specific lines mentioned above to show the evaluator exactly where each pattern lives in your code.
