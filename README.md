# ITI System
## Project Documentation

> **Project:** ITI System – Training and Examination Management System  
> **Database:** `ITISystem`  
> **Primary database platform:** Microsoft SQL Server  
> **Application:** C# / ASP.NET Core MVC  
> **Reporting:** SQL Server Reporting Services (SSRS) / Report Builder  
> **Documentation status:** Prepared from the project details and database behavior confirmed during development. Items that depend on the final solution configuration are marked for verification.

---

## 1. Project Overview

ITI System is a training and examination management application designed to support the main activities of a training institute. It organizes branches, tracks, courses, students, instructors, examinations, student attempts, and answers in a relational database.

The system supports:
- Organizing training tracks and the courses assigned to each track.
- Managing students and their course registrations.
- Assigning instructors to courses.
- Creating examinations from a course question bank.
- Publishing shared examinations to students enrolled in the relevant track courses.
- Recording student attempts and answers.
- Submitting and grading examinations.
- Producing operational and academic reports.

The database is named **`ITISystem`**. SQL scripts for this project should target that database.

## Team Members

- Yasmin Sofian Abdelshakour Tawfik
- Kerolos Osama Fawzy Fahim
- Mohamed Emad Ali Omar
- Basmalla Mohamed Salah Eldin Ahmed
- Salma Nabil Rabea Mohmmed

## 2. Main Technologies

| Area | Technology |
|---|---|
| Programming language | C# |
| Application framework | ASP.NET Core MVC |
| Database | Microsoft SQL Server |
| Data access | Entity Framework Core (verify the final configured version/provider) |
| Database administration | SQL Server Management Studio (SSMS) |
| Reports | SSRS / Report Builder (`.rdl`) |
| Source control | Git and GitHub |

> Confirm the exact .NET target framework, EF Core package version, authentication setup, and report-server deployment URL from the final solution before publishing this document.

## 3. Main System Modules

### 3.1 Training Structure
- **Branch:** represents an institute branch.
- **Track:** represents a training program.
- **Course:** represents a subject taught in the institute.
- **TrackCourse:** maps courses to tracks.

A course may be shared by more than one track. Therefore, the same course examination can be visible to students in multiple tracks that include that course.

### 3.2 Users, Students, and Instructors
- **User:** stores the common user account information and role.
- **Student:** stores student-specific information and links the student to a track and user account.
- **Instructor:** stores instructor information.
- **InstructorCourse:** maps instructors to the courses they teach.
- **StudentCourse:** maps students to their registered courses.

### 3.3 Question Bank
- **Question:** stores the question text, course, question type, default mark, and difficulty level.
- **Choice:** stores the choices associated with a question and indicates which choice is correct.

Questions belong to courses, allowing examinations to be generated from the relevant course question bank.

### 3.4 Examinations
- **Exam:** stores the examination details, including its course, assigned instructor, name, date, duration, and pass mark.
- **ExamQuestion:** maps questions to an examination and stores the mark assigned to each question.
- **ExamAttempt:** records a student's attempt at an examination.
- **Answer:** records the student's answers and marks for questions in an attempt.

An examination is course-based. Track membership is resolved through the relationship between `Student`, `TrackCourse`, and `Exam.course_id`; the `Exam` table does not need a direct `track_id` for this visibility rule.

## 4. Database Tables

The project database contains the following 16 tables:

| Table | Responsibility |
|---|---|
| `User` | User accounts and roles |
| `Branch` | Institute branches |
| `Track` | Training tracks |
| `Course` | Courses offered by the institute |
| `TrackCourse` | Track-to-course mapping |
| `Student` | Student profile and track association |
| `StudentCourse` | Student-to-course registration |
| `Instructor` | Instructor information |
| `InstructorCourse` | Instructor-to-course assignment |
| `Topic` | Course topics |
| `Question` | Course question bank |
| `Choice` | Question answer choices and correctness |
| `Exam` | Examination details |
| `ExamQuestion` | Questions assigned to an examination |
| `ExamAttempt` | Student examination attempts |
| `Answer` | Student answers and awarded marks |

### 4.1 Important Relationships

The main relationships confirmed during database development include:

- `Student.user_id` → `User.user_id`
- `Student.user_role` → `User.role`
- `Student.track_id` → `Track.track_id`
- `TrackCourse.track_id` → `Track.track_id`
- `TrackCourse.course_id` → `Course.course_id`
- `StudentCourse.student_id` → `Student.student_id`
- `StudentCourse.course_id` → `Course.course_id`
- `InstructorCourse.instructor_id` → `Instructor.instructor_id`
- `InstructorCourse.course_id` → `Course.course_id`
- `Question.course_id` → `Course.course_id`
- `Choice.question_id` → `Question.question_id`
- `Exam.course_id` → `Course.course_id`
- `Exam` instructor/course relationship → `InstructorCourse`
- `ExamQuestion` → `Exam` and `Question`
- `ExamAttempt.exam_id` → `Exam.exam_id`
- `ExamAttempt.student_id` → `Student.student_id`
- `Answer` → `ExamAttempt` and `ExamQuestion`

The database also uses composite keys/constraints for some relationships, including the association between an exam and its course, and the association between an attempt and its exam. Refer to the live database schema or exported schema script for the exact constraint names and column order.

## 5. Examination Workflow

### 5.1 Creating an Examination
1. Select a course.
2. Assign an instructor who is associated with that course.
3. Set the examination name, date, duration, and pass mark.
4. Select questions from that course's question bank.
5. Add the selected questions to `ExamQuestion` with their marks.

### 5.2 Displaying Available Examinations
The procedure `dbo.usp_GetAvailableExams` accepts a user ID and returns examinations for the student's track courses when the examination date is today or later.

Its current logic:
- Resolves the student using `Student.user_id`.
- Joins the student's track to `TrackCourse`.
- Finds examinations whose course belongs to that track.
- Returns examinations with `exam_date` greater than or equal to the current date.
- Excludes an examination when that student already has an `ExamAttempt` for it.

Because exams are course-based, students in different tracks that share a course may see the same examination for that course.

### 5.3 Starting and Submitting an Attempt
- An `ExamAttempt` is created when the student starts the examination, not when the examination is generated.
- A new attempt must start with the status `InProgress`.
- Student answers are stored in `Answer`.
- Submitting an attempt changes its status to `Submitted`.
- The grading workflow calculates the student's result and pass/fail outcome.

### 5.4 Database Validation and Protection
The project includes database triggers that protect examination data:

- `TR_Attempt_ValidateExam`
  - Requires a newly inserted attempt to start as `InProgress`.
  - Requires the examination to contain questions.
  - Validates that MCQ questions have at least one correct choice.
  - Validates that True/False questions have exactly two choices.
  - Validates that the pass mark does not exceed the total marks of the examination.

- `TR_Attempt_ProtectSubmitted`
  - Prevents submitted attempts from being updated or deleted.

- `TR_Answer_ProtectSubmitted`
  - Protects answers belonging to submitted attempts from unauthorized changes.

These rules help preserve submitted examination results and prevent invalid attempts.

## 6. Stored Procedures

The database uses stored procedures for application operations and examination workflows. The following procedure names were confirmed during development:

| Procedure | Purpose |
|---|---|
| `usp_GetAvailableExams` | Lists today's and upcoming examinations available to a student |
| `usp_GetExamQuestions` | Retrieves the questions and choices for an examination |
| `usp_GenerateExam` | Generates an examination |
| `usp_InsertExamAttempt` | Starts/inserts a student examination attempt |
| `usp_SubmitExamAttempt` | Submits an examination attempt |
| `usp_GradeExam` | Grades an examination |
| `usp_GetInstructorCourses` | Lists an instructor's courses and student counts |
| `usp_Exam_Insert` / `usp_Exam_Select` / `usp_Exam_Update` / `usp_Exam_Delete` | Examination CRUD operations |
| `usp_ExamAttempt_Insert` / `usp_ExamAttempt_Select` / `usp_ExamAttempt_Delete` | Attempt operations |
| `SPExamQuestion_Insert` / `SPExamQuestion_Select` / `SPExamQuestion_Update` / `SPExamQuestion_Delete` | Examination-question operations |

Other procedures may exist in the final database. Generate the definitive procedure inventory from `sys.procedures` before treating this table as a complete list.

## 7. Reports

The project includes parameterized reports built with Report Builder / SSRS. The report requirements covered during development include:

1. **Students by Department / Track** – lists students for a selected department or track identifier.
2. **Student Grades** – displays a student's examination grades and percentage.
3. **Instructor Courses** – displays an instructor's courses and the number of students registered in each course.
4. **Topics by Course** – displays topics associated with a selected course.
5. **Exam Questions and Choices** – displays the questions and choices for a selected examination.
6. **Exam Questions and Student Answers** – displays examination questions alongside a selected student's answers.

### Report Configuration Notes
- The report data source must connect to the `ITISystem` database.
- Dataset field names must match the fields returned by the stored procedure.
- After changing a stored procedure's output columns, refresh the dataset fields in Report Builder.
- Check that report parameters are mapped to the corresponding stored procedure parameters.
- Example connection string for a local SQL Server instance using Windows Authentication:

```text
Data Source=YASMINA;Initial Catalog=ITISystem;Integrated Security=True;TrustServerCertificate=True;
```

Replace `YASMINA` with the correct SQL Server instance name on the machine where the report is configured. Do not commit credentials or machine-specific secrets to source control.

## 8. Project Structure

The repository is organized as follows:

```text
ITI-System-Project/
│
├── Application/
│   └── ITI_System_Project/
│       ├── Controllers/
│       ├── Models/
│       ├── Views/
│       ├── Data/
│       └── ...
│
├── Database/
│   ├── StoredProcedures/
│   └── Backup/
│       └── ITISystem.bak
│
├── Reports/
│   └── RDL/
│       ├── StudentsByDepartment.rdl
│       ├── StudentGrades.rdl
│       └── PDF/
│
├── Documentation/
│   ├── ERD/
│   ├── DatabaseDictionary/
│   └── Screenshots/
│
├── README.md
└── .gitignore
```

- `Application/` contains the ASP.NET Core MVC application.
- `Database/StoredProcedures/` contains the SQL stored procedure scripts.
- `Database/Backup/` contains the `ITISystem` database backup.
- `Reports/RDL/` contains the Report Builder report definitions (`.rdl`); its `PDF/` folder contains exported PDF copies.
- `Documentation/` contains the ERD, database dictionary, and project screenshots.

## 9. Setup and Configuration

### Prerequisites
- A compatible .NET SDK for the solution's target framework.
- Microsoft SQL Server.
- SQL Server Management Studio.
- Visual Studio or another compatible .NET IDE.
- Report Builder / SSRS if the reports are to be opened or deployed.

### Database Setup
1. Restore the supplied database backup into SQL Server, or execute the database schema and setup scripts.
2. Confirm that the restored database is named `ITISystem`, or update the application connection string to match the restored name.
3. Verify that the required tables, stored procedures, and triggers exist.
4. Confirm that the expected test or demonstration data is present.

### Application Setup
1. Open the solution file in Visual Studio.
2. Restore NuGet packages.
3. Update the connection string in the application's configuration file (for example, `appsettings.json`) to point to the local SQL Server instance.
4. Confirm that the configured database name is `ITISystem`.
5. Build the solution.
6. Run the application using the configured startup project.

> The exact startup project, launch profile, authentication configuration, and migration/initialization commands must be confirmed from the final solution. Do not run migrations against a shared or delivery database without first taking a backup and reviewing the migration.

### Reports Setup
1. Open the `.rdl` files in Report Builder.
2. Update the shared or embedded data source to the target SQL Server instance and `ITISystem`.
3. Verify each dataset's stored procedure and parameter mappings.
4. Refresh dataset fields when the procedure output changes.
5. Preview each report with a valid parameter value.

## 10. Testing and Verification

Before delivery, verify the following:

- A student account resolves to the correct student record and track.
- A track returns the expected courses through `TrackCourse`.
- Instructors are assigned to the courses they teach.
- Questions and choices belong to the correct course/question.
- Every examination has the intended questions and marks.
- New attempts start as `InProgress`.
- Submitted attempts cannot be modified or deleted.
- Submitted answers are protected.
- Students see only examinations for their track courses whose dates are today or in the future.
- An examination already attempted by a student is excluded by `usp_GetAvailableExams`.
- Each report returns data for valid parameter values.

## 11. Backup and Delivery

Before making major database changes:
1. Create a database backup.
2. Test restoration to a separate database when possible.
3. Keep schema scripts and report definitions under version control.
4. Avoid committing passwords, private connection strings, local machine paths, build output, or temporary files.

Suggested `.gitignore` entries:

```gitignore
.vs/
**/bin/
**/obj/
*.user
*.suo
*.bak
*.trn
```

If the project submission requires a `.bak` file, deliver it separately or through the approved project storage location rather than relying on Git history.

## 12. Known Project Rules and Design Decisions

- The database name used by the project is `ITISystem`.
- Exams are associated with courses; track visibility is derived through `TrackCourse`.
- Students in the same track share the same course-based examination records.
- Courses shared between tracks can make the same examination visible to students in both tracks.
- Examination attempts are created when students start an exam, not when future exams are generated.
- Submitted attempts and their answers are protected by database triggers.
- Existing examination records and attempts should be preserved when adding future examinations.

## 13. Items to Confirm Before Final Submission

The following details were not fully established from the information available during documentation and should be checked against the final repository:

- Exact project/solution name and target .NET version.
- Final NuGet package versions and database provider.
- Authentication and authorization implementation.
- Complete list of controllers, views, and application features.
- Complete stored procedure, trigger, function, and view inventory.
- Exact report filenames and deployed report-server location.
- Final ERD and database dictionary files.
- Contributor names and responsibilities.

---

**End of Documentation**
