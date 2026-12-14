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

/// Safely trims leading and trailing whitespace from a string, returning an empty string if null.
let private clean (text: string) : string =
    if isNull text then "" else text.Trim()

/// Combines a list of Result values into a single Result containing a list of values.
/// Short-circuits on the first Error encountered in list order.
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

/// Parses a raw text input into a 32-bit integer ID after trimming whitespace.
/// Returns Ok id if valid, or Error with a user-friendly message if parsing fails.
let tryParseId (text: string) : Result<int, string> =
    let t : string = clean text
    match Int32.TryParse t with
    | true, v -> Ok v
    | _ -> Error "ID must be a whole number."

/// Parses a raw text input into a floating-point score using InvariantCulture (dot decimal separator).
/// Returns Ok score if valid, or Error with a descriptive message if parsing fails.
let tryParseScore (text: string) : Result<float, string> =
    let t : string = clean text
    match Double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture) with
    | true, v -> Ok v
    | _ -> Error "Score must be a number."

// single-field validation 

/// Validates that a student ID is strictly positive (> 0) and does not already exist in the student list.
let validateId (existing: Student list) (id: int) : Result<int, string> =
    match id with
    | i when i <= 0 -> Error "ID must be greater than 0."
    | i when existing |> List.exists (fun s -> s.Id = i) -> Error "This ID is already used by another student."
    | i -> Ok i

/// Validates that a student ID is positive and unique, excluding the current student's ID during edits.
let checkValidId (existing: Student list) (id: int) (currentStudentId: int option) : Result<int, string> =
    if id <= 0 then
        Error "Invalid student ID"
    elif List.exists (fun s -> s.Id = id && Some s.Id <> currentStudentId) existing then
        Error "A student with this ID already exists."
    else
        Ok id

/// Validates that a student name is non-empty after trimming, contains letters only, and does not exceed maxNameLength.
/// Returns the trimmed name on success.
let validateName (name: string) : Result<string, string> =
    match clean name with
    | "" -> Error "Name cannot be empty."
    | n when
        String.exists
            (fun charCheck ->
                Char.IsDigit charCheck
                || Char.IsSymbol charCheck
                || Char.IsPunctuation charCheck)
            n ->
        Error "Name should contain letters only."
    | n when n.Length > maxNameLength ->
        Error (sprintf "Name cannot be longer than %d characters." maxNameLength)
    | n -> Ok n

/// Validates that a numeric score is not NaN and falls within [minScore, maxScore].
let validateScore (score: float) : Result<float, string> =
    match score with
    | s when Double.IsNaN s || s < minScore || s > maxScore ->
        Error (sprintf "Score must be between %g and %g." minScore maxScore)
    | s -> Ok s

// grades list 

/// Validates a student's list of grades: ensures at least one grade exists, no subject names are empty,
/// no duplicate subjects exist (case-insensitive), and every individual score is within valid bounds.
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

/// Parses and validates all repeatable (Subject, Score) rows.
let parseAndValidateGrades
    (rows: (string * string) list)
    : Result<Grade list, string> =
    let rec addingGrades acc remaining =
        match remaining with
        | [] -> Ok (List.rev acc)
        | (subjRaw, scoreRaw) :: rest ->
            let subj = clean subjRaw
            let scoreStr = clean scoreRaw
            if String.IsNullOrWhiteSpace(subj) && String.IsNullOrWhiteSpace(scoreStr) then
                // Skip completely blank optional rows
                addingGrades acc rest
            elif String.IsNullOrWhiteSpace(subj) then
                Error "Each entered score must have a subject name."
                // checks whether the subject name is only numbers or symbols to ensure the subject name contains atleast one letter
            elif not (String.exists(fun charCheck -> Char.IsLetter charCheck) subj) then
                Error "Subject name must contain letters"
            else
                match tryParseScore scoreStr with
                | Error msg -> Error (sprintf "Subject '%s': %s" subj msg)
                | Ok score when
                    System.Double.IsNaN score
                    || System.Double.IsInfinity score
                    || score < minScore
                    || score > maxScore ->
                    Error (sprintf "Subject '%s': Score must be between %.0f and %.0f." subj minScore maxScore)
                | Ok score ->
                    match validateScore score with
                    | Error msg -> Error (sprintf "Subject '%s': %s" subj msg)
                    | Ok validScore ->
                        addingGrades ({ Subject = subj; Score = validScore } :: acc) rest

    match addingGrades [] rows with
    | Error msg -> Error msg
    | Ok [] -> Error "Enter at least one subject and score."
    | Ok grades -> validateGrades grades

// whole student 

/// Validates name + grades and rebuilds the student record with the cleaned values.
let private validateRest (student: Student) : Result<Student, string> =
    validateName student.Name
    |> Result.bind (fun name ->
        validateGrades student.Grades
        |> Result.map (fun grades -> { student with Name = name; Grades = grades }))

/// Validates a brand-new student record, enforcing ID uniqueness against the existing student list.
let validateNewStudent (existing: Student list) (student: Student) : Result<Student, string> =
    validateId existing student.Id
    |> Result.bind (fun _ -> validateRest student)

/// Validates an edited student record, checking that ID > 0 without failing on its own existing ID.
let validateEditedStudent (student: Student) : Result<Student, string> =
    // empty list: only checks Id > 0 (the ID itself may stay the same)
    validateId [] student.Id
    |> Result.bind (fun _ -> validateRest student)