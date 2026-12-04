// ============================================================
// File:     Validation.fs
// Owner:    Donia   (only the owner edits this file)
// Reviewer: Asmaa
// Task:     Input validation: ID, name, score, grades, new/edited student, text parsing. Returns Result, never throws.
// Branch:   feature/donia-validation-auth
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// Mocks:    Replace each MOCK body, remove its // MOCK line. Run: git grep -n MOCK Validation.fs  (must be empty before the final PR)
// ============================================================

module Validation

open Models

// MOCK
let validateId (existing: Student list) (id: int) : Result<int, string> = Ok id

// MOCK
let validateName (name: string) : Result<string, string> = Ok name

// MOCK
let validateScore (score: float) : Result<float, string> = Ok score

// MOCK
let validateGrades (grades: Grade list) : Result<Grade list, string> = Ok grades

// MOCK
let validateNewStudent (existing: Student list) (student: Student) : Result<Student, string> = Ok student

// MOCK
let validateEditedStudent (student: Student) : Result<Student, string> = Ok student

// MOCK
let tryParseId (text: string) : Result<int, string> =
    match System.Int32.TryParse text with
    | true, v -> Ok v
    | _ -> Error "ID must be a whole number"

// MOCK
let tryParseScore (text: string) : Result<float, string> =
    match System.Double.TryParse text with
    | true, v -> Ok v
    | _ -> Error "Score must be a number"
