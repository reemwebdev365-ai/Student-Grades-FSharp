module Tests

open Xunit
open Models

// ---------- ReportsForm: formatting ----------

[<Fact>]
let ``formatNumber rounds to two decimals`` () =
    Assert.Equal("85.00", ReportsForm.formatNumber 85.0)
    Assert.Equal("66.67", ReportsForm.formatNumber 66.6666)

[<Fact>]
let ``formatPercent adds percent sign`` () =
    Assert.Equal("66.67%", ReportsForm.formatPercent 66.6666)
    Assert.Equal("0.00%", ReportsForm.formatPercent 0.0)


// ---------- Test data (built by hand) ----------

let studentA : Student =
    { Id = 1
      Name = "Ali"
      Grades = [ { Subject = "Math"; Score = 90.0 }; { Subject = "Physics"; Score = 80.0 } ] }

let studentB : Student =
    { Id = 2
      Name = "Sara"
      Grades = [ { Subject = "Math"; Score = 40.0 }; { Subject = "Physics"; Score = 30.0 } ] }

let emptyStats : ClassStatistics =
    { StudentCount = 0; ClassAverage = 0.0; PassCount = 0; FailCount = 0
      PassRate = 0.0; FailRate = 0.0; HighestGrade = None; LowestGrade = None
      TopStudent = None; Subjects = [] }

// ---------- ReportsForm: overview ----------

[<Fact>]
let ``overviewLines on empty stats shows dashes and zeros`` () =
    let lines = ReportsForm.overviewLines emptyStats
    Assert.Equal("Students: 0", lines.[0])
    Assert.Equal("Highest grade: -", lines.[4])
    Assert.Equal("Top student: -", lines.[6])

[<Fact>]
let ``overviewLines formats highest grade with student and subject`` () =
    let stats = { emptyStats with HighestGrade = Some (studentA, { Subject = "Math"; Score = 90.0 }) }
    let lines = ReportsForm.overviewLines stats
    Assert.Equal("Highest grade: Ali - Math - 90.00", lines.[4])

// ---------- ReportsForm: tables ----------

[<Fact>]
let ``statusLabel maps bool to Pass or Fail`` () =
    Assert.Equal("Pass", ReportsForm.statusLabel true)
    Assert.Equal("Fail", ReportsForm.statusLabel false)

[<Fact>]
let ``rankRows on empty list is empty`` () =
    Assert.Empty(ReportsForm.rankRows [])

[<Fact>]
let ``rankRows orders by average descending and numbers from 1`` () =
    let rows = ReportsForm.rankRows [ studentB; studentA ]
    Assert.Equal("1", rows.[0].[0])
    Assert.Equal("Ali", rows.[0].[2])
    Assert.Equal("2", rows.[1].[0])
    Assert.Equal("Sara", rows.[1].[2])


// ---------- StudentStats: letter grade boundaries ----------

[<Fact>]
let ``letterGrade is correct at the boundaries`` () =
    Assert.Equal("A", StudentStats.letterGrade gradeA)
    Assert.Equal("B", StudentStats.letterGrade gradeB)
    Assert.Equal("C", StudentStats.letterGrade gradeC)
    Assert.Equal("D", StudentStats.letterGrade gradeD)

[<Fact>]
let ``letterGrade is F just below the pass mark`` () =
    Assert.Equal("F", StudentStats.letterGrade (gradeD - 0.01))
    Assert.Equal("B", StudentStats.letterGrade (gradeA - 0.01))

[<Fact>]
let ``average of student with no grades is zero`` () =
    let empty = { studentA with Grades = [] }
    Assert.Equal(0.0, StudentStats.average empty)

[<Fact>]
let ``average of studentA is 85`` () =
    Assert.Equal(85.0, StudentStats.average studentA)

// ---------- Repository ----------

[<Fact>]
let ``addStudent with duplicate id returns Error`` () =
    match Repository.addStudent studentA [ studentA ] with
    | Error _ -> ()
    | Ok _ -> failwith "expected Error for duplicate Id"

[<Fact>]
let ``removeStudent with unknown id returns Error`` () =
    match Repository.removeStudent 999 [ studentA ] with
    | Error _ -> ()
    | Ok _ -> failwith "expected Error for unknown Id"

[<Fact>]
let ``removeStudent removes only that student`` () =
    match Repository.removeStudent 1 [ studentA; studentB ] with
    | Ok result -> Assert.Equal<Student list>([ studentB ], result)
    | Error e -> failwith e

// ---------- ClassStats ----------

[<Fact>]
let ``compute on empty list does not crash and rates are zero`` () =
    let stats = ClassStats.compute []
    Assert.Equal(0, stats.StudentCount)
    Assert.Equal(0.0, stats.PassRate)
    Assert.Equal(0.0, stats.FailRate)

[<Fact>]
let ``pass rate plus fail rate equals 100`` () =
    let stats = ClassStats.compute [ studentA; studentB ]
    Assert.Equal(100.0, stats.PassRate + stats.FailRate)

// ---------- Validation ----------

[<Fact>]
let ``validateScore rejects values outside the range`` () =
    Assert.True(Result.isError (Validation.validateScore (maxScore + 1.0)))
    Assert.True(Result.isError (Validation.validateScore (minScore - 1.0)))
    Assert.True(Result.isOk (Validation.validateScore maxScore))