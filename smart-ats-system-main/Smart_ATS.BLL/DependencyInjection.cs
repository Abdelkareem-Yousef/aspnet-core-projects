using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Smart_ATS.BLL.Services.Implementations;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.BLL.Storage;
using Smart_ATS.Core.Matcing;
using Smart_ATS.Core.Parsing;
using Smart_ATS.DAL.Repositories.Classes;
using Smart_ATS.DAL.Repositories.Implementations;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.BLL
{
    public static class DependencyInjection
    {
        /// <summary>
        /// Registers the repositories, the Core engine/parser and every BLL service in one call.
        /// The DbContext and Identity are still registered in Program.cs (they need the connection string
        /// and Identity options). Usage in Program.cs:
        /// <code>
        /// builder.Services.AddSmartAtsBll(
        ///     Path.Combine(builder.Environment.ContentRootPath, "App_Data", "cvs"));
        /// </code>
        /// </summary>
        /// <param name="cvStorageRoot">Folder for uploaded CVs. Keep it OUTSIDE wwwroot (FR-CV-04).</param>
        public static IServiceCollection AddSmartAtsBll(this IServiceCollection services, string cvStorageRoot)
        {
            // ---- DAL repositories (TryAdd: Program.cs may already register some of them) ----
            services.TryAddScoped<IJobRepository, JobRepository>();
            services.TryAddScoped<IApplicationRepository, ApplicationRepository>();
            services.TryAddScoped<ICandidateCvRepository, CandidateCvRepository>();
            services.TryAddScoped<ISkillRepository, SkillRepository>();
            services.TryAddScoped<INotificationRepository, NotificationRepository>();
            services.TryAddScoped<IAuditLogRepository, AuditLogRepository>();

            // ---- Core: stateless and pure, so singletons are fine ----
            services.TryAddSingleton<IMatchingEngine, MatchingEngine>();
            services.TryAddSingleton<ICvParser, CvParser>();

            // ---- CV file storage ----
            services.TryAddSingleton(new CvStorageOptions { RootPath = cvStorageRoot });
            services.TryAddSingleton<ICvFileStorage, CvFileStorage>();

            // ---- BLL services ----
            services.TryAddScoped<IAuditService, AuditService>();
            services.TryAddScoped<INotificationService, NotificationService>();
            services.TryAddScoped<IMatchingService, MatchingService>();
            services.TryAddScoped<ICvService, CvService>();
            services.TryAddScoped<IJobService, JobService>();
            services.TryAddScoped<IApplicationService, ApplicationService>();
            services.TryAddScoped<IAdminService, AdminService>();

            return services;
        }
    }
}
