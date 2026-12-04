using Smart_ATS.BLL.Common;
using Smart_ATS.BLL.DTOs;

namespace Smart_ATS.BLL.Services.Interfaces
{
    /// <summary>A candidate's CVs: upload + parse, list, default CV, declared skills, delete, download.</summary>
    public interface ICvService
    {
        /// <summary>
        /// Validates (PDF/DOCX, max 5 MB), parses with Core's CvParser, stores the file outside wwwroot and
        /// saves the detected skills. From a controller: <c>UploadAsync(userId, file.OpenReadStream(), file.FileName, file.ContentType, file.Length)</c>.
        /// </summary>
        Task<ServiceResult<CvUploadResultDto>> UploadAsync(string candidateId, Stream content, string fileName, string contentType, long sizeBytes);

        Task<IReadOnlyList<CandidateCvDto>> GetMyCvsAsync(string candidateId);

        Task<ServiceResult<CandidateCvDto>> GetAsync(int cvId, string candidateId);

        Task<ServiceResult> SetDefaultAsync(int cvId, string candidateId);

        /// <summary>FR-PARSE-08: add a skill the parser missed. Shown on the CV but never scored (BR-07).</summary>
        Task<ServiceResult> AddDeclaredSkillAsync(int cvId, string candidateId, int skillId);

        Task<ServiceResult> RemoveDeclaredSkillAsync(int cvId, string candidateId, int skillId);

        /// <summary>Existing applications keep their own frozen copy, so deleting a CV never affects them.</summary>
        Task<ServiceResult> DeleteAsync(int cvId, string candidateId);

        Task<ServiceResult<CvFileDto>> OpenFileAsync(int cvId, string candidateId);

        /// <summary>Max upload size in bytes, for showing in the upload form.</summary>
        long MaxFileSizeBytes { get; }
    }
}
