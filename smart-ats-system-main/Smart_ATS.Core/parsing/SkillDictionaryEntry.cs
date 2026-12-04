namespace Smart_ATS.Core.Parsing
{

    /// <summary>
    /// What the parser needs to know about one skill from the dictionary. Built by the BLL from
    /// SmartATS.DAL's Skill + SkillAlias and passed in — Core can't query the database itself.
    /// </summary>
    public class SkillDictionaryEntry
    {
        public string CanonicalName { get; init; } = string.Empty;
        public IReadOnlyCollection<string> Aliases { get; init; } = Array.Empty<string>();
    }
}