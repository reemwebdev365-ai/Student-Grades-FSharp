// ============================================================
// File:     Auth.fs
// Owner:    Donia   (only the owner edits this file)
// Reviewer: Asmaa
// Task:     Users list, login, role permissions (Admin / Viewer). Logic only, no Forms.
// Branch:   feature/donia-validation-auth
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// Mocks:    Replace each MOCK body, remove its // MOCK line. Run: git grep -n MOCK Auth.fs  (must be empty before the final PR)
// ============================================================

module Auth

open Models

// MOCK
let users : User list =
    [ { Username = "admin"; Password = "admin123"; Role = Admin }
      { Username = "viewer"; Password = "viewer123"; Role = Viewer } ]

// MOCK
let login (username: string) (password: string) : User option =
    users |> List.tryFind (fun u -> u.Username = username && u.Password = password)

// MOCK
let canModify (role: Role) : bool =
    match role with
    | Admin -> true
    | Viewer -> false

// MOCK
let roleLabel (role: Role) : string =
    match role with
    | Admin -> "Admin"
    | Viewer -> "Viewer"
