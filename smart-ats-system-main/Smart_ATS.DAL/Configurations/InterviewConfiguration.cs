using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Configurations
{
    internal class InterviewConfiguration : IEntityTypeConfiguration<Interview>
    {

        public void Configure(EntityTypeBuilder<Interview> builder)
        {
            //(one-to-one with Application)
            builder.HasOne(i => i.Application)
                .WithOne(a => a.Interview)
                .HasForeignKey<Interview>(i => i.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade); // relation #16
        }
    }
}
