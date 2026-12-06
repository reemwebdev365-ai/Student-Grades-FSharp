// ============================================================
// File:     Validation.fs
// Owner:    Dania   (only the owner edits this file)
// Reviewer: Asmaa
// Task:     Input validation: ID, name, score, grades, new/edited student, text parsing. Returns Result, never throws.
// Branch:   feature/dania-validation-auth
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// ============================================================

module Validation

open System
open System.Globalization
open Models

let private clean (text: string) : string =
    if isNull text then "" else text.Trim()

// Turns a list of Results into one Result. The first Error (in list order) wins.
let private sequenceResults (results: Result<'a, string> list) : Result<'a list, string> =
    List.foldBack
        (fun r acc ->
            match r, acc with
            | Error e, _ -> Error e
            | _, Error e -> Error e
            | Ok v, Ok vs -> Ok (v :: vs))
        results
        (Ok [])

//  parsing 

let tryParseId (text: string) : Result<int, string> =
    let t : string = clean text
    match Int32.TryParse t with
    | true, v -> Ok v
    | _ -> Error "ID must be a whole number."

let tryParseScore (text: string) : Result<float, string> =
    let t : string = clean text
    match Double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture) with
    | true, v -> Ok v
    | _ -> Error "Score must be a number."

// single-field validation 

let validateId (existing: Student list) (id: int) : Result<int, string> =
    match id with
    | i when i <= 0 -> Error "ID must be greater than 0."
    | i when existing |> List.exists (fun s -> s.Id = i) -> Error "This ID is already used by another student."
    | i -> Ok i

let validateName (name: string) : Result<string, string> =
    match clean name with
    | "" -> Error "Name cannot be empty."
    | n when n.Length > maxNameLength ->
        Error (sprintf "Name cannot be longer than %d characters." maxNameLength)
    | n -> Ok n

let validateScore (score: float) : Result<float, string> =
    match score with
    | s when Double.IsNaN s || s < minScore || s > maxScore ->
        Error (sprintf "Score must be between %g and %g." minScore maxScore)
    | s -> Ok s

// grades list 

let validateGrades (grades: Grade list) : Result<Grade list, string> =
    let subjectKeys =
        grades |> List.map (fun g -> (clean g.Subject).ToLowerInvariant())

    let hasDuplicate =
        (subjectKeys |> List.distinct |> List.length) <> List.length subjectKeys

    match grades with
    | [] -> Error "At least one grade is required."
    | _ when subjectKeys |> List.exists (fun k -> k = "") -> Error "Subject name cannot be empty."
    | _ when hasDuplicate -> Error "Duplicate subject names are not allowed."
    | _ ->
        grades
        |> List.map (fun g ->
            let subject = clean g.Subject
            validateScore g.Score
            |> Result.map (fun s -> { Subject = subject; Score = s })
            |> Result.mapError (fun e -> sprintf "%s: %s" subject e))
        |> sequenceResults

// whole student 

/// Validates name + grades and rebuilds the student with the cleaned values.
let private validateRest (student: Student) : Result<Student, string> =
    validateName student.Name
    |> Result.bind (fun name ->
        validateGrades student.Grades
        |> Result.map (fun grades -> { student with Name = name; Grades = grades }))

let validateNewStudent (existing: Student list) (student: Student) : Result<Student, string> =
    validateId existing student.Id
    |> Result.bind (fun _ -> validateRest student)

let validateEditedStudent (student: Student) : Result<Student, string> =
    // empty list: only checks Id > 0 (the ID itself may stay the same)
    validateId [] student.Id
    |> Result.bind (fun _ -> validateRest student)