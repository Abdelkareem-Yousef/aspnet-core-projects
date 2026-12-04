namespace Smart_ATS.DAL.Enums
{

    /// <summary>
    /// Only meaningful for Recruiter accounts (FR-AUTH-02). Candidates and Admins are always
    /// Approved by default — they never go through this gate.
    /// </summary>
    public enum ApprovalStatus
    {
        Approved = 0,
        Pending = 1,
        Rejected = 2
    }
}