
using System.Data;
using System.Data.Common;
using System.Security.Claims;
using ITI_System_Project.Data;
using ITI_System_Project.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ITI_System_Project.Controllers;

[Authorize(Roles = "Instructor")]
public class InstructorQuestionsController : Controller
{
    private readonly AppDbContext _db;
    private readonly ILogger<InstructorQuestionsController> _logger;

    public InstructorQuestionsController(
        AppDbContext db,
        ILogger<InstructorQuestionsController> logger)
    {
        _db = db;
        _logger = logger;
    }

    // Display Question Bank with Filters
    public async Task<IActionResult> Index(
        string? search,
        int? courseId,
        string? questionType,
        string? difficultyLevel)
    {
        var instructorId = await InstructorId();

        var courses = await _db.InstructorCourses
            .Where(ic => ic.InstructorId == instructorId)
            .Select(ic => new SelectListItem
            {
                Value = ic.CourseId.ToString(),
                Text = ic.Course.CourseName
            })
            .ToListAsync();

        ViewBag.Courses = courses;
        ViewBag.Search = search;
        ViewBag.CourseId = courseId;
        ViewBag.QuestionType = questionType;
        ViewBag.DifficultyLevel = difficultyLevel;

        var query = _db.Questions
            .Where(q => _db.InstructorCourses.Any(ic =>
                ic.InstructorId == instructorId &&
                ic.CourseId == q.CourseId))
            .Include(q => q.Course)
            .Include(q => q.Choices)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(q =>
                q.QuestionText.Contains(search));
        }

        if (courseId.HasValue)
        {
            query = query.Where(q =>
                q.CourseId == courseId.Value);
        }

        if (!string.IsNullOrWhiteSpace(questionType))
        {
            query = query.Where(q =>
                q.QuestionType == questionType);
        }

        if (!string.IsNullOrWhiteSpace(difficultyLevel))
        {
            query = query.Where(q =>
                q.DifficultyLevel == difficultyLevel);
        }

        var questions = await query
            .OrderBy(q => q.Course.CourseName)
            .ToListAsync();

        return View(questions);
    }

    // Display Create Question Form
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var instructorId = await InstructorId();

        var model = new InstructorQuestionViewModel();

        await LoadCourses(model, instructorId);

        return View(model);
    }

    // Save New Question Using Stored Procedure
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        InstructorQuestionViewModel model)
    {
        var instructorId = await InstructorId();

        var assignedCourse = await _db.InstructorCourses
            .AnyAsync(ic =>
                ic.InstructorId == instructorId &&
                ic.CourseId == model.CourseId);

        if (!assignedCourse)
        {
            ModelState.AddModelError(
                nameof(model.CourseId),
                "You are not assigned to this course.");
        }

        int expectedChoices = model.QuestionType switch
        {
            "MCQ" => 4,
            "TrueFalse" => 2,
            _ => 0
        };

        if (expectedChoices == 0)
        {
            ModelState.AddModelError(
                nameof(model.QuestionType),
                "Invalid question type.");
        }

        if (expectedChoices > 0 &&
            (model.Choices == null ||
             model.Choices.Count != expectedChoices ||
             model.Choices.Any(string.IsNullOrWhiteSpace)))
        {
            ModelState.AddModelError(
                nameof(model.Choices),
                $"Enter exactly {expectedChoices} choices.");
        }

        if (expectedChoices > 0 &&
            (!model.CorrectChoiceIndex.HasValue ||
             model.CorrectChoiceIndex.Value < 0 ||
             model.CorrectChoiceIndex.Value >= expectedChoices))
        {
            ModelState.AddModelError(
                nameof(model.CorrectChoiceIndex),
                "Choose a correct answer.");
        }

        if (!ModelState.IsValid)
        {
            await LoadCourses(model, instructorId);
            return View(model);
        }

        try
        {
            var connection = _db.Database.GetDbConnection();

            await _db.Database.OpenConnectionAsync();

            try
            {
                await using var command = connection.CreateCommand();

                command.CommandText =
                    "dbo.sp_Question_CreateWithChoices";

                command.CommandType =
                    CommandType.StoredProcedure;

                AddParameter(command, "@course_id",
                    DbType.Int32, model.CourseId);

                AddParameter(command, "@question_text",
                    DbType.String, model.QuestionText, -1);

                AddParameter(command, "@question_type",
                    DbType.AnsiString, model.QuestionType, 10);

                AddParameter(command, "@default_mark",
                    DbType.Decimal, model.DefaultMark);

                AddParameter(command, "@difficulty_level",
                    DbType.AnsiString, model.DifficultyLevel, 10);

                AddParameter(command, "@choice1",
                    DbType.String, model.Choices[0], 1000);

                AddParameter(command, "@choice2",
                    DbType.String, model.Choices[1], 1000);

                AddParameter(command, "@choice3",
                    DbType.String,
                    expectedChoices == 4
                        ? model.Choices[2]
                        : DBNull.Value,
                    1000);

                AddParameter(command, "@choice4",
                    DbType.String,
                    expectedChoices == 4
                        ? model.Choices[3]
                        : DBNull.Value,
                    1000);

                AddParameter(command, "@correct_choice_index",
                    DbType.Byte,
                    (byte)(model.CorrectChoiceIndex!.Value + 1));

                await command.ExecuteScalarAsync();
            }
            finally
            {
                await _db.Database.CloseConnectionAsync();
            }

            TempData["Success"] = "Question created successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error creating question for Instructor {InstructorId}, Course {CourseId}",
                instructorId,
                model.CourseId);

            ModelState.AddModelError(
                string.Empty,
                "Unable to create the question. Please try again.");

            await LoadCourses(model, instructorId);

            return View(model);
        }
    }

    // Delete Question Using Stored Procedure
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var instructorId = await InstructorId();

        var questionExists = await _db.Questions
            .AnyAsync(q =>
                q.QuestionId == id &&
                _db.InstructorCourses.Any(ic =>
                    ic.InstructorId == instructorId &&
                    ic.CourseId == q.CourseId));

        if (!questionExists)
        {
            TempData["Error"] = "Question not found.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            await _db.Database.ExecuteSqlInterpolatedAsync(
                $"EXEC dbo.sp_Question_Delete @question_id = {id}");

            TempData["Success"] = "Question deleted successfully.";
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error deleting Question {QuestionId} by Instructor {InstructorId}",
                id,
                instructorId);

            TempData["Error"] =
                "Unable to delete this question. It may be linked to an existing exam.";
        }

        return RedirectToAction(nameof(Index));
    }

    // Load Instructor's Assigned Courses
    private async Task LoadCourses(
        InstructorQuestionViewModel model,
        int instructorId)
    {
        model.Courses = await _db.InstructorCourses
            .Where(ic => ic.InstructorId == instructorId)
            .Select(ic => new SelectListItem
            {
                Value = ic.CourseId.ToString(),
                Text = ic.Course.CourseName
            })
            .ToListAsync();
    }

    // Get Current Instructor ID
    private async Task<int> InstructorId()
    {
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        return await _db.Instructors
            .Where(i => i.UserId == userId)
            .Select(i => i.InstructorId)
            .SingleAsync();
    }

    // Create SQL Parameters
    private static void AddParameter(
        DbCommand command,
        string name,
        DbType type,
        object value,
        int? size = null)
    {
        var parameter = command.CreateParameter();

        parameter.ParameterName = name;
        parameter.DbType = type;
        parameter.Value = value;

        if (size.HasValue)
            parameter.Size = size.Value;

        if (type == DbType.Decimal)
        {
            parameter.Precision = 9;
            parameter.Scale = 2;
        }

        command.Parameters.Add(parameter);
    }
}
