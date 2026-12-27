using System;
using System.Collections.Generic;

namespace ITI_System_Project.Models;

public partial class ExamAttempt
{
    public int AttemptId { get; set; }

    public int StudentId { get; set; }

    public int ExamId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime? SubmitTime { get; set; }

    public string AttemptStatus { get; set; } = null!;

    public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();

    public virtual Exam Exam { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
