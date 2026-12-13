// ============================================================
// File:     StudentDialog.fs
// Owner:    Aya
// Reviewer: Sara
// Task:     Add / Edit / Delete student dialog (ID, Name, grades grid) using Validation. Returns Student option.
// Branch:   feature/aya-student-dialog
// ============================================================
module StudentDialog

open System
open System.Drawing
open System.Windows.Forms
open Models
open Validation
open Repository

/// Outcome of opening the Add/Edit/Delete student modal dialog.
type DialogOutcome =
    | Added of Student
    | Edited of Student
    | Deleted of studentId: int
    | Cancelled

/// Holds the controls for a single repeatable (Subject, Score) row.
type private GradeRowControls =
    { Panel: Panel
      TxtSubject: TextBox
      TxtScore: TextBox
      BtnRemove: Button }

/// Parses and validates all repeatable (Subject, Score) rows.
let private parseAndValidateGrades
    (rows: (string * string) list)
    : Result<Grade list, string> =
    let rec addingGrades acc remaining =
        match remaining with
        | [] -> Ok (List.rev acc)
        | (subjRaw, scoreRaw) :: rest ->
            let subj = (subjRaw: string).Trim()
            let scoreStr = (scoreRaw: string).Trim()
            if String.IsNullOrWhiteSpace(subj) && String.IsNullOrWhiteSpace(scoreStr) then
                // Skip completely blank optional rows
                addingGrades acc rest
            elif String.IsNullOrWhiteSpace(subj) then
                Error "Each entered score must have a subject name."
                // checks whether the subject name is only numbers or symbols to ensure the subject name contains atleast one letter
            elif not (String.exists(fun charCheck -> Char.IsLetter charCheck) subj) then
                Error "Subject name must contain letters"
            else
                match tryParseScore scoreStr with
                | Error msg -> Error (sprintf "Subject '%s': %s" subj msg)
                | Ok score when
                    System.Double.IsNaN score
                    || System.Double.IsInfinity score
                    || score < minScore
                    || score > maxScore ->
                    Error (sprintf "Subject '%s': Score must be between %.0f and %.0f." subj minScore maxScore)
                | Ok score ->
                    match validateScore score with
                    | Error msg -> Error (sprintf "Subject '%s': %s" subj msg)
                    | Ok validScore ->
                        addingGrades ({ Subject = subj; Score = validScore } :: acc) rest

    match addingGrades [] rows with
    | Error msg -> Error msg
    | Ok [] -> Error "Enter at least one subject and score."
    | Ok grades -> validateGrades grades

// Prompts for confirmation before deleting a student.
let confirmDelete (owner: IWin32Window) (student: Student) : int option =
    let msg =
        sprintf "Are you sure you want to delete student '%s' (ID: %d)?"
            student.Name student.Id
    let res =
        MessageBox.Show(
            owner,
            msg,
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        )
    if res = DialogResult.Yes then Some student.Id else None

(* Opens a modal form dialog to Add a new student (existingStudent = None)
or Edit an existing student (existingStudent = Some student). *)
let showDialog
    (owner: IWin32Window)
    (existingStudents: Student list)
    (existingStudent: Student option)
    (allowDelete: bool)
    : DialogOutcome =

    let isEdit = existingStudent.IsSome
    let title = if isEdit then "Edit Student" else "Add Student"

    use form = new Form()
    form.Text <- title
    form.Size <- Size(540, 470)
    form.MinimumSize <- Size(520, 420)
    form.StartPosition <- FormStartPosition.CenterParent
    form.FormBorderStyle <- FormBorderStyle.FixedDialog
    form.MaximizeBox <- false
    form.MinimizeBox <- false

    // --- Header fields: ID & Name ---
    let idLabel = new Label(Text = "Student ID:", Location = Point(24, 22), Size = Size(100, 24))
    let txtId = new TextBox(Location = Point(130, 18), Size = Size(140, 24))

    let initialId =
        match existingStudent with
        | Some s -> s.Id
        | None -> nextId existingStudents

    txtId.Text <- string initialId
    txtId.ReadOnly <- isEdit
    let checkValidId (existing: Student list) (id: int) (currentStudentId: int option) : Result<int, string> =
        if id <= 0 then
            Error "Invalid student ID"
        elif List.exists (fun s -> s.Id = id && Some s.Id <> currentStudentId) existing then
            Error "A student with this ID already exists."
        else
            Ok id

    let nameLabel = new Label(Text = "Full Name:", Location = Point(24, 58), Size = Size(100, 24))
    let txtName = new TextBox(Location = Point(130, 54), Size = Size(365, 24))
    txtName.MaxLength <- maxNameLength
    match existingStudent with
    | Some s -> txtName.Text <- s.Name
    | None -> ()
    // ensures the student name is not empty and contains only letters.
    let validateName (name: string) : Result<string, string> =
        if String.IsNullOrWhiteSpace(name) then
            Error "Name cannot be empty."
        elif ((String.exists(fun charCheck -> Char.IsDigit charCheck) name) || (String.exists(fun charCheck -> Char.IsSymbol charCheck) name) || (String.exists(fun charCheck -> Char.IsPunctuation charCheck) name)) then
            Error "Name should contain letters only."
        else
            Ok name

    // --- Subjects & Scores section header + Add Subject button ---
    let subjectsHeader =
        new Label(
            Text = "Subjects & Scores",
            Font = new Font(form.Font, FontStyle.Bold),
            Location = Point(24, 96),
            Size = Size(160, 24)
        )

    let ColumnHints =
        new Label(
            Text = sprintf "Subject                    Score (%.0f–%.0f)" minScore maxScore,
            ForeColor = SystemColors.GrayText,
            Location = Point(130, 122),
            Size = Size(300, 20)
        )

    let btnAddSubject =
        new Button(
            Text = "+ Add Subject",
            Location = Point(375, 92),
            Size = Size(120, 28)
        )

    // Scrollable container holding repeatable Subject + Score rows
    let rowsContainer =
        new Panel(
            Location = Point(24, 146),
            Size = Size(475, 205),
            AutoScroll = true,
            BorderStyle = BorderStyle.FixedSingle
        )

    let rowPanels () =
        rowsContainer.Controls
        |> Seq.cast<Control>
        |> Seq.choose (fun control ->
            match control with
            | :? Panel as panel -> Some panel
            | _ -> None)
        |> Seq.toList

    let rowControls (panel: Panel) =
        let controls = panel.Controls |> Seq.cast<Control> |> Seq.toList
        let rowLabel =
            controls
            |> List.tryFind (fun control -> control :? Label)

        let subjectText =
            controls
            |> List.tryFind (fun control -> control :? TextBox)

        let scoreText =
            controls
            |> List.tryFind (fun control ->
                match control with
                | :? TextBox as textBox -> textBox.Location.X = 256
                | _ -> false)

        let removeButton =
            controls
            |> List.tryFind (fun control -> control :? Button)

        match rowLabel, subjectText, scoreText, removeButton with
        | Some (:? Label as label),
          Some (:? TextBox as subject),
          Some (:? TextBox as score),
          Some (:? Button as remove) ->
            Some { Panel = panel
                   TxtSubject = subject
                   TxtScore = score
                   BtnRemove = remove }
        | _ -> None

    let layoutRows () =
        let rowHeight = 36
        let panels = rowPanels ()
        panels
        |> List.iteri (fun index panel ->
            panel.Location <- Point(6, 6 + index * rowHeight)
            panel.Size <- Size(445, 30)

            match rowControls panel with
            | Some controls ->
                controls.BtnRemove.Enabled <- (panels.Length > 1)
                controls.Panel.Controls
                |> Seq.cast<Control>
                |> Seq.tryPick (fun control ->
                    match control with
                    | :? Label as label when label.Text.StartsWith("#") ->
                        Some label
                    | _ -> None)
                |> Option.iter (fun label ->
                    label.Text <- sprintf "#%d" (index + 1))
            | None -> ())

    let addGradeRow (subjectText: string) (scoreText: string) =
        let rowIndex = (rowPanels ()).Length + 1
        let panel = new Panel()

        let rowLabel =
            new Label(
                Text = sprintf "#%d" rowIndex,
                ForeColor = SystemColors.GrayText,
                Location = Point(4, 6),
                Size = Size(28, 20)
            )

        let txtSubject =
            new TextBox(
                Text = subjectText,
                Location = Point(36, 3),
                Size = Size(210, 24)
            )

        let txtScore =
            new TextBox(
                Text = scoreText,
                Location = Point(256, 3),
                Size = Size(105, 24)
            )

        let btnRemove =
            new Button(
                Text = "Remove",
                Location = Point(370, 2),
                Size = Size(68, 25)
            )

        let ctrl =
            { Panel = panel
              TxtSubject = txtSubject
              TxtScore = txtScore
              BtnRemove = btnRemove }

        btnRemove.Click.Add(fun _ ->
            if (rowPanels ()).Length > 1 then
                rowsContainer.Controls.Remove(ctrl.Panel)
                layoutRows()
        )

        panel.Controls.AddRange([|
            rowLabel :> Control
            txtSubject :> Control
            txtScore :> Control
            btnRemove :> Control
        |])

        rowsContainer.Controls.Add(panel)
        layoutRows()

    btnAddSubject.Click.Add(fun _ ->
        addGradeRow "" ""
        rowPanels ()
        |> List.tryLast
        |> Option.iter (fun panel ->
            rowsContainer.ScrollControlIntoView(panel) |> ignore
            match rowControls panel with
            | Some controls -> controls.TxtSubject.Focus() |> ignore
            | None -> ())
    )

    // Populate initial subject/score rows
    match existingStudent with
    | Some s when not s.Grades.IsEmpty ->
        s.Grades
        |> List.iter (fun grade ->
            addGradeRow grade.Subject (string grade.Score))
    | _ ->
        // Start with one Subject + Score row ready to fill in
        addGradeRow "" ""

    // --- Footer action buttons ---
    let btnDelete =
        new Button(
            Text = "Delete",
            Location = Point(24, 372),
            Size = Size(95, 32),
            Visible = (isEdit && allowDelete)
        )

    let btnSave =
        new Button(
            Text = "Save",
            Location = Point(295, 372),
            Size = Size(95, 32)
        )

    let btnCancel =
        new Button(
            Text = "Cancel",
            Location = Point(400, 372),
            Size = Size(95, 32),
            DialogResult = DialogResult.Cancel
        )

    form.CancelButton <- btnCancel

    form.Tag <- box Cancelled

    btnDelete.Click.Add(fun _ ->
        match existingStudent with
        | Some s ->
            match confirmDelete form s with
            | Some id ->
                form.Tag <- box (Deleted id)
                form.DialogResult <- DialogResult.OK
                form.Close()
            | None -> ()
        | None -> ()
    )

    btnSave.Click.Add(fun _ ->
        let rowsData =
            rowPanels ()
            |> List.choose rowControls
            |> List.map (fun controls ->
                (controls.TxtSubject.Text, controls.TxtScore.Text))

        let validationResult =
            match tryParseId (txtId.Text.Trim()) with
            | Error msg -> Error msg
            | Ok parsedId ->
                let currentStudentId = existingStudent |> Option.map (fun student -> student.Id)
                let idCheck = checkValidId existingStudents parsedId currentStudentId

                match idCheck with
                | Error msg -> Error msg
                | Ok validId ->
                    match validateName (txtName.Text.Trim()) with
                    | Error msg -> Error msg
                    | Ok validName ->
                        match parseAndValidateGrades rowsData with
                        | Error msg -> Error msg
                        | Ok validGrades ->
                            let candidate =
                                { Id = validId
                                  Name = validName
                                  Grades = validGrades }

                            if isEdit then
                                validateEditedStudent candidate
                            else
                                validateNewStudent existingStudents candidate

        match validationResult with
        | Error errMsg ->
            MessageBox.Show(
                form,
                errMsg,
                "Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            ) |> ignore
        | Ok validStudent ->
            form.Tag <-
                if isEdit then box (Edited validStudent)
                else box (Added validStudent)
            form.DialogResult <- DialogResult.OK
            form.Close()
    )

    form.Controls.AddRange([|
        idLabel :> Control; txtId :> Control
        nameLabel :> Control; txtName :> Control
        subjectsHeader :> Control; btnAddSubject :> Control
        ColumnHints :> Control; rowsContainer :> Control
        btnDelete :> Control; btnSave :> Control; btnCancel :> Control
    |])

    form.ShowDialog(owner) |> ignore
    match form.Tag with
    | :? DialogOutcome as outcome -> outcome
    | _ -> Cancelled

let showAdd(existing: Student list): Student option =
    match showDialog null existing None false with
    | Added s -> Some s
    | _ -> None

let showEdit (student: Student) (existing: Student list): Student option =
    match showDialog null existing (Some student) false with
    | Edited s -> Some s
    | _ -> None