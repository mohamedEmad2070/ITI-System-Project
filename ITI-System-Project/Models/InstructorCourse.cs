using System;
using System.Collections.Generic;

namespace ITI_System_Project.Models;

public partial class InstructorCourse
{
    public int InstructorId { get; set; }

    public int CourseId { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();

    public virtual Instructor Instructor { get; set; } = null!;
}
