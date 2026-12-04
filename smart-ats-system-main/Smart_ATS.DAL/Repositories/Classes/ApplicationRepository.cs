using Microsoft.EntityFrameworkCore;
using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.DAL.Repositories.Classes
{

    public class ApplicationRepository : GenericRepository<Application>, IApplicationRepository
    {
        public ApplicationRepository(AppDBContext context) : base(context) { }

        public async Task<Application?> GetDetailsAsync(int applicationId) =>
            await context.Applications
                .Include(a => a.Job)
                .Include(a => a.Candidate)
                .Include(a => a.StatusHistory.OrderByDescending(h => h.ChangedAt))
                .Include(a => a.Notes.OrderByDescending(n => n.CreatedAt))
                .Include(a => a.Interview)
                .FirstOrDefaultAsync(a => a.Id == applicationId);

        public async Task<IEnumerable<Application>> GetForJobAsync(int jobId) =>
            await context.Applications
                .Include(a => a.Candidate)
                .Where(a => a.JobId == jobId)
                .OrderByDescending(a => a.MatchScore)
                .ToListAsync();

        public async Task<IEnumerable<Application>> GetForCandidateAsync(string candidateId) =>
            await context.Applications
                .Include(a => a.Job)
                .Where(a => a.CandidateId == candidateId)
                .OrderByDescending(a => a.SubmittedAt)
                .ToListAsync();

        public async Task<bool> ExistsAsync(int jobId, string candidateId) =>
            await context.Applications.AnyAsync(a => a.JobId == jobId && a.CandidateId == candidateId);

        public async Task AddStatusHistoryAsync(ApplicationStatusHistory history)
        {
            await context.ApplicationStatusHistories.AddAsync(history);
            await context.SaveChangesAsync();
        }

        public async Task AddNoteAsync(RecruiterNote note)
        {
            await context.RecruiterNotes.AddAsync(note);
            await context.SaveChangesAsync();
        }

        public async Task SetInterviewAsync(Interview interview)
        {
            var existing = await context.Interviews.FirstOrDefaultAsync(i => i.ApplicationId == interview.ApplicationId);
            if (existing is null)
            {
                await context.Interviews.AddAsync(interview);
            }
            else
            {
                existing.ScheduledAt = interview.ScheduledAt;
                existing.Mode = interview.Mode;
                existing.LocationOrLink = interview.LocationOrLink;
            }
            await context.SaveChangesAsync();
        }
    }
}
