using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ITI_System_Project.Models;

public record InstructorExamItem(
    int ExamId, string ExamName, string CourseName, DateOnly ExamDate,
    int DurationMinutes, decimal PassMarks, int Questions, int Attempts);

public class GenerateExamViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a course.")]
    [Display(Name = "Course")]
    public int CourseId { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Exam name")]
    public string ExamName { get; set; } = "";

    [Display(Name = "Exam date")]
    public DateOnly ExamDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Range(1, 600)]
    [Display(Name = "Duration (minutes)")]
    public int DurationMinutes { get; set; } = 30;

    [Range(0, 10000)]
    [Display(Name = "Pass mark")]
    public decimal PassMarks { get; set; } = 4;

    [Range(0, 100)]
    [Display(Name = "MCQ questions")]
    public int McqCount { get; set; } = 3;

    [Range(0, 100)]
    [Display(Name = "True/False questions")]
    public int TrueFalseCount { get; set; } = 2;

    public List<SelectListItem> Courses { get; set; } = new();
}

// Row returned by dbo.usp_GenerateExam
public class GeneratedExamRow
{
    [Column("exam_id")] public int ExamId { get; set; }
}

public record ExamDetailsViewModel(
    string ExamName, List<IGrouping<int, ExamQuestionRow>> Questions, HashSet<int> CorrectChoiceIds);
