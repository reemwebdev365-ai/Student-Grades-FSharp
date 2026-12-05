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

/// Turns one summary into one grid row (display only, rounding happens here)
let private toRow (s: StudentSummary) : obj[] =
    [| box (string s.Student.Id)
       box s.Student.Name
       box (s.Average.ToString("F2"))
       box s.Letter
       box (if s.Passed then "Pass" else "Fail") |]

let private makeButton (text: string) =
    new Button(Text = text, Width = 90, Height = 30)

// MOCK
let create (user: User) : Form =
    let form =
        new Form(
            Text = "Student Grades Management System",
            Width = 800,
            Height = 500,
            StartPosition = FormStartPosition.CenterScreen)

    // UI state: a ref cell, because a "let mutable" cannot be used inside event handlers
    let students = ref Storage.sampleStudents

    let header =
        new Label(
            Text = sprintf "Logged in as: %s (%s)" user.Username (Auth.roleLabel user.Role),
            Dock = DockStyle.Top,
            Height = 30)

    let searchBox = new TextBox(Dock = DockStyle.Top, PlaceholderText = "Search by name...")

    let grid = new DataGridView(Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false)
    [ "ID"; "Name"; "Average"; "Letter"; "Status" ]
    |> List.iter (fun c -> grid.Columns.Add(c, c) |> ignore)

    let addBtn = makeButton "Add"
    let editBtn = makeButton "Edit"
    let deleteBtn = makeButton "Delete"
    let reportsBtn = makeButton "Reports"
    let saveBtn = makeButton "Save"

    let buttonPanel = new FlowLayoutPanel(Dock = DockStyle.Bottom, Height = 40)
    [ addBtn; editBtn; deleteBtn; reportsBtn; saveBtn ]
    |> List.iter (fun b -> buttonPanel.Controls.Add b)

    /// Fills the grid from any list of students (the full list now, a search result later)
    let showStudents (list: Student list) =
        grid.Rows.Clear()
        list
        |> StudentStats.summarizeAll
        |> List.iter (fun s -> grid.Rows.Add(toRow s) |> ignore)

        /// Live search: every time the text changes, filter the full list and refresh the grid
    searchBox.TextChanged.Add(fun _ ->
        students.Value
        |> Repository.searchByName searchBox.Text
        |> showStudents)
    
    reportsBtn.Click.Add(fun _ -> ReportsForm.show students.Value)

    form.Controls.Add grid
    form.Controls.Add buttonPanel
    form.Controls.Add searchBox
    form.Controls.Add header

    showStudents students.Value
    form
