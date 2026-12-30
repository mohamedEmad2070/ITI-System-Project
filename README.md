# 🎓 ITI Examination System

### A Database-Driven Academic & Examination Management Platform

\<p align="center">
&#x20; \<strong>Manage Academic Structures. Organize Assessments. Deliver Insights.\</strong>
\</p>

\<p align="center">
&#x20; \<img src="[https://img.shields.io/badge/C%23-Application-512BD4?style=for-the-badge&logo=csharp&logoColor=white](https://img.shields.io/badge/C%23-Application-512BD4?style=for-the-badge\&logo=csharp\&logoColor=white)" alt="C#"/>
&#x20; \<img src="[https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=for-the-badge&logo=dotnet&logoColor=white](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=for-the-badge\&logo=dotnet\&logoColor=white)" alt="ASP.NET Core"/>
&#x20; \<img src="[https://img.shields.io/badge/SQL%20Server-Database-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white](https://img.shields.io/badge/SQL%20Server-Database-CC2927?style=for-the-badge\&logo=microsoftsqlserver\&logoColor=white)" alt="SQL Server"/>
&#x20; \<img src="[https://img.shields.io/badge/Entity%20Framework%20Core-ORM-512BD4?style=for-the-badge&logo=dotnet&logoColor=white](https://img.shields.io/badge/Entity%20Framework%20Core-ORM-512BD4?style=for-the-badge\&logo=dotnet\&logoColor=white)" alt="Entity Framework Core"/>
\</p>

---

## 📌 Overview

**ITI Examination System** is an academic and examination management project inspired by the training environment of the Information Technology Institute (ITI).

The system is designed to manage the complete academic structure, from organizing branches and training tracks to managing courses, instructors, students, question banks, and examination records.

Built using **C#, ASP.NET Core MVC, Entity Framework Core, and Microsoft SQL Server**, the project combines application development with relational database engineering, business rules, data integrity, and reporting.

It demonstrates how a structured database can support real-world academic workflows while maintaining consistency, reliability, and organized data management.

## ✨ Core Modules

### 🏢 Academic Structure Management

- Manage institute branches and locations.
- Organize training tracks under different branches.
- Create and manage courses and topics.
- Assign courses to their corresponding tracks.
- Maintain instructor-course assignments.

### 👨‍🎓 Student Management

- Manage student profiles and accounts.
- Associate students with their assigned tracks.
- Register students in courses.
- Maintain valid relationships between students, tracks, and courses.

### 👨‍🏫 Instructor Management

- Manage instructor profiles.
- Assign instructors to courses.
- Track teaching responsibilities across branches.

### 📝 Question Bank

- Support Multiple Choice Questions (MCQ).
- Support True/False questions.
- Organize questions by course.
- Classify questions by difficulty:
  - Easy
  - Medium
  - Hard
- Associate questions with answer choices and correct answers.

### 📊 Examination Management

- Manage examination definitions.
- Associate questions with exams.
- Record student examination attempts.
- Store submitted answers and awarded marks.
- Support examination correction and grading workflows.
- Protect submitted examination records through database-level logic.

## 🛠️ Technology Stack

| Technology            | Role                                    |
| --------------------- | --------------------------------------- |
| C#                    | Backend application development         |
| ASP.NET Core MVC      | Web application architecture            |
| Entity Framework Core | Object-relational mapping               |
| Microsoft SQL Server  | Relational database management          |
| T-SQL                 | Database programming and business logic |
| Stored Procedures     | Reusable database operations            |
| SQL Triggers          | Data protection and integrity           |
| SSRS                  | Report generation                       |
| Power BI              | Data visualization and dashboards       |
| Git & GitHub          | Version control and collaboration       |

## 🗄️ Database Architecture

The project database, `ITISystem`, consists of **16 relational tables** organized around academic management and examination workflows.

### Database Tables

| Table              | Responsibility                      |
| ------------------ | ----------------------------------- |
| `Branch`           | Institute branches                  |
| `Track`            | Training tracks                     |
| `Course`           | Academic courses                    |
| `TrackCourse`      | Track-course relationships          |
| `Topic`            | Course topics                       |
| `User`             | User accounts and roles             |
| `Student`          | Student profiles                    |
| `StudentCourse`    | Student course registrations        |
| `Instructor`       | Instructor profiles                 |
| `InstructorCourse` | Instructor-course assignments       |
| `Question`         | Question bank                       |
| `Choice`           | Question answer choices             |
| `Exam`             | Examination definitions             |
| `ExamQuestion`     | Exam-question relationships         |
| `ExamAttempt`      | Student examination attempts        |
| `Answer`           | Submitted answers and awarded marks |

### Database Engineering

The database design focuses on maintaining data consistency and enforcing business rules through:

- Primary Keys and Foreign Keys.
- Unique Constraints and Indexes.
- Check Constraints.
- Referential Integrity.
- Composite relationships.
- Stored Procedures for database operations.
- Triggers to protect submitted examination data.
- Password hashing through the application's password-hashing mechanism.

### Important Business Rules

- Students can only register in courses assigned to their tracks.
- Instructors must be assigned to the courses they teach.
- MCQ questions have four choices and one correct answer.
- True/False questions have two choices and one correct answer.
- Submitted examination answers are protected against unauthorized modifications.

## 📑 Reporting & Analytics

The project includes six reporting requirements designed to provide useful academic and examination insights.

| #  | Report                       | Description                                                                               |
| -- | ---------------------------- | ----------------------------------------------------------------------------------------- |
| 01 | Students by Department       | Retrieve students based on Department/Track Number.                                       |
| 02 | Student Grades               | Display student grades and percentages using Student ID.                                  |
| 03 | Instructor Course Statistics | Display instructor courses and student counts per course.                                 |
| 04 | Course Topics                | Retrieve topics associated with a selected Course ID.                                     |
| 05 | Exam Questions & Choices     | Display examination questions and their available choices using Exam Number.              |
| 06 | Student Exam Answers         | Display exam questions and a specific student's answers using Exam Number and Student ID. |

**Reporting Technologies:** SQL Server Reporting Services (SSRS) and Power BI.

## 📁 Project Structure

The project follows the ASP.NET Core MVC architecture.

```text
ITI-Examination-System/
│
├── Controllers/       # Application request handling
├── Models/            # Application entities and models
├── Views/              # User interface
├── Data/               # Database context and seeding
├── Reports/            # Reporting resources
├── Database/           # SQL scripts and database resources
│
├── appsettings.json
├── Program.cs
└── README.md
```

*The structure above illustrates the main architectural areas; actual folder names may differ in the repository.*

## 🚀 Getting Started

Follow these steps to run the project locally.

### Prerequisites

Make sure you have installed:

- [Visual Studio 2022](https://visualstudio.microsoft.com/)
- [.NET SDK](https://dotnet.microsoft.com/download)
- [Microsoft SQL Server](https://www.microsoft.com/en-us/sql-server)
- [SQL Server Management Studio (SSMS)](https://learn.microsoft.com/en-us/ssms/)
- [Git](https://git-scm.com/)

### 1. Clone the Repository

```bash
git clone <repository-url>
cd <repository-folder>
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Set Up the Database

Use the provided database backup, if available, or execute the database creation and data scripts in their required order.

Ensure the database is named:

```text
ITISystem
```

### 4. Configure the Connection String

Update the connection string in your local configuration:

```json
{
  "ConnectionStrings": {
    "Default": "Server=YOUR_SERVER;Database=ITISystem;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

Replace `YOUR_SERVER` with your local SQL Server instance name.

### 5. Configure Development Password Seeding

The project includes a development-only password seeder for accounts whose password hashes are missing.

Configure the development password through User Secrets:

```bash
dotnet user-secrets init
dotnet user-secrets set "Seed:Password" "YOUR_DEVELOPMENT_PASSWORD"
```

Do not commit development passwords, credentials, or private configuration files.

### 6. Run the Application

Open the solution in Visual Studio and run the application, or use:

```bash
dotnet run
```

## 🔐 Security & Data Integrity

Data integrity and protection are important parts of the project.

- Passwords are stored as hashes, not plain-text values.
- Database relationships are enforced through foreign keys.
- Check constraints validate permitted values.
- Triggers protect submitted examination records.
- Development-only password seeding is separated from production account provisioning.

**Note:** Development configuration and credentials must be replaced with appropriate production security practices before deployment.

## 🎯 Project Objectives

This project demonstrates practical experience in:

- Designing and implementing relational databases.
- Building an ASP.NET Core MVC application.
- Integrating SQL Server with Entity Framework Core.
- Writing T-SQL queries and stored procedures.
- Implementing triggers and database constraints.
- Applying business rules at the database level.
- Designing academic and examination workflows.
- Creating reports and analytical dashboards.
- Collaborating through Git and GitHub.

## 👥 Team Members

Developed collaboratively by:

\<table>   \<tr>     \<td align="center">\<strong>Yasmin Sofian\</strong>\</td>     \<td align="center">\<strong>Kirillos Osama\</strong>\</td>   \</tr>   \<tr>     \<td align="center">\<strong>Mohamed Emad\</strong>\</td>     \<td align="center">\<strong>Basma Mohamed\</strong>\</td>   \</tr>   \<tr>     \<td align="center" colspan="2">\<strong>Salma Naguib\</strong>\</td>   \</tr> \</table>

---

\<p align="center">   \<strong>ITI Examination System\</strong>   \<br/>   Academic Management • Examination Management • Database Engineering • Reporting   \<br/>\<br/>   \<em>Designed and developed as a collaborative software engineering project.\</em> \</p>
