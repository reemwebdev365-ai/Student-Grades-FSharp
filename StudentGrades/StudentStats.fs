// ============================================================
// File:     StudentStats.fs
// Owner:    Aya   (only the owner edits this file)
// Reviewer: Sara
// Branch:   feature/aya-student-stats
// ============================================================

module StudentStats

open Models

let average (student: Student) : float =
    match student.Grades with
    | [] -> 0.0
    | grade -> grade |> List.averageBy (fun g -> g.Score)

let letterGrade (avg: float) : string =
    match avg with
    | a when a >= gradeA -> "A"
    | a when a >= gradeB -> "B"
    | a when a >= gradeC -> "C"
    | a when a >= gradeD -> "D"
    | _ -> "F"

let isPassed (student: Student) : bool = average student >= passMark

let summarize (student: Student) : StudentSummary =
    let avg = average student
    { Student = student; Average = avg; Letter = letterGrade avg; Passed = isPassed student }

let summarizeAll (students: Student list) : StudentSummary list =
    students |> List.map summarize

let rank (students: Student list) : StudentSummary list =
    students |> summarizeAll |> List.sortByDescending (fun s -> s.Average)

let bestGrade (student: Student) : Grade option =
    match student.Grades with
    | [] -> None
    | grade -> Some (grade |> List.maxBy (fun g -> g.Score))

let worstGrade (student: Student) : Grade option =
    match student.Grades with
    | [] -> None
    | grade -> Some (grade |> List.minBy (fun g -> g.Score))
