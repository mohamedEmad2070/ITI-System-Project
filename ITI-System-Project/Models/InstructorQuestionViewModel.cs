
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ITI_System_Project.Models;

public class InstructorQuestionViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a course.")]
    public int CourseId { get; set; }

    [Required]
    public string QuestionText { get; set; } = "";

    [Required]
    public string QuestionType { get; set; } = "MCQ";

    [Required]
    public string DifficultyLevel { get; set; } = "Easy";

    [Range(0.01, 10000)]
    public decimal DefaultMark { get; set; } = 1;

    public List<string> Choices { get; set; } =
        new() { "", "", "", "" };

    public int? CorrectChoiceIndex { get; set; }

    public List<SelectListItem> Courses { get; set; } = new();
}
