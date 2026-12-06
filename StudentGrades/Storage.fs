
// ============================================================
// File:     Storage.fs
// Owner:    Sara
// Reviewer: Aya
// Task:     Save / load students using JSON.
// Branch:   feature/sara-storage
// Contract: Signatures remain unchanged.
// ============================================================

module Storage

open Models
open System
open System.Globalization
open System.IO
open System.Text.Json

let defaultPath : string =
    Path.Combine(AppContext.BaseDirectory, "students.json")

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

// Convert one student into a JSON object.
let private studentToJson (student: Student) =
    let grades =
        student.Grades
        |> List.map (fun grade ->
            sprintf
                """{"Subject":%s,"Score":%s}"""
                (JsonSerializer.Serialize(grade.Subject))
                (grade.Score.ToString("R", CultureInfo.InvariantCulture)))
        |> String.concat ","

    sprintf
        """{"Id":%d,"Name":%s,"Grades":[%s]}"""
        student.Id
        (JsonSerializer.Serialize(student.Name))
        grades

// Convert one JSON student object into a Student record.
let private parseStudent (element: JsonElement) : Student =
    let id =
        element.GetProperty("Id").GetInt32()

    let name =
        element.GetProperty("Name").GetString()

    let grades =
        element.GetProperty("Grades").EnumerateArray()
        |> Seq.map (fun gradeElement ->
            { Subject = gradeElement.GetProperty("Subject").GetString()
              Score = gradeElement.GetProperty("Score").GetDouble() })
        |> Seq.toList

    { Id = id; Name = name; Grades = grades }

let saveStudents (path: string) (students: Student list) : Result<unit, string> =
    if String.IsNullOrWhiteSpace path then
        Error "File path cannot be empty."
    else
        try
            let json =
                students
                |> List.map studentToJson
                |> String.concat ","
                |> sprintf "[%s]"

            File.WriteAllText(path, json)

            Ok ()
        with ex ->
            Error $"Could not save students: {ex.Message}"

let loadStudents (path: string) : Result<Student list, string> =
    if String.IsNullOrWhiteSpace path then
        Error "File path cannot be empty."
    else
        try
            if not (File.Exists(path)) then
                Ok sampleStudents
            else
                use document = JsonDocument.Parse(File.ReadAllText(path))

                let students =
                    document.RootElement.EnumerateArray()
                    |> Seq.map parseStudent
                    |> Seq.toList

                Ok students
        with ex ->
            Error $"Could not load students: {ex.Message}"
