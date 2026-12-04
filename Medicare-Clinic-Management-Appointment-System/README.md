# MediCare — Clinic Management & Appointment System

MediCare is a web application that runs the day-to-day work of a medical clinic in one place. **Patients** find a doctor, book a visit online and keep their medical file and prescriptions in their own portal. **Doctors** handle appointment requests, keep a schedule, write visit notes, upload medical files and send digital prescriptions. **Admins** see how the whole clinic is doing through dashboards and analytics.

> Built with **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core 10**, **SQL Server** and **ASP.NET Core Identity**.

---

## Table of contents

1. [The problem it solves](#the-problem-it-solves)
2. [User roles](#user-roles)
3. [Features in detail](#features-in-detail)
4. [How appointment booking works](#how-appointment-booking-works)
5. [Architecture](#architecture)
6. [Database model](#database-model)
7. [Security](#security)
8. [Getting started](#getting-started)
9. [Project structure](#project-structure)
10. [Project documents](#project-documents)
11. [Tech stack](#tech-stack)

---

## The problem it solves

Many small clinics still book appointments by phone and keep patient files on paper. That leads to double bookings, long waits, lost reports and prescriptions that are hard to read. MediCare replaces this with:

- online booking based on real free time slots, so two patients can't book the same slot
- one digital medical file per patient, shared between the patient and their doctors
- digital prescriptions that can be printed
- live statistics for the clinic's management

## User roles

| Role | Who | What they can do |
| --- | --- | --- |
| **Patient** | Anyone who registers as a patient | Search doctors, book and cancel appointments, see their visits, documents and prescriptions |
| **Doctor** | Registers as a doctor with a specialization, city and consultation fee | Accept or decline requests, manage appointments and schedule, write medical records, upload files, write prescriptions |
| **Admin** | Seeded admin account, or another admin created by an admin | View dashboard, user list and analytics, create admin accounts |

Each role has its own layout and portal (`_PatientPortalLayout`, `_DoctorPortalLayout`, `_AdminLayout`), and the role-specific controllers are protected with `[Authorize(Roles = "...")]`.

## Features in detail

### Public website
- **Home page** and a **"For doctors"** page that invites doctors to join.
- **Doctor directory** (`/Doctors`): search by name and filter by **specialty**, **city** and **consultation fee range**, then open a doctor's profile (bio, specialty, fee, photo).
- **Specialties page**: browse all medical specialties.
- **Register / Login**: one form for patients and doctors. A doctor also picks a specialization, city and consultation fee, and a `Doctor` profile is created. A patient gets a `Patient` profile.

### Patient portal
- **Dashboard**: next appointment, number of active prescriptions, recent lab results, medical-record status, appointment history and today's medications.
- **Book an appointment** (`/PatientBooking`):
  1. Pick a doctor.
  2. See the free **30-minute slots** for the coming days.
  3. Add a note for the doctor and confirm on the **checkout** page.
  4. Get a **confirmation** page. The appointment starts as **Pending** until the doctor accepts it.
- **My appointments**: past and upcoming visits with their status. A visit can be **cancelled up to 2 hours before** it starts.
- **My medical records**: every visit note (symptoms, diagnosis, treatment) with its attached files, plus the patient's own uploaded documents.
- **My prescriptions**: every prescription the doctor has **sent**, a detail page for each medication, and a **print view**.

### Doctor portal
- **Dashboard**: today's appointments and quick access to a selected patient.
- **Appointments** with tabs:
  - **Requests**: new Pending bookings to **Confirm** or **Cancel**
  - **Upcoming**: confirmed visits, which can be marked **Completed**
  - The doctor can also **create an appointment** for a patient directly (in-clinic or another visit type).
- **Weekly schedule**: calendar view of the doctor's week.
- **Patients**: the doctor's patients, with search and status filters.
- **Medical records**:
  - Write a **clinical note** (symptoms, diagnosis, treatment notes), linked to an appointment or as a walk-in visit
  - View a patient's **full history**
  - **Upload documents**: reports, imaging (X-ray / CT / MRI), lab results, ECG, echo, notes and discharge summaries
- **Prescriptions**: one prescription can hold several medications. Each line has a name, reason, dose, frequency (once/twice/three/four times daily or as needed), timing, duration in days and instructions. A prescription is saved as a **Draft** and the patient only sees it once it's **Sent**.

### Admin portal
- **Dashboard**: system totals (patients, doctors, appointments), plus appointment, doctor, specialization and revenue statistics.
- **Users**: all accounts and their roles.
- **Analytics** for a date range you choose:
  - appointments per day, broken down by status
  - statistics per doctor and per specialization
  - **revenue**, calculated from the consultation fee of each **Completed** appointment
- **Create admin**: add another admin account.

## How appointment booking works

The booking logic is in `MediCare.Services/Booking`.

| Rule | Default value | Where it's set |
| --- | --- | --- |
| Slot length | 30 minutes | `BookingOptions.SlotLength` |
| How far ahead patients can book | 60 days | `BookingOptions.MaxDaysAhead` |
| Minimum notice before a slot | 30 minutes | `BookingOptions.MinLeadTime` |
| Cancellation deadline | 2 hours before the visit | `BookingOptions.CancelCutoff` |
| Working hours | 09:00–17:00, break 13:00–14:00 | `BookingOptions` defaults |
| Day off | Friday | `BookingOptions.DefaultDaysOff` |

**Appointment statuses**

```
Pending ──(doctor confirms)──► Confirmed ──(visit done)──► Completed
   │                              │
   └──────(cancelled by patient or doctor)──────► Cancelled
```

- Only **Pending** and **Confirmed** appointments hold a slot. Cancelling frees the slot again.
- The slot is checked again just before saving. If another patient booked it a moment earlier, the patient sees: *"Sorry, this slot was just booked by another patient."*
- Working hours come from the `IDoctorAvailabilityProvider` interface. To give each doctor their own hours, register another implementation of it; booking follows it with no other changes.

## Architecture

The solution `MediCare.slnx` has three projects, one per layer:

```
┌──────────────────────┐      ┌───────────────────────┐      ┌──────────────────────────┐
│     MediCare.Web     │ ───► │   MediCare.Services   │ ───► │      MediCare.Data       │
│ Controllers, Views,  │      │ Business logic, DTOs, │      │ DbContext, entities,     │
│ ViewModels, wwwroot  │      │ validation, storage   │      │ repositories, migrations │
└──────────────────────┘      └───────────────────────┘      └──────────────────────────┘
```

- **MediCare.Data**: `ApplicationDbContext` (based on `IdentityDbContext`), entities, Fluent API configurations, EF Core migrations, a **generic repository**, feature repositories and a **Unit of Work** (`IUnitOfWork`) that saves changes together.
- **MediCare.Services**: one folder per feature (`Booking`, `Doctors`, `Specializations`, `MedicalRecords`, `Admin`, `Storage`). Each feature registers itself with one extension method, for example `AddAppointmentBookingModule()` or `AddMedicalRecordsModule(path)`. Services return a `ServiceResult` (success, or an error message) instead of throwing exceptions.
- **MediCare.Web**: MVC controllers grouped by feature, Razor views, view models, and `DevTools` (development seeders).

## Database model

| Table | What it stores |
| --- | --- |
| `AspNetUsers` (`ApplicationUser`) | Login account and full name (ASP.NET Core Identity) |
| `Patients` | Patient profile linked to a user: allergies, medical history |
| `Doctors` | Doctor profile linked to a user: specialization, bio, consultation fee, photo, city |
| `Specializations` | Medical specialties |
| `Appointments` | Doctor, patient, date, start time, status, patient notes |
| `MedicalRecords` | Visit note: symptoms, diagnosis, treatment notes, optional link to an appointment |
| `MedicalDocuments` | Details of an uploaded file (title, type, size, uploader). The file itself is on disk. |
| `Prescriptions` | Prescription header: patient, doctor, Draft/Sent status, notes |
| `PrescriptionItems` | One medication line on a prescription |

The full ERD is in `ERD.drawio (1).pdf`.

## Security

- **Authentication and roles** with ASP.NET Core Identity (`Admin`, `Doctor`, `Patient`).
- **Ownership checks**: a doctor only reaches their own appointments and patients, and a patient only reaches their own records.
- **Anti-forgery tokens** on POST forms.
- **Safe file uploads** (`LocalFileStorageService`):
  - allowed types: PDF, JPG/JPEG, PNG and DICOM (`.dcm`)
  - maximum size **10 MB**
  - the first bytes of each file are checked, so an `.exe` renamed to `.pdf` is rejected
  - files are saved under random names in `App_Data/medical-files`, **outside `wwwroot`**, and can only be downloaded through an authorized controller action
- HTTPS redirection, and HSTS in production.

## Getting started

### Requirements
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server **LocalDB** (installed with Visual Studio) or any SQL Server instance
- EF Core CLI: `dotnet tool install --global dotnet-ef`

### Steps

```bash
# 1. Get the code
git clone https://github.com/Abdelkareem-Yousef/aspnet-core-projects.git
cd aspnet-core-projects/Medicare-Clinic-Management-Appointment-System

# 2. Restore packages
dotnet restore

# 3. Create the database (uses the connection string in MediCare.Web/appsettings.json)
dotnet ef database update --project MediCare.Data --startup-project MediCare.Web

# 4. Run
dotnet run --project MediCare.Web
```

Then open the URL shown in the terminal.

**Connection string:** the default is `Server=(localdb)\mssqllocaldb;Database=MediCareDb`. Change `ConnectionStrings:DefaultConnection` in `MediCare.Web/appsettings.json` for another SQL Server instance.

**Demo admin:** in Development, an admin account `admin@demo.medicare` is created at startup. Its password is in `MediCare.Web/DevTools/AdminSeeder.cs`. Change it before any real deployment.

**Try it out:**
1. Register as a **doctor** (pick a specialty, city and fee).
2. In a private window, register as a **patient** and book a slot with that doctor.
3. Log in as the doctor, confirm the request, write a medical record and send a prescription.
4. Log in as the patient to see the record and print the prescription.
5. Log in as the admin to see the analytics.

## Project structure

```
Medicare-Clinic-Management-Appointment-System/
├── MediCare.slnx
├── MediCare.Data/
│   ├── ApplicationDbContext.cs
│   ├── Entities/            # Shared (User, Patient, Doctor, Specialization, Appointment),
│   │                        # Booking (AppointmentStatus), MedicalRecords (Record, Document, Prescription…)
│   ├── Configurations/      # Fluent API mappings
│   ├── Repositories/        # Generic repository, feature repositories, UnitOfWork
│   └── Migrations/
├── MediCare.Services/
│   ├── Booking/             # BookingService, slot rules, availability provider
│   ├── Doctors/             # Doctor search and profiles
│   ├── Specializations/
│   ├── MedicalRecords/      # Medical records, documents, prescriptions
│   ├── Admin/               # AdminAnalyticsService
│   ├── Storage/             # Safe local file storage
│   └── Common/ServiceResult.cs
└── MediCare.Web/
    ├── Controllers/         # Account, Home, Admin, AdminInvitation, DoctorDashboard,
    │                        # PatientDashboard, Booking/, Doctors/, MedicalRecords/, Specialties/
    ├── Views/               # Razor views per controller, plus a layout per role
    ├── Models/              # View models
    ├── DevTools/            # Admin seeder, demo data seeder
    ├── App_Data/            # Uploaded medical files (not in git)
    └── wwwroot/             # CSS, JS, images
```

## Project documents

The analysis and design documents are in the project folder:

| File | Content |
| --- | --- |
| `problem statment and objective.pdf` | Problem statement and goals |
| `part 1 project planning and managment.docx` | Plan, team roles and timeline |
| `part 2 MediCare_Literature_Review.docx` | Review of similar systems |
| `part 3 MediCare_Requirements_Gathering.docx` | Functional and non-functional requirements |
| `Technology stack.docx` | Chosen technologies |
| `ERD.drawio (1).pdf` | Entity-relationship diagram |
| `Medicare-DFD.pdf` | Data flow diagrams |
| `MediaCare_Component_and_Deployment_Diagrams.pdf` | Component and deployment diagrams |
| `Prototype link.docx` | Link to the UI prototype |

## Tech stack

| Area | Technology |
| --- | --- |
| Language / runtime | C#, .NET 10 |
| Web framework | ASP.NET Core MVC with Razor views |
| Data access | Entity Framework Core 10, SQL Server |
| Authentication | ASP.NET Core Identity with roles |
| Patterns | Layered architecture, Repository, Unit of Work, dependency injection, result objects |
| Front end | Bootstrap, jQuery, jQuery Validation |
