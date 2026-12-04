using Smart_ATS.DAL.Enums;
using System.ComponentModel.DataAnnotations;
namespace Smart_ATS.DAL.Entities
{
    public class Job
    {
        public int Id { get; set; }

        public string RecruiterId { get; set; } = string.Empty;
        public ApplicationUser Recruiter { get; set; } = null!;

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public EmploymentType EmploymentType { get; set; }

        public int MinYearsExperience { get; set; }
        public EducationLevel MinEducationLevel { get; set; }

        public JobStatus Status { get; set; } = JobStatus.Draft;
        public DateTime ClosingDate { get; set; }

        // Matching weights — must total 100 (BR-01); validated in the BLL, not here.
        public int WeightRequired { get; set; } = 50;
        public int WeightPreferred { get; set; } = 15;
        public int WeightExperience { get; set; } = 25;
        public int WeightEducation { get; set; } = 10;

        /// <summary>Bumped whenever weights/skills change on a job that already has applications (FR-JOB-06).</summary>
        public int WeightsVersion { get; set; } = 1;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<JobSkill> JobSkills { get; set; } = new List<JobSkill>();
        public ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}
