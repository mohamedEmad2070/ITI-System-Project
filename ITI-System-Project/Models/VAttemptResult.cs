using System;
using System.Collections.Generic;

namespace ITI_System_Project.Models;

public partial class VAttemptResult
{
    public int AttemptId { get; set; }

    public int StudentId { get; set; }

    public int ExamId { get; set; }

    public decimal? TotalGrade { get; set; }

    public string? Result { get; set; }
}
