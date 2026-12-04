using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Configurations
{
    internal class CvSkillConfiguration : IEntityTypeConfiguration<CvSkill>
    {
        public void Configure(EntityTypeBuilder<CvSkill> builder)
        {
            //(composite key)
            builder.HasKey(cs => new { cs.CvId, cs.SkillId });

            builder.HasOne(cs => cs.Cv)
                .WithMany(cv => cv.CvSkills)
                .HasForeignKey(cs => cs.CvId)
                .OnDelete(DeleteBehavior.Cascade);// relation #13

            builder.HasOne(cs => cs.Skill)
                .WithMany(s => s.CvSkills)
                .HasForeignKey(cs => cs.SkillId)
                .OnDelete(DeleteBehavior.Restrict); // relation #11
        }
    }
}
