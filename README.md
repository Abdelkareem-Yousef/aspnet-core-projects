# .NET Projects

This repository holds two web applications built with C# and ASP.NET Core MVC on .NET 10, using Entity Framework Core, SQL Server and ASP.NET Core Identity.

| Project | What it does | Folder |
| --- | --- | --- |
| **MediCare** | Clinic management and appointment booking for patients, doctors and admins | [`Medicare-Clinic-Management-Appointment-System`](./Medicare-Clinic-Management-Appointment-System) |
| **Smart ATS** | Applicant tracking system that parses CVs and scores candidates against jobs | [`smart-ats-system-main`](./smart-ats-system-main) |

Each folder has its own README with features, architecture and setup steps.

## Common requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express or full edition)
- Visual Studio 2022/2026 or VS Code with the C# Dev Kit
- EF Core tools: `dotnet tool install --global dotnet-ef`

## Quick start

```bash
cd <project-folder>
dotnet restore
dotnet ef database update --project <DataProject> --startup-project <WebProject>
dotnet run --project <WebProject>
```

See each project's README for the exact project names.
