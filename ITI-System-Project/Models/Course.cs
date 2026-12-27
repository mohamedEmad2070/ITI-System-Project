using System;
using System.Collections.Generic;

namespace ITI_System_Project.Models;

public partial class Course
{
    public int CourseId { get; set; }

    public string CourseName { get; set; } = null!;

    public decimal Hours { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<InstructorCourse> InstructorCourses { get; set; } = new List<InstructorCourse>();

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    public virtual ICollection<Topic> Topics { get; set; } = new List<Topic>();

    public virtual ICollection<TrackCourse> TrackCourses { get; set; } = new List<TrackCourse>();
}
