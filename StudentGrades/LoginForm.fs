// ============================================================
// File:     LoginForm.fs
// Owner:    Dania   (only the owner edits this file)
// Reviewer: Asmaa
// Task:     Login window (username, password, error label). show returns User option, None if closed.
// Branch:   feature/dania-validation-auth
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// ============================================================

module LoginForm

open System
open System.Drawing
open System.Windows.Forms
open Models

// failed attempts allowed before the window closes
let private maxAttempts = 3

let show () : User option =
    use form =
        new Form(
            Text = "Login - Student Grades",
            Width = 360,
            Height = 270,
            StartPosition = FormStartPosition.CenterScreen,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false)

    let userLabel = new Label(Text = "Username", Left = 20, Top = 20, Width = 300)
    let userBox = new TextBox(Left = 20, Top = 42, Width = 300)
    let passLabel = new Label(Text = "Password", Left = 20, Top = 75, Width = 300)
    let passBox = new TextBox(Left = 20, Top = 97, Width = 300, UseSystemPasswordChar = true)
    let errorLabel = new Label(Left = 20, Top = 130, Width = 300, Height = 20, ForeColor = Color.Firebrick)
    let loginBtn = new Button(Text = "Login", Left = 20, Top = 160, Width = 300, Height = 32)

    // UI state only (mutable is allowed here, the logic lives in Auth)
    let loggedIn : User option ref = ref None
    let attempts = ref 0

    // Clear previous error feedback as soon as the user edits either field
    userBox.TextChanged.Add(fun _ -> errorLabel.Text <- "")
    passBox.TextChanged.Add(fun _ -> errorLabel.Text <- "")

    loginBtn.Click.Add(fun _ ->
        if String.IsNullOrWhiteSpace(userBox.Text) || String.IsNullOrEmpty(passBox.Text) then
            errorLabel.Text <- "Please enter both username and password."
            if String.IsNullOrWhiteSpace(userBox.Text) then
                userBox.Focus() |> ignore
            else
                passBox.Focus() |> ignore
        else
            match Auth.login userBox.Text passBox.Text with
            | Some user ->
                loggedIn.Value <- Some user
                form.DialogResult <- DialogResult.OK
                form.Close()
            | None ->
                attempts.Value <- attempts.Value + 1
                passBox.Clear()
                match attempts.Value >= maxAttempts with
                | true ->
                    MessageBox.Show("Too many failed attempts. The application will close.", "Login failed")
                    |> ignore
                    form.Close()
                | false ->
                    errorLabel.Text <- sprintf "Invalid username or password (%d/%d)." attempts.Value maxAttempts
                    passBox.Focus() |> ignore)

    form.AcceptButton <- loginBtn
    form.Controls.AddRange(
        [| userLabel :> Control
           userBox :> Control
           passLabel :> Control
           passBox :> Control
           errorLabel :> Control
           loginBtn :> Control |])

    form.ShowDialog() |> ignore
    loggedIn.Value