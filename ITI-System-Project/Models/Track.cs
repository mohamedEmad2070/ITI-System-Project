using System;
using System.Collections.Generic;

namespace ITI_System_Project.Models;

public partial class Track
{
    public int TrackId { get; set; }

    public int BranchId { get; set; }

    public string TrackName { get; set; } = null!;

    public string? Description { get; set; }

    public int? DurationMonths { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    public virtual ICollection<TrackCourse> TrackCourses { get; set; } = new List<TrackCourse>();
}
