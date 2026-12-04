using Smart_ATS.BLL.Common;
using Smart_ATS.BLL.DTOs;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.BLL.Storage;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.BLL.Services.Implementations
{
    public class ApplicationService : IApplicationService
    {
        /// <summary>
        /// BR-04: the pipeline a RECRUITER can move an application through. Accepted, Rejected and
        /// Withdrawn are terminal. Withdrawn is only reachable by the candidate (see WithdrawAsync).
        /// </summary>
        private static readonly Dictionary<ApplicationStage, ApplicationStage[]> RecruiterTransitions = new()
        {
            [ApplicationStage.Submitted] = new[] { ApplicationStage.UnderReview, ApplicationStage.Rejected },
            [ApplicationStage.UnderReview] = new[] { ApplicationStage.Shortlisted, ApplicationStage.Rejected },
            [ApplicationStage.Shortlisted] = new[] { ApplicationStage.InterviewInvited, ApplicationStage.Rejected },
            [ApplicationStage.InterviewInvited] = new[] { ApplicationStage.Interviewed, ApplicationStage.Rejected },
            [ApplicationStage.Interviewed] = new[] { ApplicationStage.Accepted, ApplicationStage.Rejected },
            [ApplicationStage.Accepted] = Array.Empty<ApplicationStage>(),
            [ApplicationStage.Rejected] = Array.Empty<ApplicationStage>(),
            [ApplicationStage.Withdrawn] = Array.Empty<ApplicationStage>(),
        };

        private static readonly HashSet<ApplicationStage> TerminalStages = new()
        {
            ApplicationStage.Accepted, ApplicationStage.Rejected, ApplicationStage.Withdrawn
        };

        private readonly IApplicationRepository _applicationRepo;
        private readonly IJobRepository _jobRepo;
        private readonly ICandidateCvRepository _cvRepo;
        private readonly IMatchingService _matching;
        private readonly ICvFileStorage _storage;
        private readonly INotificationService _notifications;
        private readonly IAuditService _audit;

        public ApplicationService(IApplicationRepository applicationRepo, IJobRepository jobRepo, ICandidateCvRepository cvRepo,
            IMatchingService matching, ICvFileStorage storage, INotificationService notifications, IAuditService audit)
        {
            _applicationRepo = applicationRepo;
            _jobRepo = jobRepo;
            _cvRepo = cvRepo;
            _matching = matching;
            _storage = storage;
            _notifications = notifications;
            _audit = audit;
        }

        public IReadOnlyList<ApplicationStage> GetAllowedNextStages(ApplicationStage current) =>
            RecruiterTransitions.TryGetValue(current, out var next) ? next : Array.Empty<ApplicationStage>();

        // ================= Candidate =================

        public async Task<ServiceResult<int>> ApplyAsync(string candidateId, ApplyRequestDto request)
        {
            var job = await _jobRepo.GetWithSkillsAsync(request.JobId);
            if (job is null || !JobService.IsAcceptingApplications(job))
                return ServiceResult<int>.Failure("This job is not accepting applications.");

            // BR-02: one application per candidate per job.
            if (await _applicationRepo.ExistsAsync(job.Id, candidateId))
                return ServiceResult<int>.Failure("You have already applied to this job.");

            CandidateCv? cv;
            if (request.CvId.HasValue)
            {
                cv = await _cvRepo.GetWithSkillsAsync(request.CvId.Value);
            }
            else
            {
                var defaultCv = await _cvRepo.GetDefaultAsync(candidateId);
                cv = defaultCv is null ? null : await _cvRepo.GetWithSkillsAsync(defaultCv.Id);
            }
            if (cv is null || cv.CandidateId != candidateId)
                return ServiceResult<int>.Failure("Please upload a CV before applying.");

            // ---- Freeze the extracted data (with the candidate's corrections, FR-PARSE-09) ----
            var snapshot = _matching.BuildSnapshot(cv);

            var yearsEdited = false;
            if (request.CorrectedYears.HasValue)
            {
                if (request.CorrectedYears.Value < 0 || request.CorrectedYears.Value > 60)
                    return ServiceResult<int>.Failure("Years of experience must be between 0 and 60.");
                var corrected = Math.Round(request.CorrectedYears.Value, 1);
                yearsEdited = Math.Abs(corrected - snapshot.YearsOfExperience) > 0.0001;
                snapshot.YearsOfExperience = corrected;
            }

            var educationEdited = false;
            if (request.CorrectedEducation.HasValue)
            {
                if (!Enum.IsDefined(request.CorrectedEducation.Value))
                    return ServiceResult<int>.Failure("Invalid education level.");
                educationEdited = request.CorrectedEducation.Value != snapshot.EducationLevel;
                snapshot.EducationLevel = request.CorrectedEducation.Value;
            }

            // ---- Score once, at submission (BR-06) ----
            var report = _matching.Calculate(job, snapshot);

            // ---- Frozen copy of the CV file, so later CV edits/deletes don't change what was submitted ----
            string snapshotFile;
            try
            {
                snapshotFile = await _storage.CopyAsync(cv.StoredFileName);
            }
            catch (FileNotFoundException)
            {
                return ServiceResult<int>.Failure("Your CV file is missing on the server. Please upload it again.");
            }

            var now = DateTime.UtcNow;
            var application = new Application
            {
                JobId = job.Id,
                CandidateId = candidateId,
                CvSnapshotFile = snapshotFile,
                CvSnapshotData = JsonDefaults.Serialize(snapshot),
                Status = ApplicationStage.Submitted,
                MatchScore = report.Score ?? 0,
                MatchReport = JsonDefaults.Serialize(report),
                WeightsVersionUsed = job.WeightsVersion,
                YearsEdited = yearsEdited,
                EducationEdited = educationEdited,
                SubmittedAt = now,
                UpdatedAt = now,
                StatusHistory = new List<ApplicationStatusHistory>
                {
                    new()
                    {
                        FromStatus = ApplicationStage.Submitted,
                        ToStatus = ApplicationStage.Submitted,
                        ChangedById = candidateId,
                        ChangedAt = now,
                        Note = "Application submitted."
                    }
                }
            };

            try
            {
                await _applicationRepo.Addasync(application);
            }
            catch
            {
                _storage.Delete(snapshotFile);
                throw;
            }

            await _audit.LogAsync(candidateId, AuditActions.ApplicationSubmitted, nameof(Application), application.Id.ToString(),
                $"Job {job.Id}; score {(report.Score?.ToString() ?? "undetermined")}");
            await _notifications.NotifyAsync(job.RecruiterId,
                $"New application for \"{job.Title}\".", $"/Applications/Details/{application.Id}");

            return ServiceResult<int>.Success(application.Id);
        }

        public async Task<IReadOnlyList<ApplicationListItemDto>> GetMyApplicationsAsync(string candidateId)
        {
            var apps = await _applicationRepo.GetForCandidateAsync(candidateId);
            return apps.Select(a => ToListItem(a, a.Job?.Title ?? string.Empty, a.Job?.WeightsVersion ?? a.WeightsVersionUsed)).ToList();
        }

        public async Task<ServiceResult> WithdrawAsync(int applicationId, string candidateId)
        {
            var app = await _applicationRepo.GetDetailsAsync(applicationId);
            if (app is null || app.CandidateId != candidateId)
                return ServiceResult.Failure("Application not found.");
            if (TerminalStages.Contains(app.Status))
                return ServiceResult.Failure($"This application is already {app.Status.ToDisplay().ToLowerInvariant()}.");

            await MoveToStageAsync(app, ApplicationStage.Withdrawn, candidateId, "Withdrawn by the candidate.", null);

            await _audit.LogAsync(candidateId, AuditActions.ApplicationWithdrawn, nameof(Application), app.Id.ToString());
            await _notifications.NotifyAsync(app.Job.RecruiterId,
                $"A candidate withdrew their application for \"{app.Job.Title}\".", $"/Applications/Details/{app.Id}");

            return ServiceResult.Success();
        }

        // ================= Recruiter =================

        public async Task<ServiceResult<IReadOnlyList<ApplicationListItemDto>>> GetRankedForJobAsync(int jobId, string recruiterId)
        {
            var job = await _jobRepo.GetByIdAsync(jobId);
            if (job is null || job.RecruiterId != recruiterId)
                return ServiceResult<IReadOnlyList<ApplicationListItemDto>>.Failure("Job not found.");

            var apps = await _applicationRepo.GetForJobAsync(jobId);

            // Highest score first; "undetermined" scores go last; ties broken by who applied first.
            var items = apps
                .Select(a => ToListItem(a, job.Title, job.WeightsVersion))
                .OrderBy(i => i.MatchLevel == "Undetermined" ? 1 : 0)
                .ThenByDescending(i => i.MatchScore)
                .ThenBy(i => i.SubmittedAt)
                .ToList();

            return ServiceResult<IReadOnlyList<ApplicationListItemDto>>.Success(items);
        }

        public async Task<ServiceResult> ChangeStageAsync(string recruiterId, ChangeStageDto dto)
        {
            var app = await _applicationRepo.GetDetailsAsync(dto.ApplicationId);
            if (app is null || app.Job.RecruiterId != recruiterId)
                return ServiceResult.Failure("Application not found.");

            if (!GetAllowedNextStages(app.Status).Contains(dto.NewStage))
                return ServiceResult.Failure(
                    $"An application can't move from \"{app.Status.ToDisplay()}\" to \"{dto.NewStage.ToDisplay()}\".");

            if (dto.NewStage == ApplicationStage.Rejected && string.IsNullOrWhiteSpace(dto.RejectionReason))
                return ServiceResult.Failure("Please give a reason for the rejection.");

            if (dto.NewStage == ApplicationStage.InterviewInvited && app.Interview is null)
                return ServiceResult.Failure("Schedule the interview to invite the candidate.");

            var from = app.Status;
            await MoveToStageAsync(app, dto.NewStage, recruiterId, dto.Note?.Trim(),
                dto.NewStage == ApplicationStage.Rejected ? dto.RejectionReason!.Trim() : null);

            await _audit.LogAsync(recruiterId, AuditActions.ApplicationStageChanged, nameof(Application), app.Id.ToString(),
                $"{from} -> {dto.NewStage}");
            await _notifications.NotifyAsync(app.CandidateId,
                $"Your application for \"{app.Job.Title}\" is now: {dto.NewStage.ToDisplay()}.", $"/Applications/Details/{app.Id}");

            return ServiceResult.Success();
        }

        public async Task<ServiceResult> ScheduleInterviewAsync(string recruiterId, ScheduleInterviewDto dto)
        {
            var app = await _applicationRepo.GetDetailsAsync(dto.ApplicationId);
            if (app is null || app.Job.RecruiterId != recruiterId)
                return ServiceResult.Failure("Application not found.");

            if (app.Status != ApplicationStage.Shortlisted && app.Status != ApplicationStage.InterviewInvited)
                return ServiceResult.Failure("Only shortlisted candidates can be invited to an interview.");

            if (dto.ScheduledAt <= DateTime.Now)
                return ServiceResult.Failure("The interview must be scheduled in the future.");

            var location = dto.LocationOrLink?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(location))
                return ServiceResult.Failure(dto.Mode == InterviewMode.Remote ? "Enter the meeting link." : "Enter the interview address.");

            if (dto.Mode == InterviewMode.Remote &&
                !(Uri.TryCreate(location, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)))
                return ServiceResult.Failure("The meeting link must be a full web address, e.g. https://meet.example.com/abc.");

            var isReschedule = app.Interview is not null;

            await _applicationRepo.SetInterviewAsync(new Interview
            {
                ApplicationId = app.Id,
                ScheduledAt = dto.ScheduledAt,
                Mode = dto.Mode,
                LocationOrLink = location
            });

            if (app.Status == ApplicationStage.Shortlisted)
                await MoveToStageAsync(app, ApplicationStage.InterviewInvited, recruiterId, "Interview scheduled.", null);

            await _audit.LogAsync(recruiterId, AuditActions.InterviewScheduled, nameof(Application), app.Id.ToString(),
                $"{dto.Mode} on {dto.ScheduledAt:yyyy-MM-dd HH:mm}{(isReschedule ? " (rescheduled)" : "")}");
            await _notifications.NotifyAsync(app.CandidateId,
                $"{(isReschedule ? "Your interview was rescheduled" : "You're invited to an interview")} for \"{app.Job.Title}\" on {dto.ScheduledAt:dddd, d MMM yyyy 'at' HH:mm}.",
                $"/Applications/Details/{app.Id}");

            return ServiceResult.Success();
        }

        public async Task<ServiceResult> AddNoteAsync(int applicationId, string recruiterId, string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return ServiceResult.Failure("The note is empty.");
            if (text.Length > 2000)
                return ServiceResult.Failure("Notes can be at most 2000 characters.");

            var app = await _applicationRepo.GetDetailsAsync(applicationId);
            if (app is null || app.Job.RecruiterId != recruiterId)
                return ServiceResult.Failure("Application not found.");

            await _applicationRepo.AddNoteAsync(new RecruiterNote
            {
                ApplicationId = app.Id,
                AuthorId = recruiterId,
                Text = text.Trim(),
                CreatedAt = DateTime.UtcNow
            });

            await _audit.LogAsync(recruiterId, AuditActions.NoteAdded, nameof(Application), app.Id.ToString());
            return ServiceResult.Success();
        }

        public async Task<ServiceResult<MatchReportDto>> RecomputeScoreAsync(int applicationId, string recruiterId)
        {
            var app = await _applicationRepo.GetDetailsAsync(applicationId);
            if (app is null || app.Job.RecruiterId != recruiterId)
                return ServiceResult<MatchReportDto>.Failure("Application not found.");

            var snapshot = JsonDefaults.Deserialize<CvSnapshotDto>(app.CvSnapshotData);
            if (snapshot is null)
                return ServiceResult<MatchReportDto>.Failure("The saved CV data for this application could not be read.");

            var job = await _jobRepo.GetWithSkillsAsync(app.JobId);
            if (job is null)
                return ServiceResult<MatchReportDto>.Failure("Job not found.");

            var oldScore = app.MatchScore;
            var report = _matching.Calculate(job, snapshot);

            app.MatchScore = report.Score ?? 0;
            app.MatchReport = JsonDefaults.Serialize(report);
            app.WeightsVersionUsed = job.WeightsVersion;
            app.UpdatedAt = DateTime.UtcNow;
            await _applicationRepo.Updateasync(app);

            await _audit.LogAsync(recruiterId, AuditActions.ApplicationScoreRecomputed, nameof(Application), app.Id.ToString(),
                $"{oldScore} -> {(report.Score?.ToString() ?? "undetermined")} (weights v{job.WeightsVersion})");

            return ServiceResult<MatchReportDto>.Success(report);
        }

        // ================= Shared =================

        public async Task<ServiceResult<ApplicationDetailsDto>> GetDetailsAsync(int applicationId, string userId, bool isAdmin = false)
        {
            var app = await _applicationRepo.GetDetailsAsync(applicationId);
            if (app is null)
                return ServiceResult<ApplicationDetailsDto>.Failure("Application not found.");

            var isCandidate = app.CandidateId == userId;
            var isOwnerRecruiter = app.Job.RecruiterId == userId;
            if (!isCandidate && !isOwnerRecruiter && !isAdmin)
                return ServiceResult<ApplicationDetailsDto>.Failure("Application not found.");

            var dto = new ApplicationDetailsDto
            {
                Id = app.Id,
                JobId = app.JobId,
                JobTitle = app.Job.Title,
                CandidateId = app.CandidateId,
                CandidateName = app.Candidate?.FullName ?? string.Empty,
                CandidateEmail = app.Candidate?.Email ?? string.Empty,
                CandidatePhone = app.Candidate?.PhoneNumber,
                Status = app.Status,
                MatchScore = app.MatchScore,
                MatchReport = JsonDefaults.Deserialize<MatchReportDto>(app.MatchReport),
                CvSnapshot = JsonDefaults.Deserialize<CvSnapshotDto>(app.CvSnapshotData),
                YearsEdited = app.YearsEdited,
                EducationEdited = app.EducationEdited,
                WeightsVersionUsed = app.WeightsVersionUsed,
                IsScoreOutdated = app.WeightsVersionUsed < app.Job.WeightsVersion,
                SubmittedAt = app.SubmittedAt,
                UpdatedAt = app.UpdatedAt,
                StatusHistory = app.StatusHistory
                    .OrderByDescending(h => h.ChangedAt)
                    .Select(h => new StatusHistoryDto
                    {
                        FromStatus = h.FromStatus,
                        ToStatus = h.ToStatus,
                        ChangedById = h.ChangedById,
                        ChangedAt = h.ChangedAt,
                        Note = h.Note,
                        // Rejection reasons are internal to the hiring team.
                        RejectionReason = isCandidate ? null : h.RejectionReason
                    }).ToList(),
                Notes = isCandidate
                    ? new List<NoteDto>()
                    : app.Notes.OrderByDescending(n => n.CreatedAt).Select(n => new NoteDto
                    {
                        Id = n.Id,
                        AuthorId = n.AuthorId,
                        Text = n.Text,
                        CreatedAt = n.CreatedAt
                    }).ToList(),
                Interview = app.Interview is null ? null : new InterviewDto
                {
                    ScheduledAt = app.Interview.ScheduledAt,
                    Mode = app.Interview.Mode,
                    LocationOrLink = app.Interview.LocationOrLink
                },
                AllowedNextStages = isOwnerRecruiter
                    ? GetAllowedNextStages(app.Status).ToList()
                    : (isCandidate && !TerminalStages.Contains(app.Status)
                        ? new List<ApplicationStage> { ApplicationStage.Withdrawn }
                        : new List<ApplicationStage>())
            };

            return ServiceResult<ApplicationDetailsDto>.Success(dto);
        }

        public async Task<ServiceResult<CvFileDto>> OpenCvSnapshotAsync(int applicationId, string userId, bool isAdmin = false)
        {
            var app = await _applicationRepo.GetDetailsAsync(applicationId);
            if (app is null || (app.CandidateId != userId && app.Job.RecruiterId != userId && !isAdmin))
                return ServiceResult<CvFileDto>.Failure("Application not found.");

            var stream = _storage.Open(app.CvSnapshotFile);
            if (stream is null)
                return ServiceResult<CvFileDto>.Failure("The CV file for this application is missing on the server.");

            var snapshot = JsonDefaults.Deserialize<CvSnapshotDto>(app.CvSnapshotData);
            var extension = Path.GetExtension(app.CvSnapshotFile).ToLowerInvariant();

            return ServiceResult<CvFileDto>.Success(new CvFileDto
            {
                Content = stream,
                ContentType = extension == ".pdf"
                    ? "application/pdf"
                    : "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                FileName = string.IsNullOrWhiteSpace(snapshot?.OriginalFileName) ? $"cv{extension}" : snapshot!.OriginalFileName
            });
        }

        // ================= Helpers =================

        /// <summary>Changes the stage and appends the history row (history is append-only, BR-10).</summary>
        private async Task MoveToStageAsync(Application app, ApplicationStage to, string changedById, string? note, string? rejectionReason)
        {
            var from = app.Status;
            var now = DateTime.UtcNow;

            app.Status = to;
            app.UpdatedAt = now;
            await _applicationRepo.Updateasync(app);

            await _applicationRepo.AddStatusHistoryAsync(new ApplicationStatusHistory
            {
                ApplicationId = app.Id,
                FromStatus = from,
                ToStatus = to,
                ChangedById = changedById,
                ChangedAt = now,
                Note = string.IsNullOrWhiteSpace(note) ? null : note,
                RejectionReason = rejectionReason
            });
        }

        private static ApplicationListItemDto ToListItem(Application a, string jobTitle, int currentWeightsVersion)
        {
            var report = JsonDefaults.Deserialize<MatchReportDto>(a.MatchReport);
            return new ApplicationListItemDto
            {
                Id = a.Id,
                JobId = a.JobId,
                JobTitle = jobTitle,
                CandidateId = a.CandidateId,
                CandidateName = a.Candidate?.FullName ?? string.Empty,
                CandidateEmail = a.Candidate?.Email ?? string.Empty,
                Status = a.Status,
                MatchScore = a.MatchScore,
                MatchLevel = report?.MatchLevel ?? string.Empty,
                SubmittedAt = a.SubmittedAt,
                UpdatedAt = a.UpdatedAt,
                IsScoreOutdated = a.WeightsVersionUsed < currentWeightsVersion
            };
        }
    }
}
