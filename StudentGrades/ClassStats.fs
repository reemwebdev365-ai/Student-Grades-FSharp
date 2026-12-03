// ============================================================
// File:     ClassStats.fs
// Owner:    Asmaa   (only the owner edits this file)
// Reviewer: Donia
// Task:     Class statistics: class average, pass/fail counts and rates, highest/lowest grade, subject stats, letter distribution, compute.
// Branch:   feature/asmaa-class-stats
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// Mocks:    Replace each MOCK body, remove its // MOCK line. Run: git grep -n MOCK ClassStats.fs  (must be empty before the final PR)
// ============================================================

module ClassStats

open Models

// MOCK
let classAverage (students: Student list) : float = 0.0

// MOCK
let passFailCounts (students: Student list) : int * int = (0, 0)

// MOCK
let passRate (students: Student list) : float = 0.0

// MOCK
let failRate (students: Student list) : float = 0.0

// MOCK
let highestGrade (students: Student list) : (Student * Grade) option = None

// MOCK
let lowestGrade (students: Student list) : (Student * Grade) option = None

// MOCK
let subjectStats (students: Student list) : SubjectStats list = []

// MOCK
let letterDistribution (students: Student list) : (string * int) list =
    letters |> List.map (fun l -> (l, 0))

// MOCK
let compute (students: Student list) : ClassStatistics =
    { StudentCount = students.Length; ClassAverage = 0.0; PassCount = 0; FailCount = 0
      PassRate = 0.0; FailRate = 0.0; HighestGrade = None; LowestGrade = None
      TopStudent = None; Subjects = [] }
