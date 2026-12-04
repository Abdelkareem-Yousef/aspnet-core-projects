using CoreEducation = Smart_ATS.Core.Models.EducationLevel;
using DalEducation = Smart_ATS.DAL.Enums.EducationLevel;

namespace Smart_ATS.BLL.Mapping
{
    /// <summary>
    /// Core duplicates the EducationLevel enum on purpose (it has zero project references), so the
    /// BLL is the one place that converts between the two. Both enums use the same numeric values.
    /// </summary>
    internal static class EnumMapper
    {
        public static CoreEducation ToCore(this DalEducation level) =>
            Enum.IsDefined(typeof(CoreEducation), (int)level) ? (CoreEducation)(int)level : CoreEducation.None;

        public static DalEducation ToDal(this CoreEducation level) =>
            Enum.IsDefined(typeof(DalEducation), (int)level) ? (DalEducation)(int)level : DalEducation.None;
    }
}
