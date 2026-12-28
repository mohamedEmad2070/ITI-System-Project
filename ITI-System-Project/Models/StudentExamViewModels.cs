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

// A submitted attempt listed under "Results"
public record PastAttempt(
    int AttemptId, string ExamName, string CourseName, DateTime? SubmitTime,
    decimal Grade, decimal Total, string Result,
    DateOnly ExamDate, int DurationMinutes)
{
    // After the exam day, plus the duration for anyone who started just before midnight.
    // The extra minute covers the automatic submit.
    public static DateTime OpensAt(DateOnly examDate, int durationMinutes) =>
        examDate.ToDateTime(TimeOnly.MinValue).AddDays(1).AddMinutes(durationMinutes + 1);

    public DateTime ReviewOpensAt => OpensAt(ExamDate, DurationMinutes);
}

public record ExamReviewViewModel(
    string ExamName, List<IGrouping<int, ExamQuestionRow>> Questions,
    HashSet<int> CorrectChoiceIds, Dictionary<int, int> Selected);

public record StudentExamsViewModel(
    List<OpenAttempt> InProgress,
    List<AvailableExamRow> Available,
    List<PastAttempt> Past,
    DateTime Now);

// Row returned by dbo.usp_GetExamQuestions (one row per choice)
public class ExamQuestionRow
{
    [Column("question_id")] public int QuestionId { get; set; }
    [Column("question_text")] public string QuestionText { get; set; } = "";
    [Column("question_type")] public string QuestionType { get; set; } = "";
    [Column("question_mark")] public decimal Mark { get; set; }
    [Column("choice_id")] public int ChoiceId { get; set; }
    [Column("choice_text")] public string ChoiceText { get; set; } = "";
}

public record ChoiceItem(int ChoiceId, string Text);

public record QuestionItem(
    int QuestionId, string Text, decimal Mark, int? SelectedChoiceId, List<ChoiceItem> Choices);

public record TakeExamViewModel(
    int AttemptId, string ExamName, string CourseName, int SecondsLeft, List<QuestionItem> Questions);

public record ExamResultViewModel(
    string ExamName, decimal Grade, decimal Total, decimal PassMarks, string Result);
