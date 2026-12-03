// ============================================================
// File:     StudentStats.fs
// Owner:    Aya   (only the owner edits this file)
// Reviewer: Sara
// Task:     Per-student statistics: average, letter grade, pass/fail, summary, rank, best/worst grade. No rounding, no loops.
// Branch:   feature/aya-student-stats
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// Mocks:    Replace each MOCK body, remove its // MOCK line. Run: git grep -n MOCK StudentStats.fs  (must be empty before the final PR)
// ============================================================

module StudentStats

open Models

// MOCK
let average (student: Student) : float =
    match student.Grades with
    | [] -> 0.0
    | gs -> gs |> List.averageBy (fun g -> g.Score)

// MOCK
let letterGrade (avg: float) : string =
    match avg with
    | a when a >= gradeA -> "A"
    | a when a >= gradeB -> "B"
    | a when a >= gradeC -> "C"
    | a when a >= gradeD -> "D"
    | _ -> "F"

// MOCK
let isPassed (student: Student) : bool = average student >= passMark

// MOCK
let summarize (student: Student) : StudentSummary =
    let avg = average student
    { Student = student; Average = avg; Letter = letterGrade avg; Passed = isPassed student }

// MOCK
let summarizeAll (students: Student list) : StudentSummary list =
    students |> List.map summarize

// MOCK
let rank (students: Student list) : StudentSummary list =
    students |> summarizeAll |> List.sortByDescending (fun s -> s.Average)

// MOCK
let bestGrade (student: Student) : Grade option =
    match student.Grades with
    | [] -> None
    | gs -> Some (gs |> List.maxBy (fun g -> g.Score))

// MOCK
let worstGrade (student: Student) : Grade option =
    match student.Grades with
    | [] -> None
    | gs -> Some (gs |> List.minBy (fun g -> g.Score))
