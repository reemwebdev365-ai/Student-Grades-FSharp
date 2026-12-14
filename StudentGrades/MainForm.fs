// ============================================================
// File:     MainForm.fs
// Owner:    Haidy   (only the owner edits this file)
// Reviewer: Maha
// Task:     Main window: grid, search, Add / Edit / Delete / Reports / Save, Viewer restrictions, auto-save.
// Branch:   feature/haidy-main-form
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// Mocks:    none (all functions implemented)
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


let create (user: User) : Form =
    let form =
        new Form(
            Text = "Student Grades Management System",
            Width = 800,
            Height = 500,
            StartPosition = FormStartPosition.CenterScreen)

    // UI state: a ref cell, because a "let mutable" cannot be used inside event handlers
    let initialStudents =
        match Storage.loadStudents Storage.defaultPath with
        | Ok list -> list
        | Error msg ->
            MessageBox.Show(msg, "Load error", MessageBoxButtons.OK, MessageBoxIcon.Warning) |> ignore
            Storage.sampleStudents

    let students = ref initialStudents

    let header =
        new Label(
            Text = sprintf "Logged in as: %s (%s)" user.Username (Auth.roleLabel user.Role),
            Dock = DockStyle.Top,
            Height = 30)

    let searchBox = new TextBox(Dock = DockStyle.Top, PlaceholderText = "Search by name...")

    let grid =
        new DataGridView(
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false)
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

    // Viewer is read-only: disable the editing buttons (the handlers also re-check)
    let canEdit = Auth.canModify user.Role
    [ addBtn; editBtn; deleteBtn ]
    |> List.iter (fun b -> b.Enabled <- canEdit)

    /// Fills the grid from any list of students
    let showStudents (list: Student list) =
        grid.Rows.Clear()
        list
        |> StudentStats.summarizeAll
        |> List.iter (fun s -> grid.Rows.Add(toRow s) |> ignore)
        grid.CurrentCell <- null
        grid.ClearSelection()
    /// Redraws the grid from the current list, keeping the active search text
    let refresh () =
        students.Value
        |> Repository.searchByName searchBox.Text
        |> showStudents

    let showError (message: string) =
        MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error) |> ignore

    /// Id of the selected row, or None if nothing is selected
    let selectedId () : int option =
        if grid.SelectedRows.Count = 0 then
            None
        else
            match Validation.tryParseId (string grid.SelectedRows.[0].Cells.[0].Value) with
            | Ok id -> Some id
            | Error _ -> None

    /// Stores the new list, refreshes the grid, then auto-saves to file
    let applyChange (updated: Student list) =
        students.Value <- updated
        refresh ()
        match Storage.saveStudents Storage.defaultPath updated with
        | Ok () -> ()
        | Error msg -> showError msg

    searchBox.TextChanged.Add(fun _ -> refresh ())

    deleteBtn.Click.Add(fun _ ->
        if not (Auth.canModify user.Role) then
            showError "You do not have permission to delete students."
        else
            match selectedId () with
            | None -> showError "Please select a student first."
            | Some id ->
                let answer =
                    MessageBox.Show(
                        sprintf "Delete student with ID %d?" id,
                        "Confirm delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question)
                if answer = DialogResult.Yes then
                    match Repository.removeStudent id students.Value with
                    | Ok updated -> applyChange updated
                    | Error msg -> showError msg)

    addBtn.Click.Add(fun _ ->
        if not (Auth.canModify user.Role) then
            showError "You do not have permission to add students."
        else
            match StudentDialog.showAdd students.Value with
            | None -> ()
            | Some student ->
                match Repository.addStudent student students.Value with
                | Ok updated -> applyChange updated
                | Error msg -> showError msg)

    editBtn.Click.Add(fun _ ->
        if not (Auth.canModify user.Role) then
            showError "You do not have permission to edit students."
        else
            match selectedId () with
            | None -> showError "Please select a student first."
            | Some id ->
                match Repository.findById id students.Value with
                | None -> showError "Student not found."
                | Some current ->
                    match StudentDialog.showEdit current students.Value with
                    | None -> ()
                    | Some edited ->
                        match Repository.editStudent edited students.Value with
                        | Ok updated -> applyChange updated
                        | Error msg -> showError msg)

    saveBtn.Click.Add(fun _ ->
        match Storage.saveStudents Storage.defaultPath students.Value with
        | Ok () ->
            MessageBox.Show("Saved successfully.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information) |> ignore
        | Error msg -> showError msg)

    reportsBtn.Click.Add(fun _ -> ReportsForm.show students.Value)

    form.Controls.Add grid
    form.Controls.Add buttonPanel
    form.Controls.Add searchBox
    form.Controls.Add header

    // The grid selects the first row when the window opens, so clear it after the form is shown
    form.Shown.Add(fun _ ->
        grid.CurrentCell <- null
        grid.ClearSelection())

    refresh ()
    form
