// ============================================================
// File:     Program.fs
// Owner:    Reem   (only the owner edits this file)
// Reviewer: Asmaa
// Task:     Entry point: load data, show login, open main window.
// Branch:   feature/reem-integration
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// ============================================================

module Program

open System
open System.Windows.Forms

[<EntryPoint>]
[<STAThread>]
let main _ =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault false

    match Storage.loadStudents Storage.defaultPath with
    | Error msg ->
        MessageBox.Show(msg, "Error loading data") |> ignore
        1
    | Ok _ ->
        match LoginForm.show () with
        | Some user ->
            Application.Run(MainForm.create user)
            0
        | None -> 0
