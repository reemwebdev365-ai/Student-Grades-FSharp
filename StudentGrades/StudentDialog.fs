// ============================================================
// File:     StudentDialog.fs
// Owner:    Aya   (only the owner edits this file)
// Reviewer: Sara
// Task:     Add / Edit student dialog (ID, Name, grades grid) using Validation. Returns Student option.
// Branch:   feature/aya-student-dialog
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// Mocks:    Replace each MOCK body, remove its // MOCK line. Run: git grep -n MOCK StudentDialog.fs  (must be empty before the final PR)
// ============================================================

module StudentDialog

open Models

// MOCK
let showAdd (existing: Student list) : Student option =
    let newId =
        match existing with
        | [] -> 1
        | _ -> (existing |> List.map (fun s -> s.Id) |> List.max) + 1
    Some { Id = newId; Name = "New Student"; Grades = [ { Subject = "Math"; Score = 70.0 } ] }

// MOCK
let showEdit (student: Student) (existing: Student list) : Student option =
    Some student
