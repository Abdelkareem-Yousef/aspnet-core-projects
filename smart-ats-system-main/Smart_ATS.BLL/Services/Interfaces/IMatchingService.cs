using Smart_ATS.BLL.Common;
using Smart_ATS.BLL.DTOs;
using Smart_ATS.DAL.Entities;

namespace Smart_ATS.BLL.Services.Interfaces
{
    /// <summary>Thin wrapper around Core's MatchingEngine: converts DAL entities into Core models and back.</summary>
    public interface IMatchingService
    {
        /// <summary>
        /// "How well do I match this job?" before applying (Jobs/MatchPreview). Uses the given CV, or the
        /// candidate's default CV when cvId is null. Nothing is saved.
        /// </summary>
        Task<ServiceResult<MatchReportDto>> PreviewAsync(int jobId, string candidateId, int? cvId = null);

        /// <summary>Scores a CV snapshot against a job. The job must have JobSkills + Skill loaded.</summary>
        MatchReportDto Calculate(Job jobWithSkills, CvSnapshotDto snapshot);

        /// <summary>Builds the scoring snapshot of a CV (detected skills only). The CV must have CvSkills + Skill loaded.</summary>
        CvSnapshotDto BuildSnapshot(CandidateCv cvWithSkills);
    }
}
