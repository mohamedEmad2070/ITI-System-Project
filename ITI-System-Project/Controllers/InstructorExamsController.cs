
using System.Security.Claims;
using ITI_System_Project.Data;
using ITI_System_Project.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ITI_System_Project.Controllers;

[Authorize(Roles = "Instructor")]
public class InstructorExamsController : Controller
{
    private readonly AppDbContext _db;

    public InstructorExamsController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var instructorId = await InstructorId();

        var exams = await _db.Exams
            .Where(e => e.InstructorId == instructorId)
            .OrderByDescending(e => e.ExamId)
            .Select(e => new InstructorExamItem(
                e.ExamId,
                e.ExamName,
                e.InstructorCourse.Course.CourseName,
                e.ExamDate,
                e.DurationMinutes,
                e.PassMarks,
                e.ExamQuestions.Count,
                e.ExamAttempts.Count))
            .ToListAsync();

        return View(exams);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new GenerateExamViewModel();

        await LoadCourses(model, await InstructorId());

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GenerateExamViewModel model)
    {
        var instructorId = await InstructorId();

        if (ModelState.IsValid)
        {
            try
            {
                var rows = await _db.Database
                    .SqlQuery<GeneratedExamRow>(
                        $"EXEC dbo.usp_GenerateExam @CourseID = {model.CourseId}, @InstructorID = {instructorId}, @ExamName = {model.ExamName}, @ExamDate = {model.ExamDate}, @DurationMinutes = {model.DurationMinutes}, @PassMarks = {model.PassMarks}, @MCQCount = {model.McqCount}, @TrueFalseCount = {model.TrueFalseCount}")
                    .ToListAsync();

                return RedirectToAction(
                    nameof(Details),
                    new { id = rows[0].ExamId });
            }
            catch (SqlException ex) when (ex.Number >= 50000)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await LoadCourses(model, instructorId);

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var instructorId = await InstructorId();

        var exam = await _db.Exams
            .Include(e => e.ExamQuestions)
            .Include(e => e.ExamAttempts)
            .FirstOrDefaultAsync(e =>
                e.ExamId == id &&
                e.InstructorId == instructorId);

        if (exam is null)
        {
            return NotFound();
        }

        // Do not delete exams that have student attempts.
        if (exam.ExamAttempts.Any())
        {
            TempData["Error"] =
                "This exam cannot be deleted because students have already attempted it.";

            return RedirectToAction(nameof(Index));
        }

        // Delete related questions first.
        _db.ExamQuestions.RemoveRange(exam.ExamQuestions);

        // Then delete the exam.
        _db.Exams.Remove(exam);

        await _db.SaveChangesAsync();

        TempData["Success"] = "Exam deleted successfully.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var instructorId = await InstructorId();

        var exam = await _db.Exams
            .FirstOrDefaultAsync(e =>
                e.ExamId == id &&
                e.InstructorId == instructorId);

        if (exam is null)
        {
            return NotFound();
        }

        var rows = await _db.Database
            .SqlQuery<ExamQuestionRow>(
                $"EXEC dbo.usp_GetExamQuestions @ExamID = {id}")
            .ToListAsync();

        var correct = await _db.Choices
            .Where(c =>
                c.IsCorrect &&
                c.Question.ExamQuestions.Any(q => q.ExamId == id))
            .Select(c => c.ChoiceId)
            .ToListAsync();

        return View(new ExamDetailsViewModel(
            exam.ExamName,
            rows.GroupBy(r => r.QuestionId).ToList(),
            correct.ToHashSet()));
    }

    private async Task<int> InstructorId()
    {
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        return await _db.Instructors
            .Where(i => i.UserId == userId)
            .Select(i => i.InstructorId)
            .SingleAsync();
    }

    private async Task LoadCourses(
        GenerateExamViewModel model,
        int instructorId)
    {
        var courses = await _db.InstructorCourses
            .Where(ic => ic.InstructorId == instructorId)
            .Select(ic => new
            {
                ic.CourseId,
                ic.Course.CourseName,
                Mcq = ic.Course.Questions.Count(
                    q => q.QuestionType == "MCQ"),
                TrueFalse = ic.Course.Questions.Count(
                    q => q.QuestionType == "TrueFalse")
            })
            .ToListAsync();

        model.Courses = courses
            .Select(c => new SelectListItem(
                $"{c.CourseName} (MCQ: {c.Mcq}, True/False: {c.TrueFalse})",
                c.CourseId.ToString()))
            .ToList();
    }
}
