// ============================================================
// File:     ClassStats.fs
// Owner:    Asmaa   (only the owner edits this file)
// Reviewer: Donia
// Task:     Class statistics: class average, pass/fail counts and rates, highest/lowest grade, subject stats, letter distribution, compute.
// Branch:   feature/asmaa-class-stats
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// Status:   All placeholder implementations have been completed.
// ============================================================

module ClassStats
open Models

// Class average
let classAverage (students: Student list) : float =
    match students with
    | [] -> 0.0
    | _ ->
        students
        |> List.averageBy StudentStats.average

// Number of students who passed and failed
let passFailCounts (students: Student list) : int * int =
    let summaries = StudentStats.summarizeAll students

    let passCount =
        summaries
        |> List.filter (fun student -> student.Passed)
        |> List.length

    let failCount = summaries.Length - passCount

    (passCount, failCount)

// Percentage of students who passed
let passRate (students: Student list) : float =
    match students with
    | [] -> 0.0
    | _ ->
        let (passCount, _) = passFailCounts students
        (float passCount / float students.Length) * 100.0

// Percentage of students who failed
let failRate (students: Student list) : float =
    match students with
    | [] -> 0.0
    | _ ->
        let (_, failCount) = passFailCounts students
        (float failCount / float students.Length) * 100.0

// Highest grade in the class
let highestGrade (students: Student list) : (Student * Grade) option =
    students
    |> List.collect (fun student ->
        student.Grades
        |> List.map (fun grade -> (student, grade)))
    |> List.sortByDescending (fun (_, grade) -> grade.Score)
    |> List.tryHead

// Lowest grade in the class
let lowestGrade (students: Student list) : (Student * Grade) option =
    students
    |> List.collect (fun student ->
        student.Grades
        |> List.map (fun grade -> (student, grade)))
    |> List.sortBy (fun (_, grade) -> grade.Score)
    |> List.tryHead

// Statistics for every subject
let subjectStats (students: Student list) : SubjectStats list =
    students
    |> List.collect (fun student ->
        student.Grades
        |> List.map (fun grade -> (student, grade)))
    |> List.groupBy (fun (_, grade) -> grade.Subject)
    |> List.map (fun (subjectName, studentGrades) ->
        let scores =
            studentGrades
            |> List.map (fun (_, grade) -> grade.Score)

        {
            SubjectName = subjectName
            SubjectAverage = List.average scores
            SubjectHighest = List.max scores
            SubjectLowest = List.min scores
        })

// Count students in each letter-grade category
let letterDistribution (students: Student list) : (string * int) list =
    let summaries = StudentStats.summarizeAll students

    letters
    |> List.map (fun letter ->
        let count =
            summaries
            |> List.filter (fun student -> student.Letter = letter)
            |> List.length

        (letter, count))

// Calculate all class statistics
let compute (students: Student list) : ClassStatistics =
    let (passCount, failCount) = passFailCounts students

    let topStudent =
        StudentStats.rank students
        |> List.tryHead

    {
        StudentCount = students.Length
        ClassAverage = classAverage students
        PassCount = passCount
        FailCount = failCount
        PassRate = passRate students
        FailRate = failRate students
        HighestGrade = highestGrade students
        LowestGrade = lowestGrade students
        TopStudent = topStudent
        Subjects = subjectStats students
    }
