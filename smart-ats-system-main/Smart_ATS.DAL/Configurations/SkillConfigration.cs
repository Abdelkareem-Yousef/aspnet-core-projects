using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_ATS.DAL.Entities;
namespace Smart_ATS.DAL.Configurations
{
    internal class SkillConfigration : IEntityTypeConfiguration<Skill>
    {
        public void Configure(EntityTypeBuilder<Skill> builder)
        {
            builder.HasIndex(s => s.Name)
                .IsUnique();


        }   
    }
}
