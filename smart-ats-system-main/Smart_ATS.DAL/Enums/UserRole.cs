namespace Smart_ATS.DAL.Enums
{

    /// <summary>
    /// Denormalized role field kept directly on ApplicationUser for quick reads/display, exactly as
    /// listed in SRS §7.1's entity table. [Authorize(Roles = "...")] in the Web layer still relies on
    /// ASP.NET Core Identity's own role claims, which DbInitializer assigns in parallel with this field
    /// (so a user always has both: this enum for business logic, and an Identity role for authorization).
    /// </summary>
    public enum UserRole
    {
        Candidate = 0,
        Recruiter = 1,
        Admin = 2
    }
}