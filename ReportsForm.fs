// ============================================================
// File:     ReportsForm.fs
// Owner:    Maha   (only the owner edits this file)
// Reviewer: Haidy
// Task:     Statistics window built from ClassStats.compute and StudentStats.rank. Must handle an empty list.
// Branch:   feature/maha-reports-form
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// Mocks:    Replace each MOCK body, remove its // MOCK line. Run: git grep -n MOCK ReportsForm.fs  (must be empty before the final PR)
// ============================================================

module ReportsForm

open System.Windows.Forms
open Models

// MOCK
let show (students: Student list) : unit =
    use form = new Form(Text = "Reports (MOCK)", Width = 500, Height = 300, StartPosition = FormStartPosition.CenterParent)
    let label = new Label(Text = sprintf "Reports mock - %d students" students.Length, Dock = DockStyle.Fill)
    form.Controls.Add label
    form.ShowDialog() |> ignore
