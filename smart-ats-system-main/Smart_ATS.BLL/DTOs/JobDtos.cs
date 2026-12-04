using Smart_ATS.DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.BLL.DTOs
{
    /// <summary>One row in a job list (public open-jobs list or the recruiter's own jobs).</summary>
    public class JobListItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public EmploymentType EmploymentType { get; set; }
        public JobStatus Status { get; set; }
        public DateTime ClosingDate { get; set; }
        public DateTime CreatedAt { get; set; }
        /// <summary>Filled only for the recruiter's own list.</summary>
        public int ApplicationsCount { get; set; }
    }

    public class JobDetailsDto
    {
        public int Id { get; set; }
        public string RecruiterId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public EmploymentType EmploymentType { get; set; }
        public int MinYearsExperience { get; set; }
        public EducationLevel MinEducationLevel { get; set; }
        public JobStatus Status { get; set; }
        public DateTime ClosingDate { get; set; }

        public int WeightRequired { get; set; }
        public int WeightPreferred { get; set; }
        public int WeightExperience { get; set; }
        public int WeightEducation { get; set; }
        public int WeightsVersion { get; set; }

        public List<string> RequiredSkills { get; set; } = new();
        public List<string> PreferredSkills { get; set; } = new();

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public bool IsAcceptingApplications { get; set; }
    }

    /// <summary>The create/edit job form (Recruiter/JobForm). Id = 0 means a new job.</summary>
    public class JobEditDto
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(5000)]
        public string Description { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string Location { get; set; } = string.Empty;

        [Display(Name = "Employment type")]
        public EmploymentType EmploymentType { get; set; }

        [Range(0, 50)]
        [Display(Name = "Minimum years of experience")]
        public int MinYearsExperience { get; set; }

        [Display(Name = "Minimum education")]
        public EducationLevel MinEducationLevel { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Closing date")]
        public DateTime ClosingDate { get; set; } = DateTime.UtcNow.Date.AddDays(30);

        [Range(0, 100)] [Display(Name = "Required skills weight")]
        public int WeightRequired { get; set; } = 50;

        [Range(0, 100)] [Display(Name = "Preferred skills weight")]
        public int WeightPreferred { get; set; } = 15;

        [Range(0, 100)] [Display(Name = "Experience weight")]
        public int WeightExperience { get; set; } = 25;

        [Range(0, 100)] [Display(Name = "Education weight")]
        public int WeightEducation { get; set; } = 10;

        [Display(Name = "Required skills")]
        public List<int> RequiredSkillIds { get; set; } = new();

        [Display(Name = "Preferred skills")]
        public List<int> PreferredSkillIds { get; set; } = new();

        /// <summary>On create: publish straight away (Open) instead of saving as Draft.</summary>
        [Display(Name = "Publish now")]
        public bool PublishNow { get; set; }

        /// <summary>Read-only info for the form: true when the job already has applications (FR-JOB-06 warning).</summary>
        public bool HasApplications { get; set; }
    }
}
