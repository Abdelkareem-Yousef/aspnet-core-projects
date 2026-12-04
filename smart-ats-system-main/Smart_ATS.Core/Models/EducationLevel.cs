namespace Smart_ATS.Core.Models;

/// <summary>
/// Mirrors SmartATS.DAL.Enums.EducationLevel, duplicated on purpose: SmartATS.Core has zero
/// project references — not even to SmartATS.DAL — so it can't reuse that enum directly.
/// The BLL maps between the two whenever it calls into Core (see SmartATS.Core's README).
/// </summary>
public enum EducationLevel
{
    None = 0,
    HighSchool = 1,
    Diploma = 2,
    Bachelor = 3,
    Master = 4,
    Doctorate = 5
}
