# University Course Management System (UCMS)

## Software Architecture Lab Project

### ASP.NET Core MVC + Entity Framework Core + SQL Server

---

# 1. Project Overview

The University Course Management System (UCMS) is a web-based application developed using ASP.NET Core MVC, Entity Framework Core, and Microsoft SQL Server.

The purpose of the system is to provide a centralized platform for managing university academic operations, including:

* Student Management
* Instructor Management
* Course Management
* Course Enrollment
* Assignment Management
* Grade Management
* Academic Reporting

The project is being developed as part of a Software Architecture Lab and is intentionally designed to demonstrate practical application of software architecture principles, design patterns, and enterprise development practices.

---

# 2. Project Background

The university currently operates an older Student Information System that stores student records in a legacy format.

The administration has decided to modernize the platform and migrate to a new web-based architecture built with ASP.NET Core MVC and Entity Framework Core.

Instead of rewriting the legacy system entirely, the new application must remain compatible with older student record formats during the migration process.

This migration requirement provides a realistic business scenario for implementing the Adapter Pattern.

---

# 3. Core Functional Requirements

## Administrator Features

Administrators can:

* Create student accounts
* Manage instructor records
* Create and manage courses
* Assign instructors to courses
* View enrollment statistics
* View academic reports
* Manage system users

---

## Instructor Features

Instructors can:

* View assigned courses
* Create assignments
* Upload grades
* View enrolled students
* Monitor student performance

---

## Student Features

Students can:

* View available courses
* Enroll in courses
* View assignments
* View grades
* View academic progress

---

# 4. Architecture Overview

The system follows a layered architecture using ASP.NET Core MVC.

```text
Presentation Layer
        │
        ▼
Controllers
        │
        ▼
Service Layer
        │
        ▼
Repository Layer
        │
        ▼
Entity Framework Core
        │
        ▼
Microsoft SQL Server
```

Responsibilities are separated to improve maintainability, scalability, and testability.

---

# 5. Technology Stack

## Backend

* ASP.NET Core MVC (.NET 8)
* C#
* Entity Framework Core

## Database

* Microsoft SQL Server

## Frontend

* Razor Views
* HTML5
* CSS3
* Bootstrap

## Development Tools

* Visual Studio 2022
* SQL Server Management Studio (SSMS)

---

# 6. Design Patterns

The project intentionally implements three required design patterns.

---

## 6.1 Singleton Pattern

### Purpose

Provide a single application-wide logging service.

### Business Scenario

Every important system action should be logged:

* Login
* Logout
* Enrollment
* Grade Submission
* Course Creation
* Course Updates

Creating multiple logger instances would be unnecessary and could lead to inconsistent logging behavior.

### Implementation

```text
CourseManagementLogger
```

Only one instance of the logger exists during application execution.

### Benefits

* Centralized logging
* Reduced resource usage
* Consistent audit trail

---

## 6.2 Factory Method Pattern

### Purpose

Create dashboard objects dynamically based on the authenticated user's role.

### Business Scenario

Different users require different dashboards.

Roles:

* Administrator
* Instructor
* Student

Instead of creating dashboards directly throughout the application, a factory will handle dashboard creation.

### Implementation

```text
DashboardFactory
```

Creates:

```text
AdminDashboardViewModel
InstructorDashboardViewModel
StudentDashboardViewModel
```

### Example

```text
DashboardFactory
        │
        ├── AdminDashboard
        ├── InstructorDashboard
        └── StudentDashboard
```

### Benefits

* Centralized object creation
* Easy future expansion
* Follows Open/Closed Principle

---

## 6.3 Adapter Pattern

### Purpose

Integrate legacy student records into the modern system without modifying the legacy code.

### Business Scenario

The university is upgrading from an older student management system.

The legacy system stores student information using a different structure.

Legacy Format:

```text
LegacyStudent
{
    Std_ID
    Std_Name
    Std_Email
}
```

The new Entity Framework Core application expects:

```text
Student
{
    StudentId
    Name
    Email
}
```

These two structures are incompatible.

Instead of modifying the old system, an Adapter is used.

### Implementation

```text
StudentAdapter
```

Converts:

```text
LegacyStudent
        │
        ▼
StudentAdapter
        │
        ▼
Student
```

### Benefits

* Preserves legacy systems
* Reduces migration risk
* Demonstrates real-world Adapter usage
* Keeps compatibility logic isolated

### Architectural Justification

This is a genuine Adapter Pattern implementation because the pattern is being used for its intended purpose:

Making two incompatible interfaces work together during a system migration.

---

# 7. SOLID Principles

The project follows all five SOLID principles.

## Single Responsibility Principle

Separate services:

```text
StudentService
CourseService
EnrollmentService
AssignmentService
GradeService
```

Each service manages one responsibility.

---

## Open Closed Principle

New user roles and reports can be added without modifying existing functionality.

---

## Liskov Substitution Principle

Implementations can replace abstractions without affecting correctness.

Example:

```text
IUser
    │
    ├── Student
    ├── Instructor
    └── Administrator
```

---

## Interface Segregation Principle

Separate interfaces:

```text
ICourseService
IEnrollmentService
IGradeService
```

instead of a large monolithic interface.

---

## Dependency Inversion Principle

Controllers depend on abstractions:

```text
IStudentService
ICourseService
```

instead of concrete implementations.

Dependency Injection will be used throughout the project.

---

# 8. DRY Principle

The project avoids code duplication by using:

* Generic Repository Pattern
* Shared Layouts
* Reusable View Components
* Shared Validation Logic
* Centralized Services

---

# 9. YAGNI Principle

The project focuses only on required functionality.

Included:

* Authentication
* Course Management
* Enrollment
* Assignment Management
* Grade Management

Excluded:

* AI Features
* Live Chat
* Video Streaming
* Complex Analytics
* Mobile Applications

These features are intentionally excluded because they do not contribute to the learning objectives of the project.

---

# 10. Database Design

Main Entities:

* User
* Student
* Instructor
* Course
* Enrollment
* Assignment
* Grade

Relationships:

```text
Student
    │
    ▼
Enrollment
    ▲
    │
Course
    │
    ▼
Assignment
    │
    ▼
Grade

Instructor
    │
    ▼
Course
```

This design demonstrates:

* One-to-Many Relationships
* Many-to-Many Relationships
* Foreign Keys
* Navigation Properties
* Entity Framework Core Mappings

---

# 11. Expected Learning Outcomes

This project demonstrates:

✓ ASP.NET Core MVC

✓ Entity Framework Core

✓ Microsoft SQL Server

✓ Repository Pattern

✓ Dependency Injection

✓ Singleton Pattern

✓ Factory Method Pattern

✓ Adapter Pattern

✓ SOLID Principles

✓ DRY Principle

✓ YAGNI Principle

✓ Layered Architecture

✓ Role-Based Authorization

✓ Enterprise Application Design

The final system serves as a realistic university modernization project while satisfying all Software Architecture Lab requirements.
