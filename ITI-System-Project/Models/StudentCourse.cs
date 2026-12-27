using System;
using System.Collections.Generic;

namespace ITI_System_Project.Models;

public partial class StudentCourse
{
    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public int TrackId { get; set; }

    public virtual Student Student { get; set; } = null!;

    public virtual TrackCourse TrackCourse { get; set; } = null!;
}
