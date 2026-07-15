# 🏫 University Course Management System (UCMS)

> **Software Architecture Lab Project**  
> A modern web-based academic administration platform built using **ASP.NET Core 8.0 MVC**, **Entity Framework Core**, and **Microsoft SQL Server**.

---

## 📖 Table of Contents

1. [Project Overview](#-project-overview)
2. [Key Features](#-key-features)
3. [System Architecture](#-system-architecture)
4. [Design Patterns Implemented](#-design-patterns-implemented)
5. [SOLID Principles Compliance](#-solid-principles-compliance)
6. [Database Design & Seeding](#-database-design--seeding)
7. [Visual Diagrams](#-visual-diagrams)
8. [Folder Structure](#-folder-structure)
9. [Getting Started & Local Setup](#-getting-started--local-setup)
10. [Test Credentials](#-test-credentials)

---

## 🌟 Project Overview

The **University Course Management System (UCMS)** is a web-based application designed to centralize academic operations such as student enrollment, course management, grading, and reporting. 

The project is developed as a hands-on application of **software architecture principles**, **enterprise design patterns**, and **clean development practices**. A core scenario of the project is modernizing a legacy Student Information System while maintaining compatibility with legacy data formats during transition, providing a real-world use case for structural and creational patterns.

---

## 🛠️ Key Features

### 👑 Administrator
* **Account Management**: Create and manage student, instructor, and administrator accounts.
* **Course Administration**: Create, modify, and delete courses.
* **Faculty Assignment**: Assign qualified instructors to courses.
* **Overview & Statistics**: Monitor overall student enrollment counts and system activities.

### 👨‍🏫 Instructor
* **Course Overview**: View assigned teaching modules and active courses.
* **Assignment Management**: Author and publish homework/tasks for enrolled students.
* **Grade Center**: Evaluate student work and record grades.
* **Class Lists**: Track student attendance and progress.

### 🎓 Student
* **Course Catalog**: Browse courses and register/enroll in available listings.
* **Task View**: Monitor due assignments and submissions.
* **Grades & Progress**: View earned grades and track academic records.

---

## 📐 System Architecture

The application adopts a **Layered (N-Tier) Architecture** to ensure clean separation of concerns, ease of testing, and maintainability.

```
┌─────────────────────────────────────────────────────────┐
│                    Presentation Layer                   │
│          (Razor Views, Bootstrap, HTML5, CSS3)          │
└────────────────────────────┬────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────┐
│                    Controllers Layer                    │
│     (Account, Admin, Student, Instructor, Home)        │
└────────────────────────────┬────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────┐
│                      Service Layer                      │
│        (Business Logic Interfaces & Implementations)    │
└────────────────────────────┬────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────┐
│                    Repository Layer                     │
│          (Generic Repository: IRepository<T>)           │
└────────────────────────────┬────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────┐
│              Data Layer (Entity Framework Core)         │
│                 (LmsDbContext & Migrations)             │
└────────────────────────────┬────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────┐
│                 Database (SQL Server)                   │
└─────────────────────────────────────────────────────────┘
```

---

## 🧩 Design Patterns Implemented

The application integrates three essential software design patterns to solve specific architectural requirements:

### 1. Singleton Pattern (Creational)
* **Target Component**: `CourseManagementLogger` (located in `DesignPatterns/Singleton/`)
* **Purpose**: Provides a single, application-wide logging instance to record audit trails (e.g., student enrollment, logins, grade submissions).
* **Implementation Details**: Uses a private constructor and a static thread-safe instance accessor (`Instance`) to ensure only one logging file/stream is managed throughout the execution lifespan.

### 2. Factory Method Pattern (Creational)
* **Target Component**: `DashboardFactory` (located in `DesignPatterns/Factory/`)
* **Purpose**: Decouples the creation of complex user-specific dashboard view models based on the authenticated user's role.
* **Implementation Details**: Instead of manual inline initialization, the `DashboardFactory` accepts dynamic parameters and instantiates `AdminDashboardViewModel`, `InstructorDashboardViewModel`, or `StudentDashboardViewModel` automatically.

### 3. Adapter Pattern (Structural)
* **Target Component**: `StudentAdapter` (located in `DesignPatterns/Adapter/`)
* **Purpose**: Bridges the gap between a legacy data scheme and the modern Entity Framework database models during system migration.
* **Implementation Details**: Adapts the legacy class `LegacyStudent` (which uses properties like `Std_ID`, `Std_Name`, and `Std_Email`) into the modern `Student` entity (using `StudentId`, `Name`, and `Email`) without modifying original legacy code.

---

## 🛡️ SOLID Principles Compliance

UCMS is developed following the **SOLID** software design principles:

* **S**ingle Responsibility Principle (SRP): Each business service (e.g., `EnrollmentService`, `GradeService`, `AssignmentService`) has one sole reason to change, isolating logic domains.
* **O**pen/Closed Principle (OCP): New reporting systems or dashboards can be added by extending types or registers without modifying core controllers.
* **L**iskov Substitution Principle (LSP): Sub-types (like student or instructor entities inheriting from base `User`) can replace their parent abstractions seamlessly.
* **I**nterface Segregation Principle (ISP): Controllers depend on small, specialized interfaces (like `IGradeService`, `IEnrollmentService`) rather than one single, bloated database/service contract.
* **D**ependency Inversion Principle (DIP): Controllers and Services program to interfaces (`IStudentService`) rather than concrete types, resolving dependencies via ASP.NET Core Built-in Dependency Injection (DI).

---

## 🗄️ Database Design & Seeding

The application implements a relational database schema managed via **Entity Framework Core (Code-First Approach)**.

### Main Entities
* **User**: Base credentials and role descriptors (Admin, Instructor, Student).
* **Student**: Academic profile associated with a User.
* **Instructor**: Faculty profile associated with a User.
* **Course**: Syllabus details linked to an Instructor.
* **Enrollment**: Many-to-Many bridge mapping students to courses.
* **Assignment**: Tasks created within a Course.
* **Grade**: Evaluation scores registered for assignments.
* **Attendance**: Class presence logs.

### Navigation & Fluent API
Database constraints, cascade deletes, and relationship bindings (e.g. mapping Student to User, Course to Instructor) are configured via Fluent API in `LmsDbContext.cs`.

---

## 📊 Visual Diagrams

The repository contains pre-modeled system architectures and workflows for reference:

### 1. Entity Relationship Diagram (ERD) & Database Schema
![ERD and DB schema](ERD%20and%20DB%20schema.png)

### 2. UML Class Diagram
![UML Diagram](UML.png)

### 3. Sequence Diagram
![Sequence Diagram](Sequence%20Diagram.png)

### 4. Activity Diagram
![Activity Diagram](Activity%20Diagram.png)

---

## 📂 Folder Structure

```text
LMS/
├── Controllers/              # MVC Controller classes
│   ├── AccountController.cs  # Authentication and registration flow
│   ├── AdminController.cs    # Administrator management panels
│   ├── InstructorController.cs # Grade, Assignment management
│   └── StudentController.cs   # Enrollment and dashboard access
├── Data/                     # Database access layer
│   ├── LmsDbContext.cs       # Entity Framework Database Context
│   ├── DbInitializer.cs      # Automatic database seeder
│   └── Repositories/         # Repository Pattern implementations
├── DesignPatterns/           # Software patterns implementation
│   ├── Adapter/              # Legacy student adapters
│   ├── Factory/              # Dynamic dashboard view model creators
│   └── Singleton/            # Core audit logging service
├── Models/                   # Domain entity models
├── Services/                 # Business logic tier
│   ├── Interfaces/           # Service contracts
│   └── Implementations/      # Service implementation code
├── ViewModels/               # Strongly typed data models for views
├── Views/                    # HTML Razor templates grouped by controller
└── appsettings.json          # Database connection strings and settings
```

---

## 🚀 Getting Started & Local Setup

### Prerequisites
* [.NET 8.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
* [Microsoft SQL Server](https://www.microsoft.com/en-us/sql-server/) (LocalDB or Express)

### Step 1: Configure Connection String
Open [appsettings.json](appsettings.json) and verify the connection string:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=LmsProjectDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

### Step 2: Restore and Run the Application
Open a shell terminal in the project root directory and execute:
```bash
dotnet restore
dotnet run
```

> [!NOTE]
> The database schema is initialized and seeded automatically on first startup via `DbInitializer.Initialize` inside `Program.cs`.

---

## 🔑 Test Credentials

The database seeder pre-populates default accounts for testing all user roles:

| Role | Username | Password | Assigned Name |
| :--- | :--- | :--- | :--- |
| **Administrator** | `admin` | `admin123` | System Administrator |
| **Instructor** | `instructor` | `instructor123` | Dr. Robert Hill |
| **Student** | `student` | `student123` | Alice Smith |
