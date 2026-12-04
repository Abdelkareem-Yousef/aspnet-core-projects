using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Configurations
{
    internal class CandidateCvConfiguration : IEntityTypeConfiguration<CandidateCv>
    {
        public void Configure(EntityTypeBuilder<CandidateCv> builder)
        {
            builder.HasOne(cv => cv.Candidate)
                .WithMany(u => u.Cvs)
                .HasForeignKey(cv => cv.CandidateId)
                .OnDelete(DeleteBehavior.Cascade); // relation #1
        }
    }
}
