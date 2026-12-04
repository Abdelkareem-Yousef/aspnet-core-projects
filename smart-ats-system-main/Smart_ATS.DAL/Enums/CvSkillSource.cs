namespace Smart_ATS.DAL.Enums
{

    /// <summary>
    /// Detected = found by the parser in the CV text and counts toward the match score.
    /// Declared = added manually by the candidate; never counts toward the score (BR-07 / FR-PARSE-08).
    /// </summary>
    public enum CvSkillSource
    {
        Detected = 0,
        Declared = 1
    }
}