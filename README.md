# Learning Management System (LMS)

A console-based Learning Management System implemented in C#, supporting three user roles: Student, Teacher, and Administrator. Data is persisted to files across sessions.

## Features

### Student
- View incoming messages for enrolled courses
- View grade for a specific course
- View full academic record (all grades, GPA, total credit hours)

### Teacher
- Upload grades for students in a specific course (auto-updates student GPA)
- Send messages to all students in a specific course
- View grades and averages for a specific course

### Administrator
- Add new courses (with teacher and student assignments)
- Add students to existing courses
- View full information of all courses
- Enable / disable student accounts

## User Roles & Credentials (initial data)

| Role | Username | Password |
|---|---|---|
| Admin | admin | 00 |
| Teacher | ahmad | 11 |
| Teacher | ali | 22 |
| Teacher | rashed | 33 |
| Student | omar | 111 |
| Student | samer | 222 |
| Student | ruba | 333 |
| Student | reem | 444 |

## Data Persistence

All data is stored in files (not in-memory only). The system loads initial data on first run and reflects all changes in subsequent runs. Entities stored: students, teachers, courses, grades, messages.

## GPA Calculation

When a grade is uploaded for a student:

```
new GPA = ((old GPA * old total CHs) + (new grade * course CHs)) / new total CHs
```

## Build & Run

Requires .NET / Visual Studio (C#).

```bash
dotnet run
```

Or open in Visual Studio and run the project.

On startup, the system displays a login screen with three options: Admin, Teacher, or Student. Each session shows only the functions relevant to the logged-in user type.

## Tech

C# · .NET · File I/O · Object-Oriented Design

## Course

Term Project — Learning Management System  
Computer Engineering Department, Jordan University of Science and Technology
