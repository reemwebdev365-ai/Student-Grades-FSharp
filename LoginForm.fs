// ============================================================
// File:     LoginForm.fs
// Owner:    Donia   (only the owner edits this file)
// Reviewer: Asmaa
// Task:     Login window (username, password, error label). show returns User option, None if closed.
// Branch:   feature/donia-login-form
// Contract: signatures are fixed by the team plan, section 5. Do not change them.
// Mocks:    Replace each MOCK body, remove its // MOCK line. Run: git grep -n MOCK LoginForm.fs  (must be empty before the final PR)
// ============================================================

module LoginForm

open Models

// MOCK
let show () : User option =
    Some { Username = "admin"; Password = "admin123"; Role = Admin }
