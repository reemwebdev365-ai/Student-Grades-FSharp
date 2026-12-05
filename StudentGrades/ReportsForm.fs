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

let drawDistribution (data: (string * int) list) (g: System.Drawing.Graphics) (width: int) (height: int) : unit =
    let maxCount = data |> List.map snd |> List.fold max 1
    let slot = width / List.length data
    let barWidth = slot - 20
    let baseline = height - 25
    let usable = baseline - 25
    use font = new System.Drawing.Font("Segoe UI", 9.0f)
    use barBrush = new System.Drawing.SolidBrush(System.Drawing.Color.SteelBlue)
    use textBrush = new System.Drawing.SolidBrush(System.Drawing.Color.Black)
    data
    |> List.iteri (fun i (letter, count) ->
        let barHeight = count * usable / maxCount
        let x = i * slot + 10
        let centerX = float32 (x + barWidth / 2 - 5)
        g.FillRectangle(barBrush, x, baseline - barHeight, barWidth, barHeight)
        g.DrawString(string count, font, textBrush, centerX, float32 (baseline - barHeight - 18))
        g.DrawString(letter, font, textBrush, centerX, float32 (baseline + 4)))

let buildChart (students: Student list) : Panel =
    let data = ClassStats.letterDistribution students
    let panel = new Panel(Dock = DockStyle.Fill, BackColor = System.Drawing.Color.White)
    panel.Paint.Add(fun e -> drawDistribution data e.Graphics panel.Width panel.Height)
    panel.Resize.Add(fun _ -> panel.Invalidate())
    panel

let show (students: Student list) : unit =
    let stats = ClassStats.compute students
    use form =
        new Form(
            Text = "Class Reports",
            Width = 800,
            Height = 780,
            StartPosition = FormStartPosition.CenterParent
        )

    let layout =
        new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 7)
    layout.RowStyles.Add(RowStyle(SizeType.Absolute, 170.0f)) |> ignore
    layout.RowStyles.Add(RowStyle(SizeType.Absolute, 28.0f)) |> ignore
    layout.RowStyles.Add(RowStyle(SizeType.Percent, 25.0f)) |> ignore
    layout.RowStyles.Add(RowStyle(SizeType.Absolute, 28.0f)) |> ignore
    layout.RowStyles.Add(RowStyle(SizeType.Percent, 40.0f)) |> ignore
    layout.RowStyles.Add(RowStyle(SizeType.Absolute, 28.0f)) |> ignore
    layout.RowStyles.Add(RowStyle(SizeType.Percent, 35.0f)) |> ignore

    layout.Controls.Add(buildOverviewLabel stats, 0, 0)
    layout.Controls.Add(buildTitle "Subject statistics", 0, 1)
    layout.Controls.Add(buildGrid subjectHeaders (subjectRows stats), 0, 2)
    layout.Controls.Add(buildTitle "Student ranking", 0, 3)
    layout.Controls.Add(buildGrid rankHeaders (rankRows students), 0, 4)
    layout.Controls.Add(buildTitle "Grade distribution (A..F)", 0, 5)
    layout.Controls.Add(buildChart students, 0, 6)

    form.Controls.Add layout
    form.ShowDialog() |> ignore