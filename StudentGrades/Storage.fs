// ============================================================
// File:     Storage.fs
// Owner:    Sara   (only the owner edits this file)
// Reviewer: Aya
// Task:     Save / load students from file, plus sampleStudents (6+). All I/O lives here only.
// Branch:   feature/sara-storage
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// Mocks:    Replace each MOCK body, remove its // MOCK line. Run: git grep -n MOCK Storage.fs  (must be empty before the final PR)
// ============================================================

module Storage

open Models

// MOCK
let defaultPath : string =
    System.IO.Path.Combine(System.AppContext.BaseDirectory, "students.json")

// MOCK
let sampleStudents : Student list =
    [ { Id = 1; Name = "Ahmed Hassan"
        Grades = [ { Subject = "Math"; Score = 92.0 }; { Subject = "Physics"; Score = 88.0 }; { Subject = "English"; Score = 95.0 } ] }
      { Id = 2; Name = "Mona Ali"
        Grades = [ { Subject = "Math"; Score = 78.0 }; { Subject = "Physics"; Score = 81.0 }; { Subject = "English"; Score = 74.0 } ] }
      { Id = 3; Name = "Omar Khaled"
        Grades = [ { Subject = "Math"; Score = 66.0 }; { Subject = "Physics"; Score = 70.0 }; { Subject = "English"; Score = 62.0 } ] }
      { Id = 4; Name = "Salma Youssef"
        Grades = [ { Subject = "Math"; Score = 55.0 }; { Subject = "Physics"; Score = 51.0 }; { Subject = "English"; Score = 58.0 } ] }
      { Id = 5; Name = "Karim Mostafa"
        Grades = [ { Subject = "Math"; Score = 40.0 }; { Subject = "Physics"; Score = 35.0 }; { Subject = "English"; Score = 48.0 } ] }
      { Id = 6; Name = "Nour Ibrahim"
        Grades = [ { Subject = "Math"; Score = 85.0 }; { Subject = "Physics"; Score = 90.0 }; { Subject = "English"; Score = 79.0 } ] } ]

// MOCK
let saveStudents (path: string) (students: Student list) : Result<unit, string> = Ok ()

// MOCK
let loadStudents (path: string) : Result<Student list, string> = Ok sampleStudents
