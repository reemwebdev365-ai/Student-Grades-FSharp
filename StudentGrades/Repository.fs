// ============================================================
// File:     Repository.fs
// Owner:    Sara   (only the owner edits this file)
// Reviewer: Aya
// Task:     Pure add / edit / remove / search on Student list. No mutable, no I/O. Returns a NEW list.
// Branch:   feature/sara-repository
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// ============================================================

module Repository

open Models

let nextId (students: Student list) : int =
    match students with
    | [] -> 1
    | _ -> (students |> List.map (fun s -> s.Id) |> List.max) + 1

let findById (id: int) (students: Student list) : Student option =
    students |> List.tryFind (fun s -> s.Id = id)

let searchByName (text: string) (students: Student list) : Student list =
    if text = "" then students
    else students |> List.filter (fun s -> s.Name.Contains(text, System.StringComparison.OrdinalIgnoreCase))

let addStudent (student: Student) (students: Student list) : Result<Student list, string> =
    match students |> List.exists (fun s -> s.Id = student.Id) with
    | true -> Error "A student with this ID already exists."
    | false -> Ok (students @ [ student ])

let editStudent (student: Student) (students: Student list) : Result<Student list, string> =
    match students |> List.exists (fun s -> s.Id = student.Id) with
    | false -> Error "Student not found."
    | true ->
        Ok (students |> List.map (fun s -> if s.Id = student.Id then student else s))

let removeStudent (id: int) (students: Student list) : Result<Student list, string> =
    match students |> List.exists (fun s -> s.Id = id) with
    | false -> Error "Student not found."
    | true -> Ok (students |> List.filter (fun s -> s.Id <> id))
