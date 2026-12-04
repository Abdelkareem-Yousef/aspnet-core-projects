using System.ComponentModel.DataAnnotations;
namespace Smart_ATS.DAL.Entities
{
    public class Skill
    {
        public int Id { get; set; }

        /// <summary>The canonical, approved name shown everywhere (e.g. "JavaScript").</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>e.g. "Programming languages", "Frameworks", "Databases", "Tools" (FR-ADMIN-03).</summary>
        public string Category { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public ICollection<SkillAlias> Aliases { get; set; } = new List<SkillAlias>();
        public ICollection<JobSkill> JobSkills { get; set; } = new List<JobSkill>();
        public ICollection<CvSkill> CvSkills { get; set; } = new List<CvSkill>();
    }
}
