// ============================================================
// File:     Repository.fs
// Owner:    Sara   (only the owner edits this file)
// Reviewer: Aya
// Task:     Pure add / edit / remove / search on Student list. No mutable, no I/O. Returns a NEW list.
// Branch:   feature/sara-repository
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// Mocks:    Replace each MOCK body, remove its // MOCK line. Run: git grep -n MOCK Repository.fs  (must be empty before the final PR)
// ============================================================

module Repository

open Models

// MOCK
let nextId (students: Student list) : int =
    match students with
    | [] -> 1
    | _ -> (students |> List.map (fun s -> s.Id) |> List.max) + 1

// MOCK
let findById (id: int) (students: Student list) : Student option =
    students |> List.tryFind (fun s -> s.Id = id)

// MOCK
let searchByName (text: string) (students: Student list) : Student list =
    if text = "" then students
    else students |> List.filter (fun s -> s.Name.Contains(text, System.StringComparison.OrdinalIgnoreCase))

// MOCK (adds only, no duplicate check yet)
let addStudent (student: Student) (students: Student list) : Result<Student list, string> =
    Ok (students @ [ student ])

// MOCK (no "not found" check yet)
let editStudent (student: Student) (students: Student list) : Result<Student list, string> =
    Ok (students |> List.map (fun s -> if s.Id = student.Id then student else s))

// MOCK (no "not found" check yet)
let removeStudent (id: int) (students: Student list) : Result<Student list, string> =
    Ok (students |> List.filter (fun s -> s.Id <> id))
