using Microsoft.EntityFrameworkCore;
using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
using Smart_ATS.DAL.Repositories.Interfaces;


namespace Smart_ATS.DAL.Repositories.Classes
{
    public class JobRepository : GenericRepository<Job>, IJobRepository
    {
        public JobRepository(AppDBContext context) : base(context) { }

        public async Task<IEnumerable<Job>> GetOpenJobsAsync() =>
            await context.Jobs
                .Where(j => j.Status == JobStatus.Open)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();

        public async Task<IEnumerable<Job>> GetByRecruiterAsync(string recruiterId) =>
            await context.Jobs
                .Where(j => j.RecruiterId == recruiterId)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();

        public async Task<Job?> GetWithSkillsAsync(int jobId) =>
            await context.Jobs
                .Include(j => j.JobSkills)
                    .ThenInclude(js => js.Skill)
                .FirstOrDefaultAsync(j => j.Id == jobId);

        public async Task<bool> IsOwnedByRecruiterAsync(int jobId, string recruiterId) =>
            await context.Jobs.AnyAsync(j => j.Id == jobId && j.RecruiterId == recruiterId);

        public async Task ReplaceSkillsAsync(int jobId, IReadOnlyCollection<JobSkill> skills)
        {
            var wanted = skills
                .GroupBy(s => s.SkillId)
                .ToDictionary(g => g.Key, g => g.First().Type);

            var existing = await context.JobSkills.Where(js => js.JobId == jobId).ToListAsync();
            foreach (var current in existing)
            {
                if (wanted.TryGetValue(current.SkillId, out var type))
                {
                    current.Type = type;
                    wanted.Remove(current.SkillId);
                }
                else
                {
                    context.JobSkills.Remove(current);
                }
            }

            foreach (var (skillId, type) in wanted)
                await context.JobSkills.AddAsync(new JobSkill { JobId = jobId, SkillId = skillId, Type = type });

            await context.SaveChangesAsync();
        }
    }
}

        