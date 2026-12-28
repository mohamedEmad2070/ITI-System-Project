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

        // Submitted attempts of this student only, newest first
        var past = await (
            from a in _db.ExamAttempts
            join r in _db.VAttemptResults on a.AttemptId equals r.AttemptId
            join t in _db.VExamTotals on a.ExamId equals t.ExamId
            where a.Student.UserId == userId && a.AttemptStatus == "Submitted"
            orderby a.SubmitTime descending
            select new PastAttempt(
                a.AttemptId, a.Exam.ExamName, a.Exam.InstructorCourse.Course.CourseName,
                a.SubmitTime, r.TotalGrade ?? 0, t.TotalMarks ?? 0, r.Result!,
                a.Exam.ExamDate, a.Exam.DurationMinutes))
            .ToListAsync();

        return View(new StudentExamsViewModel(
            open.Select(ToOpenAttempt).ToList(),
            available,
            past,
            await DatabaseNow()));
    }

    // Correct answers are shown only after the exam is closed for everyone
    public async Task<IActionResult> Review(int id)
    {
        var userId = UserId;
        var attempt = await _db.ExamAttempts
            .Where(a => a.AttemptId == id
                        && a.Student.UserId == userId
                        && a.AttemptStatus == "Submitted")
            .Select(a => new { a.ExamId, a.Exam.ExamName, a.Exam.ExamDate, a.Exam.DurationMinutes })
            .FirstOrDefaultAsync();
        if (attempt is null)
            return NotFound();

        // Checked here too, so typing the address does not work early
        if (await DatabaseNow() < PastAttempt.OpensAt(attempt.ExamDate, attempt.DurationMinutes))
        {
            TempData["Error"] = "You can review your answers after the exam closes for everyone.";
            return RedirectToAction(nameof(Index));
        }

        var examId = attempt.ExamId;
        var rows = await _db.Database
            .SqlQuery<ExamQuestionRow>($"EXEC dbo.usp_GetExamQuestions @ExamID = {examId}")
            .ToListAsync();

        var correct = await _db.Choices
            .Where(c => c.IsCorrect && c.Question.ExamQuestions.Any(q => q.ExamId == examId))
            .Select(c => c.ChoiceId)
            .ToListAsync();

        var selected = await _db.Answers
            .Where(a => a.AttemptId == id)
            .ToDictionaryAsync(a => a.QuestionId, a => a.ChoiceId);

        return View(new ExamReviewViewModel(
            attempt.ExamName, rows.GroupBy(r => r.QuestionId).ToList(),
            correct.ToHashSet(), selected));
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

    // Extra seconds for the automatic submit to reach the server
    private const int GraceSeconds = 30;

    public async Task<IActionResult> Take(int id)
    {
        // OpenAttempts() is limited to this student
        var attempt = await OpenAttempts().FirstOrDefaultAsync(a => a.AttemptId == id);
        if (attempt is null)
            return RedirectToAction(nameof(Result), new { id });

        var secondsLeft = await SecondsLeft(attempt);
        if (secondsLeft <= 0)
        {
            await SubmitAndGrade(id);
            return RedirectToAction(nameof(Result), new { id });
        }

        var examId = attempt.ExamId;
        var rows = await _db.Database
            .SqlQuery<ExamQuestionRow>($"EXEC dbo.usp_GetExamQuestions @ExamID = {examId}")
            .ToListAsync();

        var saved = await _db.Answers
            .Where(a => a.AttemptId == id)
            .ToDictionaryAsync(a => a.QuestionId, a => a.ChoiceId);

        // Same seed, same order after a refresh
        var random = new Random(id);
        var questions = rows
            .GroupBy(r => r.QuestionId)
            .Select(g =>
            {
                var first = g.First();
                var choices = g.Select(r => new ChoiceItem(r.ChoiceId, r.ChoiceText)).ToList();
                if (first.QuestionType == "MCQ")
                    choices = choices.OrderBy(_ => random.Next()).ToList();

                return new QuestionItem(
                    g.Key, first.QuestionText, first.Mark,
                    saved.TryGetValue(g.Key, out var choiceId) ? choiceId : null,
                    choices);
            })
            .ToList();

        return View(new TakeExamViewModel(
            id, attempt.ExamName, attempt.CourseName, secondsLeft, questions));
    }

    // Called by the page each time the student picks a choice
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveAnswer(int id, int questionId, int choiceId)
    {
        var attempt = await OpenAttempts().FirstOrDefaultAsync(a => a.AttemptId == id);
        if (attempt is null || await SecondsLeft(attempt) < -GraceSeconds)
            return Conflict();

        try
        {
            await Save(id, attempt.ExamId, questionId, choiceId);
            return Ok();
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            return BadRequest();
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Finish(int id, Dictionary<int, int> answers)
    {
        var attempt = await OpenAttempts().FirstOrDefaultAsync(a => a.AttemptId == id);
        if (attempt is null)
            return RedirectToAction(nameof(Result), new { id });

        // Late answers are ignored, but the attempt is still submitted
        if (await SecondsLeft(attempt) >= -GraceSeconds)
        {
            foreach (var (questionId, choiceId) in answers)
                await Save(id, attempt.ExamId, questionId, choiceId);
        }

        await SubmitAndGrade(id);
        return RedirectToAction(nameof(Result), new { id });
    }

    public async Task<IActionResult> Result(int id)
    {
        var userId = UserId;
        var result = await (
            from a in _db.ExamAttempts
            join r in _db.VAttemptResults on a.AttemptId equals r.AttemptId
            join t in _db.VExamTotals on a.ExamId equals t.ExamId
            where a.AttemptId == id
                  && a.Student.UserId == userId
                  && a.AttemptStatus == "Submitted"
            select new ExamResultViewModel(
                a.Exam.ExamName, r.TotalGrade ?? 0, t.TotalMarks ?? 0, a.Exam.PassMarks, r.Result!))
            .FirstOrDefaultAsync();

        return result is null ? NotFound() : View(result);
    }

    // The database clock is used because start_time comes from it
    private async Task<DateTime> DatabaseNow()
    {
        var now = await _db.Database
            .SqlQuery<DateTime>($"SELECT SYSDATETIME() AS Value")
            .ToListAsync();
        return now[0];
    }

    private async Task<int> SecondsLeft(AttemptData attempt)
    {
        var endsAt = attempt.StartTime.AddMinutes(attempt.DurationMinutes);
        return (int)(endsAt - await DatabaseNow()).TotalSeconds;
    }

    private async Task Save(int attemptId, int examId, int questionId, int choiceId)
    {
        var exists = await _db.Answers
            .AnyAsync(a => a.AttemptId == attemptId && a.QuestionId == questionId);

        if (!exists)
        {
            try
            {
                await _db.Database.ExecuteSqlAsync(
                    $"EXEC dbo.usp_InsertAnswer @attempt_id = {attemptId}, @question_id = {questionId}, @exam_id = {examId}, @choice_id = {choiceId}");
                return;
            }
            catch (SqlException ex) when (ex.Number is 50023 or 2627)
            {
                // Another request inserted it first, so update it
            }
        }

        await _db.Database.ExecuteSqlAsync(
            $"EXEC dbo.usp_UpdateAnswer @attempt_id = {attemptId}, @question_id = {questionId}, @choice_id = {choiceId}");
    }

    // Both succeed or neither: no submitted attempt is left ungraded
    private async Task SubmitAndGrade(int attemptId)
    {
        try
        {
            await using var transaction = await _db.Database.BeginTransactionAsync();
            await _db.Database.ExecuteSqlAsync(
                $"EXEC dbo.usp_SubmitExamAttempt @AttemptID = {attemptId}");
            await _db.Database.ExecuteSqlAsync(
                $"EXEC dbo.usp_GradeExam @AttemptID = {attemptId}");
            await transaction.CommitAsync();
        }
        catch (SqlException ex) when (ex.Number == 50011)
        {
            // Already submitted by another request
        }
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