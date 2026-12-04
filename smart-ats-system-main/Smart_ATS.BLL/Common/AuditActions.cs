namespace Smart_ATS.BLL.Common
{
    /// <summary>Fixed action names written to the audit log (BR-10), so searching by action is reliable.</summary>
    public static class AuditActions
    {
        public const string CvUploaded = "CV.Uploaded";
        public const string CvDeleted = "CV.Deleted";

        public const string JobCreated = "Job.Created";
        public const string JobUpdated = "Job.Updated";
        public const string JobWeightsChanged = "Job.WeightsChanged";
        public const string JobPublished = "Job.Published";
        public const string JobClosed = "Job.Closed";
        public const string JobArchived = "Job.Archived";

        public const string ApplicationSubmitted = "Application.Submitted";
        public const string ApplicationStageChanged = "Application.StageChanged";
        public const string ApplicationWithdrawn = "Application.Withdrawn";
        public const string ApplicationScoreRecomputed = "Application.ScoreRecomputed";
        public const string InterviewScheduled = "Interview.Scheduled";
        public const string NoteAdded = "Note.Added";

        public const string RecruiterApproved = "Recruiter.Approved";
        public const string RecruiterRejected = "Recruiter.Rejected";
        public const string UserActivated = "User.Activated";
        public const string UserDeactivated = "User.Deactivated";

        public const string SkillAdded = "Skill.Added";
        public const string SkillAliasAdded = "Skill.AliasAdded";
        public const string SkillActivated = "Skill.Activated";
        public const string SkillDeactivated = "Skill.Deactivated";
    }
}
