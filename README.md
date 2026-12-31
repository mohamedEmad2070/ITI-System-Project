# ITI Examination System

An academic training and examination management system for organizing branches, tracks, courses, students, and instructors; managing a course-based question bank; generating examinations; recording student attempts; automatically grading submitted answers; and presenting academic and examination reports.

![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?style=flat-square)
![Entity Framework Core](https://img.shields.io/badge/Entity_Framework-Core-6C3483?style=flat-square)
![SQL Server](https://img.shields.io/badge/SQL-Server-CC2927?style=flat-square)

<p align="center">
  <a href="#overview">Overview</a> ·
  <a href="#features">Features</a> ·
  <a href="#exam-workflow">Exam Workflow</a> ·
  <a href="#database">Database</a> ·
  <a href="#reports">Reports</a> ·
  <a href="#project-structure">Project Structure</a> ·
  <a href="#getting-started">Getting Started</a> ·
  <a href="#team">Team</a>
</p>

---

## Overview

ITI Examination System supports the academic structure of a training institute and the complete examination lifecycle. Academic data is organized around branches, tracks, and courses. Students and instructors are associated with courses, while questions are maintained in course-based question banks.

Examinations are built from the relevant course questions. Students can view examinations available to their track through its course assignments, start an attempt, submit answers, and receive an automatically calculated result.

| Application | Data Access | Database |
|:---:|:---:|:---:|
| ASP.NET Core MVC | Entity Framework Core | Microsoft SQL Server · `ITISystem` |

## Features

<table>
  <tr>
    <td width="50%" valign="top">
      <h3>Academic Structure</h3>
      Organize institute branches, training tracks, courses, and track-course assignments.
    </td>
    <td width="50%" valign="top">
      <h3>People and Enrollment</h3>
      Manage user accounts, students, instructors, student course registrations, and instructor course assignments.
    </td>
  </tr>
  <tr>
    <td valign="top">
      <h3>Question Bank</h3>
      Maintain course-based Multiple Choice and True/False questions, their choices, correct answers, difficulty levels, and default marks.
    </td>
    <td valign="top">
      <h3>Exam Generation</h3>
      Create course-based examinations and assign selected questions with their individual marks.
    </td>
  </tr>
  <tr>
    <td valign="top">
      <h3>Exam Attempts</h3>
      Retrieve available exams, start student attempts, save answers, and submit completed attempts.
    </td>
    <td valign="top">
      <h3>Automatic Grading</h3>
      Evaluate submitted answers, calculate marks and percentages, and determine pass/fail results.
    </td>
  </tr>
  <tr>
    <td valign="top">
      <h3>Database Integrity</h3>
      Apply stored procedures, constraints, and triggers to validate exam data and protect submitted attempts and answers.
    </td>
    <td valign="top">
      <h3>Reporting</h3>
      Use parameterized SSRS / Report Builder reports to review student, course, instructor, and examination information.
    </td>
  </tr>
</table>

## Exam Workflow

```mermaid
flowchart LR
    A[Course Question Bank] --> B[Create Exam]
    B --> C[Assign Questions and Marks]
    C --> D[Student Views Available Exam]
    D --> E[Start Exam Attempt]
    E --> F[Submit Answers]
    F --> G[Automatic Grading]
    G --> H[Results and Reports]
```

### Examination Rules

- Examinations are associated with courses. A student's track determines eligible courses through the `TrackCourse` relationship.
- A course shared by multiple tracks can make the same course examination available to students in those tracks.
- An attempt is created when a student starts an examination.
- New attempts must start with the `InProgress` status.
- Submitting an attempt changes its status to `Submitted`.
- Submitted attempts and their answers are protected by database triggers.
- The available-exams workflow excludes exams the student has already attempted.

## Database

The SQL Server database is named **`ITISystem`**. It contains 16 tables and uses stored procedures, relational constraints, and triggers to support academic data and examination operations.

### Database Tables

| Domain | Tables |
|---|---|
| Academic Structure | `Branch`, `Track`, `Course`, `TrackCourse`, `Topic` |
| Users and Enrollment | `User`, `Student`, `StudentCourse`, `Instructor`, `InstructorCourse` |
| Question Bank | `Question`, `Choice` |
| Examinations | `Exam`, `ExamQuestion`, `ExamAttempt`, `Answer` |

### Key Relationships

- Tracks and courses are connected through `TrackCourse`.
- Students are associated with a track and register for courses through `StudentCourse`.
- Instructors are assigned to courses through `InstructorCourse`.
- Questions belong to courses; choices belong to questions.
- Exams are course-based and are associated with instructors through their course assignment.
- `ExamQuestion` connects exams to their selected questions and stores the mark for each question.
- `ExamAttempt` connects a student to an exam.
- `Answer` stores the student's selected answers and awarded marks for an attempt.

### Stored Procedures

Stored procedures support examination retrieval, generation, attempts, grading, and CRUD operations. Confirmed examples include:

| Procedure | Purpose |
|---|---|
| `usp_GetAvailableExams` | Retrieves examinations available to a student based on their track courses and exam date. |
| `usp_GetExamQuestions` | Retrieves the questions and choices for an examination. |
| `usp_GenerateExam` | Generates an examination. |
| `usp_InsertExamAttempt` | Creates a student examination attempt. |
| `usp_SubmitExamAttempt` | Submits an examination attempt. |
| `usp_GradeExam` | Grades an examination attempt. |
| `usp_GetInstructorCourses` | Retrieves an instructor's courses and student counts. |
| `usp_Exam_Insert` / `usp_Exam_Select` / `usp_Exam_Update` / `usp_Exam_Delete` | Examination CRUD operations. |
| `usp_ExamAttempt_Insert` / `usp_ExamAttempt_Select` / `usp_ExamAttempt_Delete` | Examination-attempt operations. |
| `SPExamQuestion_Insert` / `SPExamQuestion_Select` / `SPExamQuestion_Update` / `SPExamQuestion_Delete` | Examination-question operations. |

### Database Triggers

- `TR_Attempt_ValidateExam` validates new attempts and examination requirements.
- `TR_Attempt_ProtectSubmitted` prevents submitted attempts from being modified or deleted.
- `TR_Answer_ProtectSubmitted` protects answers belonging to submitted attempts.

## Reports

The project includes parameterized reports developed with Report Builder / SSRS.

| Report | Description | Parameter |
|---|---|---|
| Students by Department / Track | Lists students belonging to a selected department/track. | Department Number / Track ID |
| Student Grades | Displays a student's exam grades and percentages. | Student ID |
| Instructor Courses | Lists an instructor's courses and the number of students in each course. | Instructor ID |
| Topics by Course | Displays the topics associated with a course. | Course ID |
| Exam Questions and Choices | Displays the questions and available choices for an exam. | Exam Number |
| Exam Questions and Student Answers | Displays exam questions alongside a student's submitted answers. | Exam Number and Student ID |

### Report Configuration

- Configure the report data source to use the `ITISystem` database.
- Ensure dataset fields match the columns returned by the underlying query or stored procedure.
- Refresh dataset fields after changing a stored procedure's output.
- Map report parameters to the corresponding query or stored procedure parameters.
- Use the SQL Server instance name configured on the machine running Report Builder. Do not commit machine-specific credentials or secrets.

## Project Structure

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
- `Database/StoredProcedures/` contains stored procedure scripts.
- `Database/Backup/` contains the database backup.
- `Reports/RDL/` contains Report Builder definitions; `PDF/` contains exported report PDFs.
- `Documentation/` contains the ERD, database dictionary, and screenshots.

## Getting Started

### Prerequisites

- .NET SDK compatible with the application's target framework.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS).
- Visual Studio or another compatible .NET IDE.
- Report Builder / SSRS to open, preview, or deploy the reports.

### 1. Restore the Database

Restore `ITISystem.bak` in SQL Server Management Studio, or execute the database creation/setup scripts supplied with the project.

Make sure the restored database is named `ITISystem`.

### 2. Configure the Connection String

Set the connection string for the application. For local development, .NET User Secrets can be used instead of committing machine-specific settings:

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=ITISystem;Trusted_Connection=True;TrustServerCertificate=True"
```

Replace `YOUR_SERVER` with your SQL Server instance name. If the application uses a different connection-string key, use the key configured in the application.

### 3. Build and Run

From the application project directory:

```bash
dotnet restore
dotnet build
dotnet run
```

Open the local URL displayed in the terminal.

### 4. Configure Reports

Open the `.rdl` files in Report Builder, update the data source to point to your SQL Server instance and the `ITISystem` database, then verify dataset fields and report parameters.

## Team

| # | Team Member |
|---:|---|
| 1 | Yasmin Sofian Abdelshakour Tawfik |
| 2 | Kerolos Osama Fawzy Fahim |
| 3 | Mohamed Emad Ali Omar |
| 4 | Basmalla Mohamed Salah Eldin Ahmed |
| 5 | Salma Nabil Rabea Mohmmed |

---

<p align="center"><em>ITI Examination System · Academic and Examination Management</em></p>
