namespace Smart_ATS.DAL.Enums
{

    /// <summary>
    /// Application pipeline stages (SRS §4.7). Transitions between them are enforced in the BLL
    /// (BR-04), never here in the DAL. Accepted, Rejected and Withdrawn are terminal stages.
    /// </summary>
    public enum ApplicationStage
    {
        Submitted = 0,
        UnderReview = 1,
        Shortlisted = 2,
        InterviewInvited = 3,
        Interviewed = 4,
        Accepted = 5,
        Rejected = 6,
        Withdrawn = 7
    }
}