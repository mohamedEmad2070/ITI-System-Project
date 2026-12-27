using System;
using System.Collections.Generic;

namespace ITI_System_Project.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public int UserId { get; set; }

    public string UserRole { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Gender { get; set; } = null!;

    public DateOnly BirthDate { get; set; }

    public int TrackId { get; set; }

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public DateOnly DateOfEnrollment { get; set; }

    public virtual ICollection<ExamAttempt> ExamAttempts { get; set; } = new List<ExamAttempt>();

    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

    public virtual Track Track { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
