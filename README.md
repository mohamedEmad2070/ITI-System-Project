# ITI Examination System

An academic and examination management system for building a question bank, generating randomized exams, correcting answers automatically and reporting on the results.

![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4)
![Entity Framework Core](https://img.shields.io/badge/Entity_Framework-Core-6C3483)
![SQL Server](https://img.shields.io/badge/SQL-Server-CC2927)

## Overview

Running examinations by hand means preparing papers, correcting every answer and collecting results separately. The ITI Examination System brings this work into one place, with a SQL Server database (`ITISystem`) behind an ASP.NET Core MVC application.

## Features

| Area | Scope |
| --- | --- |
| Academic structure | Branches, tracks and courses |
| People | Student and instructor management |
| Question bank | Multiple-choice and True/False questions |
| Examinations | Exam management with randomly selected questions |
| Grading | Answer submission and automatic correction |
| Reporting | Academic and examination reports |

## Technology Stack

| Layer | Technology |
| --- | --- |
| Web application | ASP.NET Core MVC |
| Data access | Entity Framework Core |
| Database | Microsoft SQL Server |

<!-- Add SSRS and Power BI rows only if their files are in the repository. -->

## Database

The `ITISystem` database is designed around 16 tables covering the academic structure, users, the question bank, examinations and answers. Stored procedures are part of the database layer; for example, `dbo.usp_GetExamQuestions` returns the content of an exam by `ExamID`.

The script `DBCreationWithAllSp.sql` sets up the database objects together with the stored procedures.

<!-- TODO: add the 16 table names, relationships, key constraints, triggers, business rules and the ERD. -->

## Reports

The project's reporting requirements include the following:

| Report | Purpose | Parameter |
| --- | --- | --- |
| Exam Questions and Choices | Presents an exam's questions and their choices | `ExamID` |
| Course Topics | Lists the topics covered by a course | See report definition |

<!-- TODO: confirm both reports exist, then document all six with their exact names and parameters. -->

## Getting Started

### Prerequisites

- .NET SDK matching the project's target framework
- Microsoft SQL Server
- SQL Server Management Studio (SSMS) or `sqlcmd`

### 1. Create the database

Open `DBCreationWithAllSp.sql` in SSMS, connect to your SQL Server instance and execute it. The script already includes `Part2.sql`, so there is no need to run that file separately.

### 2. Configure the connection string

Keep credentials out of source control by using .NET User Secrets. Run these commands in the web project folder:

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=ITISystem;Trusted_Connection=True;TrustServerCertificate=True"
```

Replace `YOUR_SERVER` with your SQL Server instance. If `appsettings.json` uses a connection name other than `DefaultConnection`, use that name instead. User Secrets are loaded in the Development environment.

### 3. Run the application

From the web project folder:

```bash
dotnet restore
dotnet build
dotnet run
```

Open the local address shown in the terminal.

<!-- TODO: document development password seeding, without real passwords. -->

## Screenshots

Screenshots will be added.

<!--
Add real images under docs/screenshots/, then replace the line above:
![Dashboard](docs/screenshots/dashboard.png)
![Question bank](docs/screenshots/question-bank.png)
![Exam page](docs/screenshots/exam.png)
![Exam report](docs/screenshots/exam-report.png)
-->

## Team

- Yasmin Sofian
- Kirillos Osama
- Mohamed Emad
- Basma Mohamed
- Salma Naguib
