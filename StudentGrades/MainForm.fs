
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
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            BackgroundColor = System.Drawing.Color.White)
    [ "ID"; "Name"; "Average"; "Letter"; "Status" ]
    |> List.iter (fun c -> grid.Columns.Add(c, c) |> ignore)
 
    // Every column fits its content. Only the last one stretches when the window is widened,
    // so a vertical scrollbar never forces a horizontal one.
    grid.Columns.["Status"].AutoSizeMode <- DataGridViewAutoSizeColumnMode.Fill
    grid.Columns.["Status"].MinimumWidth <- 60
 
    // Display only: slightly smaller text, comfortable spacing
    grid.DefaultCellStyle.Font <- new System.Drawing.Font("Segoe UI", 10.0f)
    grid.DefaultCellStyle.Padding <- Padding(6, 3, 6, 3)
    grid.RowTemplate.Height <- 30
 
    // Header row styling (display only)
    grid.EnableHeadersVisualStyles <- false
    grid.ColumnHeadersDefaultCellStyle.BackColor <- System.Drawing.Color.SteelBlue
    grid.ColumnHeadersDefaultCellStyle.ForeColor <- System.Drawing.Color.White
    grid.ColumnHeadersDefaultCellStyle.Font <-
        new System.Drawing.Font("Segoe UI", 10.0f, System.Drawing.FontStyle.Bold)
    grid.ColumnHeadersDefaultCellStyle.Padding <- Padding(6, 3, 6, 3)
    grid.ColumnHeadersHeightSizeMode <- DataGridViewColumnHeadersHeightSizeMode.AutoSize
 
    let addBtn = makeButton "Add"
    let editBtn = makeButton "Edit"
    let deleteBtn = makeButton "Delete"
    let reportsBtn = makeButton "Reports"
    let saveBtn = makeButton "Save"
 
    // Buttons centered at the bottom: flexible side columns, 5 auto-sized middle columns
    let buttonPanel =
        new TableLayoutPanel(Dock = DockStyle.Bottom, Height = 44, ColumnCount = 7, RowCount = 1)
    buttonPanel.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore
    buttonPanel.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 50.0f)) |> ignore
    [ addBtn; editBtn; deleteBtn; reportsBtn; saveBtn ]
    |> List.iteri (fun i b ->
        buttonPanel.ColumnStyles.Add(ColumnStyle(SizeType.AutoSize)) |> ignore
        b.Anchor <- AnchorStyles.None
        buttonPanel.Controls.Add(b, i + 1, 0))
    buttonPanel.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 50.0f)) |> ignore
 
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
 
    // After the window is shown: clear the auto-selected first row and
    // make the window exactly as wide as the table (no empty space on the right)
    form.Shown.Add(fun _ ->
        grid.CurrentCell <- null
        grid.ClearSelection()
        let tableWidth =
            grid.Columns
            |> Seq.cast<DataGridViewColumn>
            |> Seq.sumBy (fun c -> c.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells, true))
        form.ClientSize <- System.Drawing.Size(max (tableWidth + 2) 500, form.ClientSize.Height))
 
    refresh ()
    form
