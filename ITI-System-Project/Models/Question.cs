using System;
using System.Collections.Generic;

namespace ITI_System_Project.Models;

public partial class Question
{
    public int QuestionId { get; set; }

    public int CourseId { get; set; }

    public string QuestionText { get; set; } = null!;

    public string QuestionType { get; set; } = null!;

    public decimal DefaultMark { get; set; }

    public string DifficultyLevel { get; set; } = null!;

    public virtual ICollection<Choice> Choices { get; set; } = new List<Choice>();

    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();
}
