using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Configurations
{
    internal class RecruiterNoteConfiguration : IEntityTypeConfiguration<RecruiterNote>
    {
        public void Configure(EntityTypeBuilder<RecruiterNote> builder)
        {
           builder.HasOne(rn => rn.Application)
                .WithMany(a => a.Notes)
                .HasForeignKey(rn => rn.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade); // relation #15
           
            builder.HasOne(rn => rn.Author)
                .WithMany()
                .HasForeignKey(rn => rn.AuthorId)
                .OnDelete(DeleteBehavior.Restrict); // relation #5 
        }

    }
}
