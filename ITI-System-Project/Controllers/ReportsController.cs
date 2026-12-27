using System.Data;
using System.Globalization;
using ITI_System_Project.Data;
using ITI_System_Project.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ITI_System_Project.Controllers;

[Authorize(Roles = "Admin")]
public class ReportsController : Controller
{
    private readonly AppDbContext _db;

    public ReportsController(AppDbContext db) => _db = db;

    public IActionResult Index() => View();

    public async Task<IActionResult> StudentsByTrack(int? trackId)
    {
        var model = new ReportViewModel
        {
            Title = "Students by track",
            Filters = { await Tracks(trackId) }
        };
        if (trackId is not null)
            await Run(model, "dbo.usp_GetStudentsByTrack", ("@TrackID", trackId.Value));
        return View("Report", model);
    }

    public async Task<IActionResult> StudentGrades(int? studentId)
    {
        var model = new ReportViewModel
        {
            Title = "Student grades",
            Filters = { await Students(studentId) }
        };
        if (studentId is not null)
            await Run(model, "dbo.usp_GetStudentGrades", ("@StudentID", studentId.Value));
        return View("Report", model);
    }

    public async Task<IActionResult> InstructorCourses(int? instructorId)
    {
        var model = new ReportViewModel
        {
            Title = "Instructor courses",
            Filters = { await Instructors(instructorId) }
        };
        if (instructorId is not null)
            await Run(model, "dbo.usp_GetInstructorCourses", ("@InstructorID", instructorId.Value));
        return View("Report", model);
    }

    public async Task<IActionResult> CourseTopics(int? courseId)
    {
        var model = new ReportViewModel
        {
            Title = "Course topics",
            Filters = { await Courses(courseId) }
        };
        if (courseId is not null)
            await Run(model, "dbo.usp_GetCourseTopics", ("@CourseID", courseId.Value));
        return View("Report", model);
    }

    // Freeform report: questions with their choices
    public async Task<IActionResult> ExamQuestions(int? examId)
    {
        var model = new ExamReportViewModel { Exam = await Exams(examId) };
        if (examId is not null && await _db.Exams.AnyAsync(e => e.ExamId == examId))
        {
            var id = examId.Value;
            var rows = await _db.Database
                .SqlQuery<ExamQuestionRow>($"EXEC dbo.usp_GetExamQuestions @ExamID = {id}")
                .ToListAsync();
            model.Questions = rows.GroupBy(r => r.QuestionId).ToList();
        }
        return View(model);
    }

    public async Task<IActionResult> StudentAnswers(int? examId, int? studentId)
    {
        var model = new ReportViewModel
        {
            Title = "Student answers",
            Filters = { await Exams(examId), await Students(studentId) }
        };
        if (examId is not null && studentId is not null)
            await Run(model, "dbo.usp_GetStudentAnswers",
                ("@StudentID", studentId.Value), ("@ExamID", examId.Value));
        return View("Report", model);
    }

    // Runs a stored procedure and reads whatever columns it returns
    private async Task Run(ReportViewModel model, string procedure, params (string Name, int Value)[] parameters)
    {
        await _db.Database.OpenConnectionAsync();
        try
        {
            await using var command = _db.Database.GetDbConnection().CreateCommand();
            command.CommandText = procedure;
            command.CommandType = CommandType.StoredProcedure;
            foreach (var (name, value) in parameters)
            {
                var parameter = command.CreateParameter();
                parameter.ParameterName = name;
                parameter.Value = value;
                command.Parameters.Add(parameter);
            }

            await using var reader = await command.ExecuteReaderAsync();
            model.Columns = Enumerable.Range(0, reader.FieldCount).Select(reader.GetName).ToList();
            while (await reader.ReadAsync())
            {
                model.Rows.Add(Enumerable.Range(0, reader.FieldCount)
                    .Select(i => Format(reader.GetValue(i)))
                    .ToList());
            }
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            // Message from the procedure, for example "No attempt found"
            model.Error = ex.Message;
        }
        finally
        {
            await _db.Database.CloseConnectionAsync();
        }
    }

    private static string Format(object value) => value switch
    {
        DBNull => "",
        DateTime date => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? ""
    };

    private static ReportFilter Filter(
        string name, string label, IEnumerable<(int Id, string Text)> items, int? selected) =>
        new(name, label, items
            .Select(i => new SelectListItem($"{i.Id} - {i.Text}", i.Id.ToString(), i.Id == selected))
            .ToList());

    private async Task<ReportFilter> Tracks(int? selected)
    {
        var items = await _db.Tracks.OrderBy(t => t.TrackId)
            .Select(t => new { t.TrackId, t.TrackName }).ToListAsync();
        return Filter("trackId", "Track", items.Select(t => (t.TrackId, t.TrackName)), selected);
    }

    private async Task<ReportFilter> Students(int? selected)
    {
        var items = await _db.Students.OrderBy(s => s.StudentId)
            .Select(s => new { s.StudentId, s.FirstName, s.LastName }).ToListAsync();
        return Filter("studentId", "Student",
            items.Select(s => (s.StudentId, $"{s.FirstName} {s.LastName}")), selected);
    }

    private async Task<ReportFilter> Instructors(int? selected)
    {
        var items = await _db.Instructors.OrderBy(i => i.InstructorId)
            .Select(i => new { i.InstructorId, i.FirstName, i.LastName }).ToListAsync();
        return Filter("instructorId", "Instructor",
            items.Select(i => (i.InstructorId, $"{i.FirstName} {i.LastName}")), selected);
    }

    private async Task<ReportFilter> Courses(int? selected)
    {
        var items = await _db.Courses.OrderBy(c => c.CourseId)
            .Select(c => new { c.CourseId, c.CourseName }).ToListAsync();
        return Filter("courseId", "Course", items.Select(c => (c.CourseId, c.CourseName)), selected);
    }

    private async Task<ReportFilter> Exams(int? selected)
    {
        var items = await _db.Exams.OrderBy(e => e.ExamId)
            .Select(e => new { e.ExamId, e.ExamName }).ToListAsync();
        return Filter("examId", "Exam", items.Select(e => (e.ExamId, e.ExamName)), selected);
    }
}
