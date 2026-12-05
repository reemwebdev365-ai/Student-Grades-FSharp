// ============================================================
// File:     Storage.fs
// Owner:    Sara   (only the owner edits this file)
// Reviewer: Aya
// Task:     Save / load students from file, plus sampleStudents (6+). All I/O lives here only.
// Branch:   feature/sara-storage
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// ============================================================

module Storage
open Models
open System
open System.Globalization
open System.IO
open System.Text

let defaultPath : string =
    System.IO.Path.Combine(System.AppContext.BaseDirectory, "students.csv")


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
let private encodeText (value: string) =
    Convert.ToBase64String(Encoding.UTF8.GetBytes(value))

let private decodeText (value: string) =
    Encoding.UTF8.GetString(Convert.FromBase64String(value))

let private studentToLine (student: Student) =
    let gradeFields =
        student.Grades
        |> List.collect (fun grade ->
            [ encodeText grade.Subject
              grade.Score.ToString("R", CultureInfo.InvariantCulture) ])

    String.concat "," ([ string student.Id; encodeText student.Name ] @ gradeFields)

let saveStudents (path: string) (students: Student list) : Result<unit, string> =
    if String.IsNullOrWhiteSpace path then
        Error "File path cannot be empty."
    else
        try
            let lines =
                students
                |> List.map studentToLine

            File.WriteAllLines(path, lines)

            Ok ()
        with ex ->
            Error $"Could not save students: {ex.Message}"

let private parseStudentLine (line: string) : Student =
    let fields = line.Split([| ',' |])

    if fields.Length < 2 || (fields.Length - 2) % 2 <> 0 then
        failwith "Invalid student row format."

    let id =
        Int32.Parse(fields[0], CultureInfo.InvariantCulture)

    let name =
        decodeText fields[1]

    let grades =
        fields
        |> Array.skip 2
        |> Array.chunkBySize 2
        |> Array.map (fun pair ->
            { Subject = decodeText pair[0]
              Score = Double.Parse(pair[1], CultureInfo.InvariantCulture) })
        |> Array.toList

    { Id = id; Name = name; Grades = grades }

let loadStudents (path: string) : Result<Student list, string> =
    if String.IsNullOrWhiteSpace path then
        Error "File path cannot be empty."
    else
        try
            if not (File.Exists(path)) then
                Ok sampleStudents
            else
                let students =
                    File.ReadAllLines(path)
                    |> Array.filter (fun line -> not (String.IsNullOrWhiteSpace line))
                    |> Array.map parseStudentLine
                    |> Array.toList

                Ok students
        with ex ->
            Error$"Could not load students: {ex.Message}"