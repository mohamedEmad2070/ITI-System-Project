using System.ComponentModel.DataAnnotations.Schema;

namespace ITI_System_Project.Models;

// Row returned by dbo.usp_GetAvailableExams
public class AvailableExamRow
{
    [Column("exam_id")] public int ExamId { get; set; }
    [Column("exam_name")] public string ExamName { get; set; } = "";
    [Column("course_name")] public string CourseName { get; set; } = "";
    [Column("exam_date")] public DateOnly ExamDate { get; set; }
    [Column("duration_minutes")] public int DurationMinutes { get; set; }
    [Column("pass_marks")] public decimal PassMarks { get; set; }
}

// Row returned by dbo.usp_InsertExamAttempt
public class NewAttemptRow
{
    [Column("attempt_id")] public int AttemptId { get; set; }
}

public record OpenAttempt(int AttemptId, string ExamName, string CourseName, DateTime EndsAt);

public record StudentExamsViewModel(
    List<OpenAttempt> InProgress,
    List<AvailableExamRow> Available);
