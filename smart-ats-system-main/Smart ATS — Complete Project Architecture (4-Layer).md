# Smart ATS — Complete Project Architecture (4-Layer)

Solution `SmartATS.sln` — 4 projects, built around the dependency rule: **Web → BLL → {Core, DAL}**, and **Core has zero dependencies**.

| Project | References | Depended on by |
| --- | --- | --- |
| `SmartATS.Core` | nothing (pure C#) | BLL |
| `SmartATS.DAL` | EF Core packages only | BLL |
| `SmartATS.BLL` | Core + DAL | Web |
| `SmartATS.Web` | BLL only | — |

---

## 1) SmartATS.Core — Matching Engine + CV Parsing

No dependency on the database or the UI, so it's fully unit-testable (SRS §2.1 / FR-MATCH-05).

```
SmartATS.Core/
├── Matching/
│   ├── IMatchingEngine.cs        // Calculate(JobCriteria, CvProfile) : MatchResult
│   ├── MatchingEngine.cs         // formula from SRS §6: weighted sR/sP/sX/sE + weight reallocation
│   └── EducationLevelMap.cs      // High school=1 … PhD=5 (§6.3)
├── Parsing/
│   ├── ICvParser.cs
│   ├── CvParser.cs               // orchestrates extraction + normalization
│   ├── PdfTextExtractor.cs       // PdfPig
│   ├── DocxTextExtractor.cs      // Open XML SDK
│   ├── SkillExtractor.cs         // word-boundary matching, C#/C++/.NET special cases (FR-PARSE-03)
│   ├── ExperienceDateParser.cs   // date ranges, merges overlaps (FR-PARSE-05)
│   └── EducationExtractor.cs     // keyword matching (FR-PARSE-06)
├── Normalization/
│   └── SkillNormalizer.cs        // alias → canonical skill id (FR-PARSE-04)
└── Models/                       // Core's public contract (plain POCOs)
    ├── JobCriteria.cs            // required/preferred skills, min experience, min education, weights
    ├── CvProfile.cs              // extracted skills, years, education
    ├── MatchResult.cs            // score, per-criterion breakdown, matched/missing lists
    └── ParsedCvData.cs           // raw parser output before it becomes a CvProfile
```

## 2) SmartATS.DAL — Entities, DbContext, Repositories

The 13 entities and 16 relationships from SRS §7.1 / §7.3 live here.

```
SmartATS.DAL/
├── Entities/
│   ├── ApplicationUser.cs         // : IdentityUser — FullName, CompanyName, ApprovalStatus, IsActive...
│   ├── Skill.cs
│   ├── SkillAlias.cs
│   ├── Job.cs                     // + 4 weight fields + WeightsVersion
│   ├── JobSkill.cs                // composite key (JobId, SkillId)
│   ├── CandidateCv.cs
│   ├── CvSkill.cs                 // Source: Detected | Declared
│   ├── Application.cs             // + CvSnapshotFile/Data, MatchScore, MatchReport (json)
│   ├── ApplicationStatusHistory.cs// append-only (BR-10)
│   ├── Interview.cs
│   ├── RecruiterNote.cs
│   ├── Notification.cs
│   └── AuditLog.cs                // append-only (BR-10)
├── Enums/
│   ├── JobStatus.cs                // Draft, Open, Closed, Archived
│   ├── SkillType.cs                // Required, Preferred
│   ├── ApplicationStage.cs         // Submitted … Accepted / Rejected / Withdrawn (§4.7)
│   └── CvSkillSource.cs            // Detected, Declared
├── Context/
│   └── ApplicationDbContext.cs     // : IdentityDbContext<ApplicationUser>, 13 DbSets + Fluent config
├── Migrations/                     // dotnet ef migrations now live here
├── Repositories/
│   ├── Interfaces/
│   │   ├── IJobRepository.cs
│   │   ├── IApplicationRepository.cs   // Application + StatusHistory + Interview + Note (one aggregate)
│   │   ├── ICandidateCvRepository.cs
│   │   ├── ISkillRepository.cs         // Skill + SkillAlias
│   │   ├── INotificationRepository.cs
│   │   └── IAuditLogRepository.cs
│   └── Implementations/
│       ├── JobRepository.cs
│       ├── ApplicationRepository.cs
│       ├── CandidateCvRepository.cs
│       ├── SkillRepository.cs
│       ├── NotificationRepository.cs
│       └── AuditLogRepository.cs
└── Seed/
    └── DbInitializer.cs            // 200+ skills, default admin, demo data (FR-ADMIN-04)
```

## 3) SmartATS.BLL — Services + DTOs

Depends on both Core and DAL; this is the only layer that talks to both.

```
SmartATS.BLL/
├── Services/
│   ├── Interfaces/
│   │   ├── IJobService.cs
│   │   ├── IApplicationService.cs
│   │   ├── IMatchingService.cs      // thin wrapper around Core.MatchingEngine
│   │   ├── ICvService.cs            // upload, calls Core.CvParser, manages candidate's CVs
│   │   ├── IAdminService.cs         // approve recruiters, skills dictionary
│   │   ├── INotificationService.cs
│   │   └── IAuditService.cs
│   └── Implementations/
│       ├── JobService.cs
│       ├── ApplicationService.cs
│       ├── MatchingService.cs
│       ├── CvService.cs
│       ├── AdminService.cs
│       ├── NotificationService.cs
│       └── AuditService.cs
├── DTOs/
│   ├── JobListItemDto.cs / JobDetailsDto.cs / JobEditDto.cs
│   ├── MatchReportDto.cs
│   ├── ApplicationListItemDto.cs / ApplicationDetailsDto.cs
│   ├── CandidateCvDto.cs
│   ├── RecruiterRequestDto.cs
│   └── SkillDto.cs / AuditLogEntryDto.cs
└── Validation/
    └── JobWeightsValidator.cs        // weights must total 100 (BR-01)
```

## 4) SmartATS.Web — Controllers, Views, wwwroot

Depends on BLL only — never touches DAL entities or Core directly.

```
SmartATS.Web/
├── Areas/Identity/Pages/Account/   // already exists — leave as is
│   ├── Login.cshtml, Register.cshtml, Logout.cshtml, ...
├── Controllers/
│   ├── HomeController.cs           // Index() — open jobs list
│   ├── JobsController.cs           // Details, MatchPreview, Apply
│   ├── CandidateController.cs      // Index (My CVs + My Applications), UploadCv
│   ├── RecruiterController.cs      // Index, CreateJob, EditJob, CloseJob
│   ├── ApplicationsController.cs   // Details, ChangeStage, ScheduleInterview, AddNote
│   └── AdminController.cs          // Index, ApproveRecruiter, RejectRecruiter, AddSkill
├── Models/                          // thin page-composition ViewModels only
│   ├── CandidateDashboardViewModel.cs
│   ├── RecruiterDashboardViewModel.cs
│   └── AdminDashboardViewModel.cs
├── Views/
│   ├── Home/Index.cshtml
│   ├── Jobs/Details.cshtml, Jobs/MatchPreview.cshtml
│   ├── Candidate/Index.cshtml
│   ├── Recruiter/Index.cshtml, Recruiter/JobForm.cshtml
│   ├── Applications/Details.cshtml
│   ├── Admin/Index.cshtml
│   └── Shared/
│       ├── _Layout.cshtml                    // existing — public pages
│       ├── _DashboardLayout.cshtml           // new — recruiter/admin pages
│       ├── _NavbarPartial.cshtml             // new — role-aware navbar
│       ├── _ValidationScriptsPartial.cshtml  // existing
│       └── _ViewImports.cshtml, _ViewStart.cshtml
├── wwwroot/
│   ├── css/style.css
│   └── js/main.js, forms.js, tables.js, components.js
├── Program.cs                       // DI registration for every layer above
└── appsettings.json
```

## Program.cs — DI registration (quick reference)

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(opt => opt.UseSqlServer(connStr));

builder.Services.AddScoped<IJobRepository, JobRepository>();
builder.Services.AddScoped<IApplicationRepository, ApplicationRepository>();
builder.Services.AddScoped<ICandidateCvRepository, CandidateCvRepository>();
builder.Services.AddScoped<ISkillRepository, SkillRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();

builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<IApplicationService, ApplicationService>();
builder.Services.AddScoped<IMatchingService, MatchingService>();
builder.Services.AddScoped<ICvService, CvService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IAuditService, AuditService>();

builder.Services.AddSingleton<IMatchingEngine, MatchingEngine>(); // stateless, pure -> Singleton is fine
builder.Services.AddSingleton<ICvParser, CvParser>();
```

## What moves from your current single project

| Currently in your project | Goes to |
| --- | --- |
| `Models/` | `SmartATS.DAL/Entities/` |
| `Data/` (DbContext) | `SmartATS.DAL/Context/` |
| `Migrations/` | `SmartATS.DAL/Migrations/` |
| `Services/` | split: business rules → `SmartATS.BLL/Services/`, matching/parsing logic → `SmartATS.Core/` |
| `Controllers/`, `Views/`, `Areas/`, `Program.cs`, `appsettings.json` | stay in `SmartATS.Web/` |

## Next steps

1. Create the 4 projects and wire up the references as shown above.
2. Move the entities/DbContext/migrations into `SmartATS.DAL` first (nothing else compiles without them).
3. Build `SmartATS.Core` (matching engine + parser) — fully independent, can be unit-tested immediately.
4. Build `SmartATS.BLL` services on top of both.
5. Wire `SmartATS.Web` controllers to the BLL interfaces only, and convert the 8 HTML pages into the Views listed above.
