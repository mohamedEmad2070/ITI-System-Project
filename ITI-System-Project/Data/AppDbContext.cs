using System;
using System.Collections.Generic;
using ITI_System_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace ITI_System_Project.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }



    public virtual DbSet<Answer> Answers { get; set; }

    public virtual DbSet<Branch> Branches { get; set; }

    public virtual DbSet<Choice> Choices { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Exam> Exams { get; set; }

    public virtual DbSet<ExamAttempt> ExamAttempts { get; set; }

    public virtual DbSet<ExamQuestion> ExamQuestions { get; set; }

    public virtual DbSet<Instructor> Instructors { get; set; }

    public virtual DbSet<InstructorCourse> InstructorCourses { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentCourse> StudentCourses { get; set; }

    public virtual DbSet<Topic> Topics { get; set; }

    public virtual DbSet<Track> Tracks { get; set; }

    public virtual DbSet<TrackCourse> TrackCourses { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VAttemptResult> VAttemptResults { get; set; }

    public virtual DbSet<VExamTotal> VExamTotals { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:Default");


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Answer>(entity =>
        {
            entity.HasKey(e => new { e.AttemptId, e.QuestionId });

            entity.ToTable("Answer", tb => tb.HasTrigger("TR_Answer_ProtectSubmitted"));

            entity.Property(e => e.AttemptId).HasColumnName("attempt_id");
            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.ChoiceId).HasColumnName("choice_id");
            entity.Property(e => e.ExamId).HasColumnName("exam_id");
            entity.Property(e => e.Mark)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("mark");

            entity.HasOne(d => d.ExamAttempt).WithMany(p => p.Answers)
                .HasPrincipalKey(p => new { p.AttemptId, p.ExamId })
                .HasForeignKey(d => new { d.AttemptId, d.ExamId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Answer_Attempt");

            entity.HasOne(d => d.Choice).WithMany(p => p.Answers)
                .HasPrincipalKey(p => new { p.ChoiceId, p.QuestionId })
                .HasForeignKey(d => new { d.ChoiceId, d.QuestionId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Answer_Choice");

            entity.HasOne(d => d.ExamQuestion).WithMany(p => p.Answers)
                .HasForeignKey(d => new { d.ExamId, d.QuestionId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Answer_ExamQuestion");
        });

        modelBuilder.Entity<Branch>(entity =>
        {
            entity.ToTable("Branch");

            entity.Property(e => e.BranchId).HasColumnName("branch_id");
            entity.Property(e => e.Address)
                .HasMaxLength(300)
                .HasColumnName("address");
            entity.Property(e => e.BranchName)
                .HasMaxLength(150)
                .HasColumnName("branch_name");
            entity.Property(e => e.City)
                .HasMaxLength(100)
                .HasColumnName("city");
            entity.Property(e => e.Phone)
                .HasMaxLength(40)
                .HasColumnName("phone");
        });

        modelBuilder.Entity<Choice>(entity =>
        {
            entity.ToTable("Choice");

            entity.HasIndex(e => new { e.ChoiceId, e.QuestionId }, "UQ_Choice_Question").IsUnique();

            entity.Property(e => e.ChoiceId).HasColumnName("choice_id");
            entity.Property(e => e.ChoiceText)
                .HasMaxLength(1000)
                .HasColumnName("choice_text");
            entity.Property(e => e.IsCorrect).HasColumnName("is_correct");
            entity.Property(e => e.QuestionId).HasColumnName("question_id");

            entity.HasOne(d => d.Question).WithMany(p => p.Choices)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Choice_Question");
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable("Course");

            entity.Property(e => e.CourseId).HasColumnName("course_id");
            entity.Property(e => e.CourseName)
                .HasMaxLength(200)
                .HasColumnName("course_name");
            entity.Property(e => e.Description)
                .HasMaxLength(1000)
                .HasColumnName("description");
            entity.Property(e => e.Hours)
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("hours");
        });

        modelBuilder.Entity<Exam>(entity =>
        {
            entity.ToTable("Exam");

            entity.HasIndex(e => new { e.ExamId, e.CourseId }, "UQ_Exam_Course").IsUnique();

            entity.Property(e => e.ExamId).HasColumnName("exam_id");
            entity.Property(e => e.CourseId).HasColumnName("course_id");
            entity.Property(e => e.DurationMinutes).HasColumnName("duration_minutes");
            entity.Property(e => e.ExamDate).HasColumnName("exam_date");
            entity.Property(e => e.ExamName)
                .HasMaxLength(200)
                .HasColumnName("exam_name");
            entity.Property(e => e.InstructorId).HasColumnName("instructor_id");
            entity.Property(e => e.PassMarks)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("pass_marks");

            entity.HasOne(d => d.InstructorCourse).WithMany(p => p.Exams)
                .HasForeignKey(d => new { d.InstructorId, d.CourseId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Exam_Teaching");
        });

        modelBuilder.Entity<ExamAttempt>(entity =>
        {
            entity.HasKey(e => e.AttemptId);

            entity.ToTable("ExamAttempt", tb =>
                {
                    tb.HasTrigger("TR_Attempt_ProtectSubmitted");
                    tb.HasTrigger("TR_Attempt_ValidateExam");
                });

            entity.HasIndex(e => new { e.AttemptId, e.ExamId }, "UQ_Attempt_Exam").IsUnique();

            entity.HasIndex(e => new { e.StudentId, e.ExamId }, "UQ_Attempt_StudentExam").IsUnique();

            entity.Property(e => e.AttemptId).HasColumnName("attempt_id");
            entity.Property(e => e.AttemptStatus)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasDefaultValue("InProgress", "DF_Attempt_Status")
                .HasColumnName("attempt_status");
            entity.Property(e => e.ExamId).HasColumnName("exam_id");
            entity.Property(e => e.StartTime)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Attempt_Start")
                .HasColumnName("start_time");
            entity.Property(e => e.StudentId).HasColumnName("student_id");
            entity.Property(e => e.SubmitTime)
                .HasPrecision(0)
                .HasColumnName("submit_time");

            entity.HasOne(d => d.Exam).WithMany(p => p.ExamAttempts)
                .HasForeignKey(d => d.ExamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Attempt_Exam");

            entity.HasOne(d => d.Student).WithMany(p => p.ExamAttempts)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Attempt_Student");
        });

        modelBuilder.Entity<ExamQuestion>(entity =>
        {
            entity.HasKey(e => new { e.ExamId, e.QuestionId });

            entity.ToTable("ExamQuestion");

            entity.Property(e => e.ExamId).HasColumnName("exam_id");
            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.CourseId).HasColumnName("course_id");
            entity.Property(e => e.QuestionMark)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("question_mark");

            entity.HasOne(d => d.Exam).WithMany(p => p.ExamQuestions)
                .HasPrincipalKey(p => new { p.ExamId, p.CourseId })
                .HasForeignKey(d => new { d.ExamId, d.CourseId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ExamQuestion_Exam");

            entity.HasOne(d => d.Question).WithMany(p => p.ExamQuestions)
                .HasPrincipalKey(p => new { p.QuestionId, p.CourseId })
                .HasForeignKey(d => new { d.QuestionId, d.CourseId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ExamQuestion_Question");
        });

        modelBuilder.Entity<Instructor>(entity =>
        {
            entity.ToTable("Instructor");

            entity.HasIndex(e => e.UserId, "UQ_Instructor_User").IsUnique();

            entity.Property(e => e.InstructorId).HasColumnName("instructor_id");
            entity.Property(e => e.BranchId).HasColumnName("branch_id");
            entity.Property(e => e.Email)
                .HasMaxLength(254)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .HasColumnName("first_name");
            entity.Property(e => e.LastName)
                .HasMaxLength(150)
                .HasColumnName("last_name");
            entity.Property(e => e.Phone)
                .HasMaxLength(40)
                .HasColumnName("phone");
            entity.Property(e => e.Specialization)
                .HasMaxLength(200)
                .HasColumnName("specialization");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.UserRole)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasDefaultValue("Instructor", "DF_Instructor_Role")
                .HasColumnName("user_role");

            entity.HasOne(d => d.Branch).WithMany(p => p.Instructors)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Instructor_Branch");

            entity.HasOne(d => d.User).WithMany(p => p.Instructors)
                .HasPrincipalKey(p => new { p.UserId, p.Role })
                .HasForeignKey(d => new { d.UserId, d.UserRole })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Instructor_User");
        });

        modelBuilder.Entity<InstructorCourse>(entity =>
        {
            entity.HasKey(e => new { e.InstructorId, e.CourseId });

            entity.ToTable("InstructorCourse");

            entity.Property(e => e.InstructorId).HasColumnName("instructor_id");
            entity.Property(e => e.CourseId).HasColumnName("course_id");

            entity.HasOne(d => d.Course).WithMany(p => p.InstructorCourses)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InstructorCourse_Course");

            entity.HasOne(d => d.Instructor).WithMany(p => p.InstructorCourses)
                .HasForeignKey(d => d.InstructorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InstructorCourse_Instructor");
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.ToTable("Question");

            entity.HasIndex(e => new { e.QuestionId, e.CourseId }, "UQ_Question_Course").IsUnique();

            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.CourseId).HasColumnName("course_id");
            entity.Property(e => e.DefaultMark)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("default_mark");
            entity.Property(e => e.DifficultyLevel)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("difficulty_level");
            entity.Property(e => e.QuestionText).HasColumnName("question_text");
            entity.Property(e => e.QuestionType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("question_type");

            entity.HasOne(d => d.Course).WithMany(p => p.Questions)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Question_Course");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Student");

            entity.HasIndex(e => new { e.StudentId, e.TrackId }, "UQ_Student_Track").IsUnique();

            entity.HasIndex(e => e.UserId, "UQ_Student_User").IsUnique();

            entity.Property(e => e.StudentId).HasColumnName("student_id");
            entity.Property(e => e.BirthDate).HasColumnName("birth_date");
            entity.Property(e => e.DateOfEnrollment).HasColumnName("date_of_enrollment");
            entity.Property(e => e.Email)
                .HasMaxLength(254)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .HasColumnName("first_name");
            entity.Property(e => e.Gender)
                .HasMaxLength(30)
                .HasColumnName("gender");
            entity.Property(e => e.LastName)
                .HasMaxLength(150)
                .HasColumnName("last_name");
            entity.Property(e => e.Phone)
                .HasMaxLength(40)
                .HasColumnName("phone");
            entity.Property(e => e.TrackId).HasColumnName("track_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.UserRole)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasDefaultValue("Student", "DF_Student_Role")
                .HasColumnName("user_role");

            entity.HasOne(d => d.Track).WithMany(p => p.Students)
                .HasForeignKey(d => d.TrackId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Student_Track");

            entity.HasOne(d => d.User).WithMany(p => p.Students)
                .HasPrincipalKey(p => new { p.UserId, p.Role })
                .HasForeignKey(d => new { d.UserId, d.UserRole })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Student_User");
        });

        modelBuilder.Entity<StudentCourse>(entity =>
        {
            entity.HasKey(e => new { e.StudentId, e.CourseId });

            entity.ToTable("StudentCourse");

            entity.Property(e => e.StudentId).HasColumnName("student_id");
            entity.Property(e => e.CourseId).HasColumnName("course_id");
            entity.Property(e => e.TrackId).HasColumnName("track_id");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentCourses)
                .HasPrincipalKey(p => new { p.StudentId, p.TrackId })
                .HasForeignKey(d => new { d.StudentId, d.TrackId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentCourse_StudentTrack");

            entity.HasOne(d => d.TrackCourse).WithMany(p => p.StudentCourses)
                .HasForeignKey(d => new { d.TrackId, d.CourseId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentCourse_TrackCourse");
        });

        modelBuilder.Entity<Topic>(entity =>
        {
            entity.ToTable("Topic");

            entity.Property(e => e.TopicId).HasColumnName("topic_id");
            entity.Property(e => e.CourseId).HasColumnName("course_id");
            entity.Property(e => e.TopicDesc)
                .HasMaxLength(1000)
                .HasColumnName("topic_desc");
            entity.Property(e => e.TopicName)
                .HasMaxLength(200)
                .HasColumnName("topic_name");

            entity.HasOne(d => d.Course).WithMany(p => p.Topics)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Topic_Course");
        });

        modelBuilder.Entity<Track>(entity =>
        {
            entity.ToTable("Track");

            entity.Property(e => e.TrackId).HasColumnName("track_id");
            entity.Property(e => e.BranchId).HasColumnName("branch_id");
            entity.Property(e => e.Description)
                .HasMaxLength(1000)
                .HasColumnName("description");
            entity.Property(e => e.DurationMonths).HasColumnName("duration_months");
            entity.Property(e => e.TrackName)
                .HasMaxLength(250)
                .HasColumnName("track_name");

            entity.HasOne(d => d.Branch).WithMany(p => p.Tracks)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Track_Branch");
        });

        modelBuilder.Entity<TrackCourse>(entity =>
        {
            entity.HasKey(e => new { e.TrackId, e.CourseId });

            entity.ToTable("TrackCourse");

            entity.Property(e => e.TrackId).HasColumnName("track_id");
            entity.Property(e => e.CourseId).HasColumnName("course_id");

            entity.HasOne(d => d.Course).WithMany(p => p.TrackCourses)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TrackCourse_Course");

            entity.HasOne(d => d.Track).WithMany(p => p.TrackCourses)
                .HasForeignKey(d => d.TrackId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TrackCourse_Track");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");

            entity.HasIndex(e => new { e.UserId, e.Role }, "UQ_User_IdRole").IsUnique();

            entity.HasIndex(e => e.UserName, "UQ_User_Name").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(512)
                .HasColumnName("password_hash");
            entity.Property(e => e.Role)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("role");
            entity.Property(e => e.UserName)
                .HasMaxLength(100)
                .HasColumnName("user_name");
        });

        modelBuilder.Entity<VAttemptResult>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vAttemptResults");

            entity.Property(e => e.AttemptId).HasColumnName("attempt_id");
            entity.Property(e => e.ExamId).HasColumnName("exam_id");
            entity.Property(e => e.Result)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("result");
            entity.Property(e => e.StudentId).HasColumnName("student_id");
            entity.Property(e => e.TotalGrade)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("total_grade");
        });

        modelBuilder.Entity<VExamTotal>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vExamTotals");

            entity.Property(e => e.ExamId).HasColumnName("exam_id");
            entity.Property(e => e.TotalMarks)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("total_marks");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
