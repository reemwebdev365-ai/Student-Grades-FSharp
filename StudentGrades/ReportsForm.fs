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

// ---------- Formatting helpers (pure) ----------

let formatNumber (value: float) : string =
    value.ToString("F2")

let formatPercent (value: float) : string =
    formatNumber value + "%"

let describeGrade (entry: (Student * Grade) option) : string =
    match entry with
    | Some (student, grade) ->
        sprintf "%s - %s - %s" student.Name grade.Subject (formatNumber grade.Score)
    | None -> "-"

let describeTopStudent (top: StudentSummary option) : string =
    match top with
    | Some summary ->
        sprintf "%s (%s)" summary.Student.Name (formatNumber summary.Average)
    | None -> "-"

let overviewLines (stats: ClassStatistics) : string list =
    [ sprintf "Students: %d" stats.StudentCount
      sprintf "Class average: %s" (formatNumber stats.ClassAverage)
      sprintf "Passed: %d (%s)" stats.PassCount (formatPercent stats.PassRate)
      sprintf "Failed: %d (%s)" stats.FailCount (formatPercent stats.FailRate)
      sprintf "Highest grade: %s" (describeGrade stats.HighestGrade)
      sprintf "Lowest grade: %s" (describeGrade stats.LowestGrade)
      sprintf "Top student: %s" (describeTopStudent stats.TopStudent) ]

let subjectHeaders : string list =
    [ "Subject"; "Average"; "Highest"; "Lowest" ]

let subjectRow (s: SubjectStats) : string list =
    [ s.SubjectName
      formatNumber s.SubjectAverage
      formatNumber s.SubjectHighest
      formatNumber s.SubjectLowest ]

let subjectRows (stats: ClassStatistics) : string list list =
    stats.Subjects |> List.map subjectRow

let rankHeaders : string list =
    [ "Rank"; "ID"; "Name"; "Average"; "Letter"; "Status" ]

let statusLabel (passed: bool) : string =
    match passed with
    | true -> "Pass"
    | false -> "Fail"

let rankRow (position: int) (summary: StudentSummary) : string list =
    [ string (position + 1)
      string summary.Student.Id
      summary.Student.Name
      formatNumber summary.Average
      summary.Letter
      statusLabel summary.Passed ]

let rankRows (students: Student list) : string list list =
    students |> StudentStats.rank |> List.mapi rankRow

// ---------- UI builders ----------

let buildGrid (headers: string list) (rows: string list list) : DataGridView =
    let grid =
        new DataGridView(
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        )
    headers |> List.iter (fun h -> grid.Columns.Add(h, h) |> ignore)
    rows |> List.iter (fun row -> grid.Rows.Add(row |> List.toArray |> Array.map box) |> ignore)
    grid

let buildOverviewLabel (stats: ClassStatistics) : Label =
    new Label(
        Text = String.concat System.Environment.NewLine (overviewLines stats),
        Dock = DockStyle.Fill,
        Font = new System.Drawing.Font("Segoe UI", 11.0f),
        Padding = Padding(10)
    )

let buildTitle (text: string) : Label =
    new Label(
        Text = text,
        Dock = DockStyle.Top,
        Height = 28,
        Font = new System.Drawing.Font("Segoe UI", 10.0f, System.Drawing.FontStyle.Bold),
        Padding = Padding(10, 6, 0, 0)
    )

let show (students: Student list) : unit =
    let stats = ClassStats.compute students
    use form =
        new Form(
            Text = "Class Reports",
            Width = 800,
            Height = 700,
            StartPosition = FormStartPosition.CenterParent
        )

    let layout =
        new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5)
    layout.RowStyles.Add(RowStyle(SizeType.Absolute, 190.0f)) |> ignore
    layout.RowStyles.Add(RowStyle(SizeType.Absolute, 28.0f)) |> ignore
    layout.RowStyles.Add(RowStyle(SizeType.Percent, 40.0f)) |> ignore
    layout.RowStyles.Add(RowStyle(SizeType.Absolute, 28.0f)) |> ignore
    layout.RowStyles.Add(RowStyle(SizeType.Percent, 60.0f)) |> ignore

    layout.Controls.Add(buildOverviewLabel stats, 0, 0)
    layout.Controls.Add(buildTitle "Subject statistics", 0, 1)
    layout.Controls.Add(buildGrid subjectHeaders (subjectRows stats), 0, 2)
    layout.Controls.Add(buildTitle "Student ranking", 0, 3)
    layout.Controls.Add(buildGrid rankHeaders (rankRows students), 0, 4)

    form.Controls.Add layout
    form.ShowDialog() |> ignore