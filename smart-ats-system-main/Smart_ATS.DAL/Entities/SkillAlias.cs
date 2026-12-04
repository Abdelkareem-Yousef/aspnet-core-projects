namespace Smart_ATS.DAL.Entities
{
    public class SkillAlias
    {
        public int Id { get; set; }
        public int SkillId { get; set; }
        public Skill Skill { get; set; } = null!;
        public string Alias { get; set; } = string.Empty;
    }
}
