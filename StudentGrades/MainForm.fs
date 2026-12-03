// ============================================================
// File:     MainForm.fs
// Owner:    Haidy   (only the owner edits this file)
// Reviewer: Maha
// Task:     Main window: grid, search, Add / Edit / Delete / Reports / Save, Viewer restrictions, auto-save.
// Branch:   feature/haidy-main-form
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// Mocks:    Replace each MOCK body, remove its // MOCK line. Run: git grep -n MOCK MainForm.fs  (must be empty before the final PR)
// ============================================================

module MainForm

open System.Windows.Forms
open Models

// MOCK
let create (user: User) : Form =
    let form = new Form(Text = "Student Grades Management System", Width = 800, Height = 500, StartPosition = FormStartPosition.CenterScreen)
    let students = Storage.sampleStudents
    let header =
        new Label(
            Text = sprintf "Logged in as: %s (%s)" user.Username (Auth.roleLabel user.Role),
            Dock = DockStyle.Top,
            Height = 30)
    let grid = new DataGridView(Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false)
    [ "ID"; "Name"; "Average"; "Letter"; "Status" ]
    |> List.iter (fun c -> grid.Columns.Add(c, c) |> ignore)
    StudentStats.summarizeAll students
    |> List.iter (fun s ->
        grid.Rows.Add([| box (string s.Student.Id)
                         box s.Student.Name
                         box (s.Average.ToString("F2"))
                         box s.Letter
                         box (if s.Passed then "Pass" else "Fail") |])
        |> ignore)
    let reportsBtn = new Button(Text = "Reports", Dock = DockStyle.Bottom, Height = 35)
    reportsBtn.Click.Add(fun _ -> ReportsForm.show students)
    form.Controls.Add grid
    form.Controls.Add reportsBtn
    form.Controls.Add header
    form
