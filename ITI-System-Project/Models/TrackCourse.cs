using System;
using System.Collections.Generic;

namespace ITI_System_Project.Models;

public partial class TrackCourse
{
    public int TrackId { get; set; }

    public int CourseId { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

    public virtual Track Track { get; set; } = null!;

}
