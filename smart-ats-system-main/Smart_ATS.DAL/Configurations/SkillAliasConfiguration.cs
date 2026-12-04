using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Configurations
{
    internal class SkillAliasConfiguration : IEntityTypeConfiguration<SkillAlias>
    {
        public void Configure(EntityTypeBuilder<SkillAlias> builder)
        {
            builder.HasIndex(a => a.Alias).IsUnique(); // an alias belongs to exactly one skill, system-wide
            builder.HasOne(a => a.Skill)
                    .WithMany(s => s.Aliases)
                    .HasForeignKey(a => a.SkillId)
                    .OnDelete(DeleteBehavior.Cascade); // relation #12

        } 
    }
}
