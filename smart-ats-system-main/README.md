# Smart ATS — Applicant Tracking System

Smart ATS is a web-based applicant tracking system. Recruiters post jobs with required and preferred skills, candidates upload their CVs (PDF or DOCX), and the system parses each CV, extracts skills, experience and education, and scores how well the candidate matches the job. Recruiters then move applications through hiring stages, schedule interviews and keep notes, while admins approve recruiters and manage the skills dictionary.

Built with **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core**, **SQL Server** and **ASP.NET Core Identity**.

## Features

**Candidates**
- Register, log in and manage a profile
- Upload one or more CVs (PDF / DOCX)
- Browse open jobs and preview their match score before applying
- Apply to jobs and follow each application's status

**Recruiters**
- Create, edit and close job postings
- Set required/preferred skills, minimum experience and education, and the weight of each criterion (weights must total 100)
- See applicants ranked by match score, with a per-criterion breakdown and matched/missing skills
- Move applications through stages (Submitted → … → Accepted / Rejected / Withdrawn), schedule interviews and add notes

**Admins**
- Approve or reject recruiter accounts
- Manage the skills dictionary and skill aliases
- View the audit log

## How matching works

1. **CV parsing** (`Smart_ATS.Core/parsing`) — text is extracted from PDF (PdfPig) or DOCX (Open XML SDK); skills, contact info, education level and experience date ranges are detected.
2. **Normalization** — skill aliases are mapped to a canonical skill (e.g. "JS" → "JavaScript").
3. **Weighted scoring** (`Smart_ATS.Core/Matcing`) — the candidate is scored on required skills, preferred skills, experience and education using the job's weights, with weight reallocation when a criterion doesn't apply.
4. **Assignment optimization** (`Smart_ATS.Core/Optimization`) — a Hungarian (Kuhn-Munkres) algorithm finds the best overall candidate-to-job assignment across many jobs.

## Architecture

Four-layer solution (`smart-ats-system.slnx`), following the rule **PL → BLL → {Core, DAL}**, where Core has no dependencies:

| Project | Responsibility | References |
| --- | --- | --- |
| `Smart_ATS.Core` | Pure C# matching engine, CV parsing, skill normalization, assignment optimizer | nothing |
| `Smart_ATS.DAL` | Entities, enums, `AppDBContext`, Fluent configurations, migrations, repositories, database seeder | EF Core |
| `Smart_ATS.BLL` | Services, DTOs, validation, mapping, CV file storage, DI registration (`AddSmartAtsBll`) | Core + DAL |
| `Smart_ATS.PL` | MVC controllers (Home, Account, Jobs, Candidate, Recruiter, Applications, Admin), Razor views, static assets | BLL |

A full breakdown is in [`Smart ATS — Complete Project Architecture (4-Layer).md`](./Smart%20ATS%20—%20Complete%20Project%20Architecture%20(4-Layer).md).

## Getting started

### Requirements
- .NET 10 SDK
- SQL Server Express (default connection uses `.\SQLEXPRESS`) or another SQL Server instance

### Run it

1. Clone the repository and open `smart-ats-system.slnx` in Visual Studio, or use the terminal.
2. Update the connection string in `Smart_ATS.PL/appsettings.json` if your SQL Server instance is different.
3. Run the app:
   ```bash
   dotnet run --project Smart_ATS.PL
   ```
   On startup the app applies migrations and seeds the roles (Candidate, Recruiter, Admin), a default admin account (`admin@smartats.com`, see `Smart_ATS.DAL/Contexts/DbSeeder.cs`) and the skills dictionary.
4. Uploaded CVs are stored outside `wwwroot` in `App_Data/cvs` (override with `Storage:CvRoot` in `appsettings.json`).

## Tech stack

- C# / .NET 10, ASP.NET Core MVC with Razor views
- Entity Framework Core 10 (SQL Server)
- ASP.NET Core Identity (roles: Candidate, Recruiter, Admin)
- PdfPig and DocumentFormat.OpenXml for CV parsing
- Repository pattern, layered architecture

## License

MIT — see [LICENSE](./LICENSE).
