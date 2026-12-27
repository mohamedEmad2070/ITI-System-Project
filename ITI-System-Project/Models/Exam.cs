using System;
using System.Collections.Generic;

namespace ITI_System_Project.Models;

public partial class Exam
{
    public int ExamId { get; set; }

    public int CourseId { get; set; }

    public int InstructorId { get; set; }

    public string ExamName { get; set; } = null!;

    public DateOnly ExamDate { get; set; }

    public int DurationMinutes { get; set; }

    public decimal PassMarks { get; set; }

    public virtual ICollection<ExamAttempt> ExamAttempts { get; set; } = new List<ExamAttempt>();

    public virtual ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();

    public virtual InstructorCourse InstructorCourse { get; set; } = null!;
}
