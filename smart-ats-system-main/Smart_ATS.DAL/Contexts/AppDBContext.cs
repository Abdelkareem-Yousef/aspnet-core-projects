using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Contexts
{
    public class AppDBContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Job> Jobs => Set<Job>();
        public DbSet<JobSkill> JobSkills => Set<JobSkill>();
        public DbSet<Application> Applications => Set<Application>();
        public DbSet<ApplicationStatusHistory> ApplicationStatusHistories => Set<ApplicationStatusHistory>();
        public DbSet<Skill> Skills => Set<Skill>();
        public DbSet<SkillAlias> SkillAliases => Set<SkillAlias>();
        public DbSet<Interview> Interviews => Set<Interview>();
        public DbSet<RecruiterNote> RecruiterNotes => Set<RecruiterNote>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<CvSkill> CvSkills => Set<CvSkill>();
        public DbSet<CandidateCv> CandidateCvs => Set<CandidateCv>();



        public AppDBContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDBContext).Assembly);
        }


    }
}
