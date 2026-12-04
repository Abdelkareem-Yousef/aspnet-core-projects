# MediCare — Clinic Management & Appointment System

MediCare is a web application for running a medical clinic. Patients can find doctors by specialization, book and cancel appointments, and view their medical records and prescriptions. Doctors manage their schedule, patients' records and prescriptions from their own dashboard, and admins manage the system and see analytics.

Built with **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core**, **SQL Server** and **ASP.NET Core Identity**.

## Features

**Patients**
- Register and log in
- Browse doctors and specialties (filter by specialization and city)
- See a doctor's available time slots and book an appointment
- View, track and cancel upcoming appointments (cancellation cut-off applies)
- View their medical records, uploaded documents and prescriptions

**Doctors**
- Doctor dashboard with today's and upcoming appointments
- Create and update medical records for patients
- Upload medical documents (stored outside `wwwroot`, downloadable only through an authorized action)
- Write prescriptions with multiple items

**Admins**
- Admin dashboard with analytics (appointments, doctors, patients)
- Invite / create admin accounts
- Manage specialties

## Architecture

The solution (`MediCare.slnx`) is split into three projects:

```
MediCare.Web  ──►  MediCare.Services  ──►  MediCare.Data
(MVC UI)           (business logic)        (EF Core, entities, repositories)
```

| Project | Contents |
| --- | --- |
| `MediCare.Data` | `ApplicationDbContext` (Identity + domain tables), entities (Doctor, Patient, Specialization, Appointment, MedicalRecord, MedicalDocument, Prescription, PrescriptionItem), Fluent configurations, migrations, generic repository + Unit of Work |
| `MediCare.Services` | Feature modules: `Booking`, `Doctors`, `Specializations`, `MedicalRecords` (records + prescriptions), `Admin` (analytics), `Storage` (file storage), plus `ServiceResult` |
| `MediCare.Web` | Controllers, Razor views, view models, static assets, `DevTools` (seeders) and `Program.cs` |

## Project documents

The repository root also contains the project's analysis and design documents:

- `problem statment and objective.pdf`
- `part 1 project planning and managment.docx`
- `part 2 MediCare_Literature_Review.docx`
- `part 3 MediCare_Requirements_Gathering.docx`
- `Technology stack.docx`
- `ERD.drawio (1).pdf` — database ERD
- `Medicare-DFD.pdf` — data flow diagrams
- `MediaCare_Component_and_Deployment_Diagrams.pdf`
- `Prototype link.docx`

## Getting started

### Requirements
- .NET 10 SDK
- SQL Server LocalDB (comes with Visual Studio) or another SQL Server instance
- EF Core CLI: `dotnet tool install --global dotnet-ef`

### Run it

1. Clone the repository and open `MediCare.slnx` in Visual Studio, or use the terminal.
2. Check the connection string in `MediCare.Web/appsettings.json` (default: `(localdb)\mssqllocaldb`, database `MediCareDb`).
3. Create the database:
   ```bash
   dotnet ef database update --project MediCare.Data --startup-project MediCare.Web
   ```
4. Run the app:
   ```bash
   dotnet run --project MediCare.Web
   ```
5. In Development, an admin account is seeded on startup (`admin@demo.medicare`); see `MediCare.Web/DevTools/AdminSeeder.cs` for the demo password. Change it before any real deployment.

## Tech stack

- C# / .NET 10, ASP.NET Core MVC with Razor views
- Entity Framework Core 10 (SQL Server)
- ASP.NET Core Identity (roles: Admin, Doctor, Patient)
- Repository + Unit of Work pattern
- Bootstrap, jQuery
