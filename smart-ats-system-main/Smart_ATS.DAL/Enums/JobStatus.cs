namespace Smart_ATS.DAL.Enums
{

    /// <summary>Job lifecycle states (FR-JOB-04). Only Open jobs are visible to candidates.</summary>
    public enum JobStatus
    {
        Draft = 0,
        Open = 1,
        Closed = 2,
        Archived = 3
    }
}