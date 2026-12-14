# Student Grades Management System

PL-3 · Project idea 3 · built with **F#** and **Windows Forms** (.NET 8).

A desktop application for managing students and their subject grades. It stores each student's ID, name and scores, lets an **Admin** add, edit and delete students, lets a **Viewer** browse and read reports only, and computes per-student and class-wide statistics.

## Features

- **Login** with two roles: `Admin` (full access) and `Viewer` (read-only). The username is not case-sensitive, and the window closes after 3 failed attempts.
- **Main window**: a grid with ID, name, average, letter grade and Pass/Fail status, live search by name, and Add / Edit / Delete / Reports / Save buttons. Delete asks for confirmation. Changes are saved automatically.
- **Add / Edit dialog**: ID (locked while editing), name, and a list of subject scores, with clear validation messages.
- **Reports window**: number of students, class average, pass and fail counts and rates, highest and lowest grade (student, subject, score), top student, per-subject statistics, a ranking table, and an A–F grade distribution chart.
- **Persistence**: data is saved as JSON and loaded on start. If no file exists, 6 sample students are loaded.


## Screenshots

## Screenshots

<table>
  <tr>
    <td align="center" valign="bottom"><img src="docs/images/login.png" alt="Login" height="300"></td>
    <td align="center" valign="bottom"><img src="docs/images/main.png" alt="Main window" height="300"></td>
  </tr>
  <tr>
    <td align="center"><sub><b>Login</b>: Admin or Viewer, 3 attempts, username not case-sensitive</sub></td>
    <td align="center"><sub><b>Main window</b>: grid, live search, Add / Edit / Delete / Reports / Save</sub></td>
  </tr>
  <tr>
    <td align="center" valign="bottom"><img src="docs/images/add.png" alt="Add student" height="300"></td>
    <td align="center" valign="bottom"><img src="docs/images/reports.png" alt="Reports" height="300"></td>
  </tr>
  <tr>
    <td align="center"><sub><b>Add student</b>: ID, name and subject scores, with validation messages</sub></td>
    <td align="center"><sub><b>Reports</b>: class statistics, subject table, ranking and A–F chart</sub></td>
  </tr>
</table>

## Requirements

- Windows 10 or 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (check with `dotnet --list-sdks`)

## Run

```
git clone https://github.com/reemwebdev365-ai/Student-Grades-FSharp.git
cd Student-Grades-FSharp
dotnet build
dotnet run --project StudentGrades
```

Demo accounts:

| Username | Password | Role |
| --- | --- | --- |
| `admin` | `admin123` | Admin |
| `viewer` | `viewer123` | Viewer |

Data is stored in `students.json` next to the executable. Delete that file to go back to the sample students.

## Tests

```
dotnet test Tests\Tests.fsproj
```

23 xUnit tests cover the repository, student and class statistics, validation, the report formatting helpers, and consistency checks between modules (for example, every sample student passes validation).

## Grading rules

| Average | Letter |
| --- | --- |
| 85 and above | A |
| 75 to below 85 | B |
| 65 to below 75 | C |
| 50 to below 65 | D |
| below 50 | F |

A student passes with an average of 50 or more. All limits live in `Models.fs` and are never repeated elsewhere.

## Input rules

- ID: a whole number greater than 0 and not used by another student.
- Name: not empty, at most 50 characters, letters and spaces only.
- Score: a number from 0 to 100.
- Grades: at least one subject, no duplicate subject names, and every subject name contains a letter.

## Project structure

```
StudentGrades/
  Models.fs         types and shared constants
  Validation.fs     input validation (returns Result, never throws)
  Auth.fs           users, login and roles
  Repository.fs     pure add / edit / remove / search functions
  Storage.fs        JSON save and load, sample data
  StudentStats.fs   average, letter grade, ranking
  ClassStats.fs     class statistics
  LoginForm.fs      login window
  StudentDialog.fs  add / edit dialog
  ReportsForm.fs    reports window
  MainForm.fs       main window
  Program.fs        entry point
Tests/              xUnit test project
docs/DEMO.md        demo script
```

The order of the files in `StudentGrades.fsproj` matters in F#: each file can only use the files before it.

## Functional design

- Immutable records (`Student`, `Grade`, `User`) and immutable lists. Add, edit and remove return a new list and never change the original.
- `Result` for operations that can fail (validation, repository, storage) and `option` for values that may be missing.
- Pattern matching for roles, letter grades and results.
- No loops or mutable state in the logic. Mutable state exists only inside the Windows Forms code.
- Numbers are rounded for display only, in the forms.

## Team

| Member | GitHub | Part |
| --- | --- | --- |
| Reem (Team Lead) | [reemwebdev365-ai](https://github.com/reemwebdev365-ai) | Models, Program, project setup, integration |
| Sara | [sarasameh591](https://github.com/sarasameh591) | Repository, Storage |
| Aya | [ayat-allah](https://github.com/ayat-allah) | StudentStats, StudentDialog |
| Asmaa | [Asmaa665](https://github.com/Asmaa665) | ClassStats |
| Dania | [d5ania](https://github.com/d5ania) | Validation, Auth, LoginForm |
| Haidy | [Haidy-Sharaf](https://github.com/Haidy-Sharaf) | MainForm |
| Maha | [mahamahmoud-23](https://github.com/mahamahmoud-23) | ReportsForm, tests, demo script |

## Workflow

Every task was done on its own `feature/...` branch and merged into `main` through a pull request, with a teammate reviewing each one. Commits follow the `feat(scope): ...` style.
