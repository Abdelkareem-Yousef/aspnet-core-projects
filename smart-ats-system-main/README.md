# Smart ATS — Applicant Tracking System

Smart ATS is a web-based **applicant tracking system** that helps companies hire faster and more fairly. Recruiters post jobs and say which skills, experience and education they need. Candidates upload their CV (PDF or Word), and the system **reads the CV automatically**, pulls out skills, years of experience and education, and gives each candidate a **match score from 0 to 100** with a clear explanation. Recruiters then see applicants ranked by score and move them through the hiring pipeline, while admins approve recruiters and manage the skills dictionary.

> Built with **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core 10**, **SQL Server**, **ASP.NET Core Identity**, **PdfPig** and **Open XML SDK**.

---

## Table of contents

1. [The problem it solves](#the-problem-it-solves)
2. [User roles](#user-roles)
3. [Features in detail](#features-in-detail)
4. [How CV parsing works](#how-cv-parsing-works)
5. [How the match score is calculated](#how-the-match-score-is-calculated)
6. [Hiring pipeline](#hiring-pipeline)
7. [Architecture](#architecture)
8. [Database model](#database-model)
9. [Security and data protection](#security-and-data-protection)
10. [Getting started](#getting-started)
11. [Project structure](#project-structure)
12. [Tech stack](#tech-stack)

---

## The problem it solves

A recruiter can get hundreds of CVs for one job and has to read each one by hand to see who fits. Smart ATS does the first pass automatically:

- it **extracts** skills, experience and education from each CV
- it **scores** every candidate against the job with a formula the recruiter controls
- it **explains** every score: which skills matched, which were missing, and how many points each criterion gave

The score helps the recruiter decide; it **never rejects anyone automatically**. Every hiring decision stays with a person.

## User roles

| Role | How they get access | What they can do |
| --- | --- | --- |
| **Candidate** | Registers and can use the site straight away | Upload CVs, browse jobs, preview their match score, apply, track and withdraw applications |
| **Recruiter** | Registers with a company name, then **waits for admin approval** | Create and publish jobs, see ranked applicants, change stages, schedule interviews, add notes |
| **Admin** | A default admin is seeded on first run | Approve or reject recruiters, activate or deactivate users, manage skills and aliases, read the audit log |

## Features in detail

### Candidates
- **Register and log in**; accepting the data-processing consent is part of registration.
- **My CVs**: upload several CVs (**PDF or DOCX, up to 5 MB**), choose a **default CV**, delete old ones and download them.
- **Check what the parser found** on each CV, and add or remove **declared skills** if something was missed.
- **Browse open jobs** and open a job's details.
- **Match preview**: before applying, see your score for that job and which required and preferred skills you have or are missing.
- **Apply** with one of your CVs. You can correct your years of experience and education level before sending. You can only apply **once per job**.
- **My applications**: follow each application's stage, and **withdraw** it if it hasn't reached a final stage.

### Recruiters
- **Dashboard** listing your jobs and their applicants.
- **Create and edit jobs**: title, description, location, employment type, closing date, required skills, preferred skills, minimum years of experience and minimum education.
- **Set the matching weights** for the four criteria. They must add up to **100** (defaults: required skills 50, preferred skills 15, experience 25, education 10).
- **Job lifecycle**: `Draft → Open → Closed → Archived`. Candidates only see **Open** jobs.
- **Ranked applicants**: applicants sorted by match score, each with a full match report.
- **Application details**: the frozen CV copy, the score breakdown, matched and missing skills, stage history and notes.
- **Move applications through stages**, **schedule interviews** (in person or remote) and **add private notes**.
- **Recalculate a score** after changing a job's weights or skills. The new score records which weights version it used.

### Admins
- **Dashboard** with system totals and **pending recruiter requests**.
- **Approve or reject recruiters**, with an optional reason.
- **Activate or deactivate** any user account.
- **Skills dictionary**: add skills with a category and aliases (for example *JS* → *JavaScript*), add more aliases, and turn skills on or off.
- **Audit log**: search important actions by user, action type and date range.

### Notifications
Users get in-app notifications when an application is submitted or withdrawn, when its stage changes, when an interview is scheduled, and when a recruiter account is approved or rejected.

## How CV parsing works

CV parsing is in `Smart_ATS.Core/parsing` and has no dependency on the database or the web layer.

1. **Text extraction**: `PdfTextExtractor` uses **PdfPig** for PDF files, and `DocxTextExtractor` uses the **Open XML SDK** for Word files.
2. **Skills**: the text is matched against the skills dictionary using whole-word matching, with special handling for names like `C#`, `C++` and `.NET`.
3. **Normalization**: `SkillNormalizer` maps aliases to one standard skill name, so "JS", "javascript" and "JavaScript" count as the same skill.
4. **Experience**: `ExperienceDateParser` finds date ranges (e.g. `Jan 2020 – Present`), **merges overlapping periods** so the same time isn't counted twice, and totals the years.
5. **Education**: `EducationExtractor` finds the highest level using keywords: High school, Diploma, Bachelor, Master or Doctorate.
6. **Contact info**: `ContactInfoExtractor` picks out email and phone number.

The result is a `CvProfile` (skills, years of experience, education level) that the matching engine uses.

## How the match score is calculated

The engine (`Smart_ATS.Core/Matcing/MatchingEngine.cs`) uses a transparent, rule-based formula.

**1. A partial score (0 to 1) for each criterion**

| Criterion | Partial score |
| --- | --- |
| Required skills | matched required skills ÷ all required skills |
| Preferred skills | matched preferred skills ÷ all preferred skills |
| Experience | candidate years ÷ minimum years, capped at 1 |
| Education | 1 if the level is met; otherwise 1 − 0.5 × (number of levels missing), never below 0 |

**2. Unused criteria are skipped.** If a job sets no preferred skills, no minimum experience or no minimum education, that criterion is left out and its weight is **shared among the remaining criteria in proportion**. A job is never penalized for leaving a field empty.

**3. Final score**

```
score = round( 100 × Σ(weight × partial score) ÷ Σ(weights of the criteria used) )
```

**4. Match level** (for display only):

| Score | Label |
| --- | --- |
| 80–100 | High match |
| 60–79 | Medium match |
| 0–59 | Low match |
| no criteria set | Undetermined |

**Example:** a job needs 4 required skills (weight 50), 2 preferred skills (15), 3 years of experience (25) and a Bachelor degree (10). A candidate with 3 of 4 required skills, 1 of 2 preferred skills, 2 years of experience and a Bachelor degree gets:

```
50×0.75 + 15×0.5 + 25×0.667 + 10×1 = 37.5 + 7.5 + 16.7 + 10 = 71.7  →  72 (Medium match)
```

The full **match report** (score, the breakdown above, matched and missing skills, experience gap, education met or not) is stored as JSON with each application and shown to recruiters and candidates.

**Fairness rules**
- The score is **calculated once, at the moment of applying**, and saved. Later edits to the CV don't change it.
- A **frozen copy** of the CV file and its extracted data is kept with each application.
- If the recruiter changes the job's weights or skills, the job's *weights version* goes up, and the recruiter can choose to **recalculate** a score; the change is written to the audit log.

### Assignment optimizer
`Smart_ATS.Core/Optimization` also has a **Hungarian (Kuhn-Munkres) algorithm** (`AssignmentOptimizer`) that finds the best overall pairing of candidates to jobs when there are several jobs and candidates, maximizing the total match score. It works with unequal numbers of candidates and jobs.

## Hiring pipeline

Recruiters can only move an application forward **one step at a time** or reject it:

```
Submitted ─► Under review ─► Shortlisted ─► Interview invited ─► Interviewed ─► Accepted
    │              │               │                │                  │
    └──────────────┴───────────────┴────────────────┴──────────────────┴──► Rejected

Candidate can withdraw at any non-final stage ──► Withdrawn
```

- **Accepted**, **Rejected** and **Withdrawn** are final stages.
- Every stage change is saved in `ApplicationStatusHistory`, which is only ever added to, never edited.

## Architecture

Four projects, following the rule **PL → BLL → {Core, DAL}**. The Core project has **no dependencies at all**, so the matching and parsing logic can be tested on its own.

```
                 ┌───────────────────┐
                 │   Smart_ATS.PL    │   MVC controllers, Razor views, wwwroot
                 └─────────┬─────────┘
                           │
                 ┌─────────▼─────────┐
                 │   Smart_ATS.BLL   │   Services, DTOs, validation, file storage
                 └────┬─────────┬────┘
                      │         │
         ┌────────────▼──┐   ┌──▼──────────────┐
         │ Smart_ATS.Core│   │  Smart_ATS.DAL  │
         │ Parsing,      │   │ Entities, EF    │
         │ matching,     │   │ Core, repos,    │
         │ optimizer     │   │ migrations, seed│
         └───────────────┘   └─────────────────┘
```

| Project | Responsibility | Depends on |
| --- | --- | --- |
| `Smart_ATS.Core` | CV parsing, skill normalization, matching engine, assignment optimizer | nothing (pure C#) |
| `Smart_ATS.DAL` | Entities, enums, `AppDBContext`, Fluent API configurations, migrations, repositories, `DbInitializer` seeder | EF Core |
| `Smart_ATS.BLL` | Services (Job, Application, CV, Matching, Admin, Notification, Audit), DTOs, `JobWeightsValidator`, CV file storage. Everything is registered with one call: `AddSmartAtsBll(cvRoot)` | Core + DAL |
| `Smart_ATS.PL` | Controllers: Home, Account, Jobs, Candidate, Recruiter, Applications, Admin, plus views and static files | BLL |

The full layer-by-layer plan is in [`Smart ATS — Complete Project Architecture (4-Layer).md`](./Smart%20ATS%20—%20Complete%20Project%20Architecture%20(4-Layer).md).

## Database model

13 tables (plus the ASP.NET Core Identity tables):

| Table | What it stores |
| --- | --- |
| `ApplicationUser` | Account, full name, role, company name (recruiters), approval status, active flag, consent date |
| `Skill` / `SkillAlias` | Skills dictionary and alternative names for each skill |
| `Job` | Job post, requirements, status, closing date, the four weights and the weights version |
| `JobSkill` | Skills a job needs, each marked Required or Preferred |
| `CandidateCv` | Uploaded CVs and their extracted data |
| `CvSkill` | Skills on a CV, marked **Detected** (by the parser) or **Declared** (added by the candidate) |
| `Application` | Candidate + job, frozen CV copy and data, stage, match score, match report (JSON), weights version used |
| `ApplicationStatusHistory` | Every stage change (append-only) |
| `Interview` | Date, time and mode (in person / remote) |
| `RecruiterNote` | Private recruiter notes on an application |
| `Notification` | In-app notifications |
| `AuditLog` | Important actions, for accountability (append-only) |

## Security and data protection

- **Roles** with ASP.NET Core Identity (`Candidate`, `Recruiter`, `Admin`) and `[Authorize(Roles = "...")]` on controllers and actions.
- **Recruiters need admin approval** before they can post jobs; **deactivated users can't log in**.
- **Account lockout** after 5 failed logins (5 minutes).
- **Anti-forgery tokens** on forms.
- **CV files** are checked (PDF/DOCX only, max 5 MB), saved under random (GUID) names **outside `wwwroot`** in `App_Data/cvs`, and only served through authorized actions to the candidate or the recruiter who owns the job.
- **Consent date** is recorded at registration, and an **audit log** records sensitive actions.

## Getting started

### Requirements
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server Express (default instance `.\SQLEXPRESS`) or any SQL Server instance

### Steps

```bash
# 1. Get the code
git clone https://github.com/Abdelkareem-Yousef/aspnet-core-projects.git
cd aspnet-core-projects/smart-ats-system-main

# 2. Restore packages
dotnet restore

# 3. Run (the database is created and seeded automatically)
dotnet run --project Smart_ATS.PL
```

When the app starts it **applies the migrations** and **seeds**:
- the roles `Candidate`, `Recruiter` and `Admin`
- a default admin account `admin@smartats.com` (see `Smart_ATS.DAL/Contexts/DbSeeder.cs` for the password; change it before any real deployment)
- the skills dictionary with aliases

**Configuration** (`Smart_ATS.PL/appsettings.json`):

| Setting | Default | Purpose |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | `Server=.\SQLEXPRESS;Database=Smart_ATS` | SQL Server database |
| `Storage:CvRoot` | `App_Data/cvs` | Folder where uploaded CVs are stored |

**Try it out:**
1. Register as a **recruiter**, then log in as the admin and **approve** the recruiter.
2. As the recruiter, **create a job**, add required and preferred skills, set the weights and **publish** it.
3. Register as a **candidate**, **upload a CV**, open the job and look at the **match preview**, then **apply**.
4. As the recruiter, open the job to see the **ranked applicants** and the match report, and move the application through the stages.

## Project structure

```
smart-ats-system-main/
├── smart-ats-system.slnx
├── Smart_ATS.Core/
│   ├── parsing/          # Cvparser, PDF/DOCX text extractors, experience, education, contact extractors
│   ├── Normalization/    # SkillNormalizer
│   ├── Matcing/          # MatchingEngine (weighted score)
│   ├── Optimization/     # AssignmentOptimizer (Hungarian algorithm)
│   └── Models/           # JobCriteria, CvProfile, MatchResult, MatchWeights, CriterionBreakdown…
├── Smart_ATS.DAL/
│   ├── Entities/         # 13 entities
│   ├── Enums/            # JobStatus, ApplicationStage, SkillType, UserRole, ApprovalStatus…
│   ├── Configurations/   # Fluent API mappings
│   ├── Contexts/         # AppDBContext, DbSeeder
│   ├── Repositories/     # Generic and feature repositories (interfaces + classes)
│   └── Migrations/
├── Smart_ATS.BLL/
│   ├── Services/         # Interfaces + Implementations (Job, Application, Cv, Matching, Admin, Notification, Audit)
│   ├── DTOs/             # Job, Application, CV, Admin, MatchReport, Notification DTOs
│   ├── Validation/       # JobWeightsValidator (weights must total 100)
│   ├── Storage/          # CvFileStorage
│   ├── Mapping/          # Enum mapping between DAL and Core
│   └── DependencyInjection.cs
└── Smart_ATS.PL/
    ├── Controllers/      # Home, Account, Jobs, Candidate, Recruiter, Applications, Admin
    ├── Views/            # Razor views and shared partials (_MatchReport, _StageBadge…)
    ├── Models/           # Dashboard view models
    └── wwwroot/
```

## Tech stack

| Area | Technology |
| --- | --- |
| Language / runtime | C#, .NET 10 |
| Web framework | ASP.NET Core MVC with Razor views |
| Data access | Entity Framework Core 10, SQL Server |
| Authentication | ASP.NET Core Identity with roles and lockout |
| CV parsing | PdfPig (PDF), DocumentFormat.OpenXml (DOCX) |
| Algorithms | Weighted rule-based scoring, Hungarian assignment algorithm |
| Patterns | 4-layer architecture, Repository, dependency injection, DTOs, result objects |

## License

MIT — see [LICENSE](./LICENSE).
