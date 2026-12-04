using Smart_ATS.DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.BLL.DTOs
{
    public class ApplicationListItemDto
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string CandidateId { get; set; } = string.Empty;
        public string CandidateName { get; set; } = string.Empty;
        public string CandidateEmail { get; set; } = string.Empty;
        public ApplicationStage Status { get; set; }
        public int MatchScore { get; set; }
        public string MatchLevel { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        /// <summary>True when the job's weights/skills changed after this score was calculated (FR-JOB-06).</summary>
        public bool IsScoreOutdated { get; set; }
    }

    public class ApplicationDetailsDto
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string CandidateId { get; set; } = string.Empty;
        public string CandidateName { get; set; } = string.Empty;
        public string CandidateEmail { get; set; } = string.Empty;
        public string? CandidatePhone { get; set; }

        public ApplicationStage Status { get; set; }
        public int MatchScore { get; set; }
        public MatchReportDto? MatchReport { get; set; }
        public CvSnapshotDto? CvSnapshot { get; set; }
        public bool YearsEdited { get; set; }
        public bool EducationEdited { get; set; }
        public int WeightsVersionUsed { get; set; }
        public bool IsScoreOutdated { get; set; }

        public DateTime SubmittedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public List<StatusHistoryDto> StatusHistory { get; set; } = new();
        /// <summary>Recruiter notes. Always empty when the viewer is the candidate.</summary>
        public List<NoteDto> Notes { get; set; } = new();
        public InterviewDto? Interview { get; set; }

        /// <summary>Stages the current viewer may move this application to (BR-04).</summary>
        public List<ApplicationStage> AllowedNextStages { get; set; } = new();
    }

    public class StatusHistoryDto
    {
        public ApplicationStage FromStatus { get; set; }
        public ApplicationStage ToStatus { get; set; }
        public string? ChangedById { get; set; }
        public DateTime ChangedAt { get; set; }
        public string? Note { get; set; }
        public string? RejectionReason { get; set; }
    }

    public class NoteDto
    {
        public int Id { get; set; }
        public string AuthorId { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class InterviewDto
    {
        public DateTime ScheduledAt { get; set; }
        public InterviewMode Mode { get; set; }
        public string LocationOrLink { get; set; } = string.Empty;
    }

    /// <summary>Candidate applying to a job (Jobs/Apply).</summary>
    public class ApplyRequestDto
    {
        public int JobId { get; set; }

        /// <summary>Which CV to apply with. Null = the candidate's default CV.</summary>
        public int? CvId { get; set; }

        /// <summary>FR-PARSE-09: candidate's correction of the parsed years of experience, if any.</summary>
        [Range(0, 60)]
        public double? CorrectedYears { get; set; }

        /// <summary>FR-PARSE-09: candidate's correction of the parsed education level, if any.</summary>
        public EducationLevel? CorrectedEducation { get; set; }
    }

    public class ChangeStageDto
    {
        public int ApplicationId { get; set; }
        public ApplicationStage NewStage { get; set; }

        [StringLength(1000)]
        public string? Note { get; set; }

        /// <summary>Required when NewStage is Rejected (FR-PIPE-03).</summary>
        [StringLength(1000)]
        public string? RejectionReason { get; set; }
    }

    public class ScheduleInterviewDto
    {
        public int ApplicationId { get; set; }

        [Required]
        public DateTime ScheduledAt { get; set; }

        public InterviewMode Mode { get; set; }

        [Required, StringLength(500)]
        public string LocationOrLink { get; set; } = string.Empty;
    }
}
