using System.Security.Claims;
using ITI_System_Project.Data;
using ITI_System_Project.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ITI_System_Project.Controllers;

[Authorize(Roles = "Student")]
public class StudentExamsController : Controller
{
    private readonly AppDbContext _db;

    public StudentExamsController(AppDbContext db) => _db = db;

    // Always taken from the login cookie, never from the request
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index()
    {
        var userId = UserId;

        var available = await _db.Database
            .SqlQuery<AvailableExamRow>($"EXEC dbo.usp_GetAvailableExams @UserID = {userId}")
            .ToListAsync();

        var open = await OpenAttempts().ToListAsync();

        return View(new StudentExamsViewModel(
            open.Select(ToOpenAttempt).ToList(),
            available));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Start(int examId)
    {
        var userId = UserId;

        // Already started: continue the same attempt
        var existing = await OpenAttempts().FirstOrDefaultAsync(a => a.ExamId == examId);
        if (existing is not null)
            return RedirectToAction(nameof(Take), new { id = existing.AttemptId });

        try
        {
            var rows = await _db.Database
                .SqlQuery<NewAttemptRow>(
                    $"EXEC dbo.usp_InsertExamAttempt @UserID = {userId}, @ExamID = {examId}")
                .ToListAsync();

            return RedirectToAction(nameof(Take), new { id = rows[0].AttemptId });
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            // Business rule message from the procedure or trigger
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            // Double click: the attempt was created by the first request
            return RedirectToAction(nameof(Index));
        }
    }

    public async Task<IActionResult> Take(int id)
    {
        // OpenAttempts() is limited to this student, so another id returns 404
        var attempt = await OpenAttempts().FirstOrDefaultAsync(a => a.AttemptId == id);
        if (attempt is null)
            return NotFound();

        return View(ToOpenAttempt(attempt));
    }

    private IQueryable<AttemptData> OpenAttempts()
    {
        var userId = UserId;
        return _db.ExamAttempts
            .Where(a => a.Student.UserId == userId && a.AttemptStatus == "InProgress")
            .Select(a => new AttemptData
            {
                AttemptId = a.AttemptId,
                ExamId = a.ExamId,
                ExamName = a.Exam.ExamName,
                CourseName = a.Exam.InstructorCourse.Course.CourseName,
                StartTime = a.StartTime,
                DurationMinutes = a.Exam.DurationMinutes
            });
    }

    private static OpenAttempt ToOpenAttempt(AttemptData a) =>
        new(a.AttemptId, a.ExamName, a.CourseName, a.StartTime.AddMinutes(a.DurationMinutes));

    private class AttemptData
    {
        public int AttemptId { get; set; }
        public int ExamId { get; set; }
        public string ExamName { get; set; } = "";
        public string CourseName { get; set; } = "";
        public DateTime StartTime { get; set; }
        public int DurationMinutes { get; set; }
    }
}
