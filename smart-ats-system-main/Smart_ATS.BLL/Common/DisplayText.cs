using Smart_ATS.DAL.Enums;

namespace Smart_ATS.BLL.Common
{
    /// <summary>Human-readable labels for enums, so views don't print "InterviewInvited".</summary>
    public static class DisplayText
    {
        public static string ToDisplay(this ApplicationStage stage) => stage switch
        {
            ApplicationStage.Submitted => "Submitted",
            ApplicationStage.UnderReview => "Under review",
            ApplicationStage.Shortlisted => "Shortlisted",
            ApplicationStage.InterviewInvited => "Interview invited",
            ApplicationStage.Interviewed => "Interviewed",
            ApplicationStage.Accepted => "Accepted",
            ApplicationStage.Rejected => "Rejected",
            ApplicationStage.Withdrawn => "Withdrawn",
            _ => stage.ToString()
        };

        public static string ToDisplay(this EducationLevel level) => level switch
        {
            EducationLevel.None => "Not specified",
            EducationLevel.HighSchool => "High school",
            EducationLevel.Diploma => "Diploma",
            EducationLevel.Bachelor => "Bachelor's degree",
            EducationLevel.Master => "Master's degree",
            EducationLevel.Doctorate => "Doctorate (PhD)",
            _ => level.ToString()
        };

        public static string ToDisplay(this EmploymentType type) => type switch
        {
            EmploymentType.FullTime => "Full-time",
            EmploymentType.PartTime => "Part-time",
            EmploymentType.Remote => "Remote",
            _ => type.ToString()
        };
    }
}
