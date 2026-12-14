// ============================================================
// File:     Auth.fs
// Owner:    Dania   (only the owner edits this file)
// Reviewer: Asmaa
// Task:     Users list, login, role permissions (Admin / Viewer). Logic only, no Forms.
// Branch:   feature/dania-validation-auth
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// ============================================================

module Auth

open System
open Models

let users : User list =
    [ { Username = "admin"; Password = "admin123"; Role = Admin }
      { Username = "viewer"; Password = "viewer123"; Role = Viewer } ]

let login (username: string) (password: string) : User option =
    match username, password with
    | null, _ | _, null -> None
    | _ ->
        let cleanUser = username.Trim()
        if String.IsNullOrEmpty(cleanUser) || String.IsNullOrEmpty(password) then
            None
        else
            users
            |> List.tryFind (fun u ->
                String.Equals(u.Username, cleanUser, StringComparison.OrdinalIgnoreCase)
                && u.Password = password)

let canModify (role: Role) : bool =
    match role with
    | Admin -> true
    | Viewer -> false

let roleLabel (role: Role) : string =
    match role with
    | Admin -> "Admin"
    | Viewer -> "Viewer"