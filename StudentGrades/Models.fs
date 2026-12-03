// ============================================================
// File:     Models.fs
// Owner:    Reem   (only the owner edits this file)
// Reviewer: Asmaa
// Task:     Shared types and constants (single source of truth). Do not edit without Reem.
// Branch:   feature/reem-setup
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// ============================================================

module Models

type Role =
    | Admin
    | Viewer

/// One subject score, Score is between 0 and 100
type Grade = { Subject: string; Score: float }

type Student =
    { Id: int
      Name: string
      Grades: Grade list }

type User =
    { Username: string
      Password: string
      Role: Role }

/// Shared constants: never hardcode these numbers in other files
let passMark = 50.0          // pass when Average >= passMark
let minScore = 0.0
let maxScore = 100.0
let maxNameLength = 50
let gradeA = 85.0
let gradeB = 75.0
let gradeC = 65.0
let gradeD = passMark
let letters = [ "A"; "B"; "C"; "D"; "F" ]

type StudentSummary =
    { Student: Student
      Average: float
      Letter: string
      Passed: bool }

type SubjectStats =
    { SubjectName: string
      SubjectAverage: float
      SubjectHighest: float
      SubjectLowest: float }

type ClassStatistics =
    { StudentCount: int
      ClassAverage: float
      PassCount: int
      FailCount: int
      PassRate: float            // percentage 0..100
      FailRate: float            // percentage 0..100
      HighestGrade: (Student * Grade) option
      LowestGrade: (Student * Grade) option
      TopStudent: StudentSummary option
      Subjects: SubjectStats list }
