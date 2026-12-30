# ITI Examination System

An academic and examination management system for building a question bank, generating randomized exams, correcting answers automatically and reporting on the results.

![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?style=flat-square)
![Entity Framework Core](https://img.shields.io/badge/Entity_Framework-Core-6C3483?style=flat-square)
![SQL Server](https://img.shields.io/badge/SQL-Server-CC2927?style=flat-square)

<p align="center">
  <a href="#overview">Overview</a> ·
  <a href="#features">Features</a> ·
  <a href="#exam-workflow">Exam Workflow</a> ·
  <a href="#database">Database</a> ·
  <a href="#reports">Reports</a> ·
  <a href="#getting-started">Getting Started</a> ·
  <a href="#team">Team</a>
</p>

---

## Overview

The system connects the academic side of ITI, its branches, tracks and courses, with the full examination cycle. Questions are written once, drawn into randomized exams, corrected automatically and turned into reports.

| Application | Data access | Database |
| :---: | :---: | :---: |
| ASP.NET Core MVC | Entity Framework Core | SQL Server · `ITISystem` |

## Features

<table>
  <tr>
    <td width="50%" valign="top">
      <h3>Academic Structure</h3>
      Organize branches, tracks and the courses that belong to the academic programme.
    </td>
    <td width="50%" valign="top">
      <h3>People</h3>
      Manage the students and instructors who take part in courses and examinations.
    </td>
  </tr>
  <tr>
    <td valign="top">
      <h3>Question Bank</h3>
      Keep Multiple-choice and True/False questions ready for use in exams.
    </td>
    <td valign="top">
      <h3>Randomized Exams</h3>
      Generate exams from randomly selected questions.
    </td>
  </tr>
  <tr>
    <td valign="top">
      <h3>Automatic Correction</h3>
      Submit answers and have them graded without manual marking.
    </td>
    <td valign="top">
      <h3>Reporting</h3>
      Review academic and examination information through reports.
    </td>
  </tr>
</table>

## Exam Workflow

```mermaid
flowchart LR
    A[Question bank] --> B[Randomized exam]
    B --> C[Answer submission]
    C --> D[Automatic correction]
    D --> E[Reports]
```

<p align="center"><em>From question bank to results</em></p>

## Database

The `ITISystem` database is designed around **16 tables**, with stored procedures in the database layer.

| Component | Details |
| --- | --- |
| Setup script | `DBCreationWithAllSp.sql`, database objects and stored procedures |
| Exam retrieval | `dbo.usp_GetExamQuestions`, by `ExamID` |

<!-- TODO: add the 16 table names grouped by domain, an ERD (Mermaid erDiagram), constraints, triggers and business rules. -->

## Reports

| Report | What it shows | Parameter |
| --- | --- | --- |
| **Exam Questions and Choices** | The questions of an exam with their choices | `ExamID` |
| **Course Topics** | The topics covered by a course | See report definition |

<!-- TODO: confirm both reports exist, then list all six with exact names and parameters. -->
<!-- TODO: add Project Structure from the real folder tree, and Screenshots from docs/screenshots/. Add their links to the navigation. -->

## Getting Started

**You need** the .NET SDK for the project's target framework, Microsoft SQL Server, and SQL Server Management Studio or `sqlcmd`.

### 1. Create the database

Open `DBCreationWithAllSp.sql` in SQL Server Management Studio and execute it. It already includes `Part2.sql`.

### 2. Set the connection string

In the web project folder:

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=ITISystem;Trusted_Connection=True;TrustServerCertificate=True"
```

> [!NOTE]
> Replace `YOUR_SERVER` with your SQL Server instance. If `appsettings.json` uses another connection name, use it instead of `DefaultConnection`. User Secrets load in the Development environment.

### 3. Run the application

```bash
dotnet restore
dotnet build
dotnet run
```

Then open the local address shown in the terminal.

## Team

<table align="center">
  <tr>
    <td align="center"><strong>Yasmin Sofian</strong></td>
    <td align="center"><strong>Kirillos Osama</strong></td>
    <td align="center"><strong>Mohamed Emad</strong></td>
    <td align="center"><strong>Basma Mohamed</strong></td>
    <td align="center"><strong>Salma Naguib</strong></td>
  </tr>
</table>
