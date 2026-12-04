using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Configuration
{
    internal class ApplicationConfigration : IEntityTypeConfiguration<Application>
    {

        public void Configure(EntityTypeBuilder<Application> builder)
        {
            // BR-02: one application per (job, candidate) pair — also serves as a lookup index.
            builder.HasIndex(a => new { a.CandidateId, a.JobId }).IsUnique();

            // NFR-PERF-04: the ranking dashboard filters/sorts by job, then by score and stage —
            // this composite index is what that query (≤3s for 500 rows) actually needs. A
            // non-unique index is enough here; BR-02 is already enforced by the unique one above.
            builder.HasIndex(a => new { a.JobId, a.MatchScore, a.Status });

            // relation #3 — Restrict at the DB level on purpose: BR-09 says a deleted candidate's
            // applications are ANONYMIZED, not removed, so the BLL scrubs ApplicationUser's PII
            // fields instead of deleting the row while applications still reference it.
            builder.HasOne(a => a.Candidate)
                .WithMany(c => c.Applications)
                .HasForeignKey(a => a.CandidateId)
                .OnDelete(DeleteBehavior.Restrict); 
           
            builder.HasOne(a => a.Job)
                .WithMany(j => j.Applications)
                .HasForeignKey(a => a.JobId)
                .OnDelete(DeleteBehavior.Restrict); // relation #9
        }
    }
}
