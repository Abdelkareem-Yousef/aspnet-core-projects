using Microsoft.EntityFrameworkCore;
using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Repositories.Interfaces;


namespace Smart_ATS.DAL.Repositories.Classes
{
    public class CandidateCvRepository : GenericRepository<CandidateCv>, ICandidateCvRepository
    {

        public CandidateCvRepository(AppDBContext context) : base(context) { }

        public async Task<IEnumerable<CandidateCv>> GetForCandidateAsync(string candidateId) =>
            await context.CandidateCvs
                .Where(cv => cv.CandidateId == candidateId)
                .OrderByDescending(cv => cv.UploadedAt)
                .ToListAsync();

        public async Task<CandidateCv?> GetDefaultAsync(string candidateId) =>
            await   context.CandidateCvs.FirstOrDefaultAsync(cv => cv.CandidateId == candidateId && cv.IsDefault);

        public async Task<CandidateCv?> GetWithSkillsAsync(int cvId) =>
            await context.CandidateCvs
                .Include(cv => cv.CvSkills)
                    .ThenInclude(cs => cs.Skill)
                .FirstOrDefaultAsync(cv => cv.Id == cvId);

        public async Task ClearDefaultAsync(string candidateId)
        {
            var current = await context.CandidateCvs
                .Where(cv => cv.CandidateId == candidateId && cv.IsDefault)
                .ToListAsync();
            foreach (var cv in current) cv.IsDefault = false;
            await context.SaveChangesAsync();
        }

        public async Task AddSkillAsync(CvSkill cvSkill)
        {
            await context.CvSkills.AddAsync(cvSkill);
            await context.SaveChangesAsync();
        }

        public async Task RemoveSkillAsync(int cvId, int skillId)
        {
            var entry = await context.CvSkills.FirstOrDefaultAsync(cs => cs.CvId == cvId && cs.SkillId == skillId);
            if (entry is null) return;

            context.CvSkills.Remove(entry);
            await context.SaveChangesAsync();
        }
    }
    
}
