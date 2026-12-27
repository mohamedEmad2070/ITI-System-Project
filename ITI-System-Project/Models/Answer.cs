using System;
using System.Collections.Generic;

namespace ITI_System_Project.Models;

public partial class Answer
{
    public int AttemptId { get; set; }

    public int QuestionId { get; set; }

    public int ExamId { get; set; }

    public int ChoiceId { get; set; }

    public decimal Mark { get; set; }

    public virtual Choice Choice { get; set; } = null!;

    public virtual ExamAttempt ExamAttempt { get; set; } = null!;

    public virtual ExamQuestion ExamQuestion { get; set; } = null!;
}
