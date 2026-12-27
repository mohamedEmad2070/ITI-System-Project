using System;
using System.Collections.Generic;

namespace ITI_System_Project.Models;

public partial class Instructor
{
    public int InstructorId { get; set; }

    public int UserId { get; set; }

    public string UserRole { get; set; } = null!;

    public int BranchId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Specialization { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual ICollection<InstructorCourse> InstructorCourses { get; set; } = new List<InstructorCourse>();

    public virtual User User { get; set; } = null!;
}
