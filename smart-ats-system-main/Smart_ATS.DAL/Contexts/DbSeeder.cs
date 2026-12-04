using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
using Smart_ATS.DAL.Contexts;

namespace SmartATS.DAL.Contexts
{

    /// <summary>
    /// Seeds Identity roles, a default admin account, and the skills dictionary (FR-ADMIN-04 asks for
    /// at least 200 skills on first run — this ships 210, grouped into 12 categories, plus a handful of
    /// common aliases). Call InitializeAsync once at startup, right after the database is migrated.
    ///
    /// In Program.cs:
    ///   using var scope = app.Services.CreateScope();
    ///   await DbInitializer.InitializeAsync(scope.ServiceProvider);
    /// </summary>
    public static class DbInitializer
    {
        private static readonly string[] Roles = { "Candidate", "Recruiter", "Admin" };

        public static async Task InitializeAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<AppDBContext>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            await context.Database.MigrateAsync();

            await SeedRolesAsync(roleManager);
            await SeedAdminAsync(userManager);
            await SeedSkillsAsync(context);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            foreach (var role in Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        private static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager)
        {
            const string adminEmail = "admin@smartats.com";
            if (await userManager.FindByEmailAsync(adminEmail) is not null) return;

            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = "System Admin",
                Role = UserRole.Admin,
                ApprovalStatus = ApprovalStatus.Approved,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // Change this password immediately after the first real login.
            var result = await userManager.CreateAsync(admin, "Admin@12345");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }

        private static async Task SeedSkillsAsync(AppDBContext context)
        {
            if (await context.Skills.AnyAsync()) return; // already seeded, don't duplicate

            var skillsByCategory = new Dictionary<string, string[]>
            {
                ["Programming languages"] = new[]
                {
                "C#", "Java", "Python", "JavaScript", "TypeScript", "C++", "C", "PHP", "Ruby", "Go",
                "Rust", "Swift", "Kotlin", "Dart", "R", "MATLAB", "Scala", "Perl", "Objective-C", "VB.NET"
            },
                ["Frameworks & libraries"] = new[]
                {
                "ASP.NET Core", "ASP.NET MVC", ".NET Core", "Entity Framework Core", "Django", "Flask",
                "FastAPI", "Spring Boot", "Spring Framework", "Express.js", "React", "Angular", "Vue.js",
                "Next.js", "Nuxt.js", "Node.js", "Laravel", "Ruby on Rails", "Blazor", "Xamarin", "Flutter",
                "React Native", "jQuery", "Bootstrap", "Tailwind CSS", "ASP.NET Web API", "gRPC", "GraphQL",
                "REST API Design", "SignalR", "NestJS"
            },
                ["Databases"] = new[]
                {
                "SQL Server", "MySQL", "PostgreSQL", "MongoDB", "SQLite", "Oracle Database", "Redis",
                "Cassandra", "Firebase", "Amazon DynamoDB", "MariaDB", "Elasticsearch", "Neo4j", "CouchDB", "Supabase"
            },
                ["Cloud & DevOps"] = new[]
                {
                "Microsoft Azure", "Amazon Web Services (AWS)", "Google Cloud Platform", "Docker", "Kubernetes",
                "Jenkins", "GitHub Actions", "GitLab CI/CD", "Terraform", "Ansible", "CI/CD Pipelines",
                "Azure DevOps", "Nginx", "Apache HTTP Server", "Linux Administration", "Bash Scripting",
                "PowerShell", "Helm", "Prometheus", "Grafana", "AWS CloudFormation", "Serverless Architecture",
                "Microservices Architecture", "Load Balancing", "Vagrant"
            },
                ["Tools"] = new[]
                {
                "Git", "GitHub", "GitLab", "Bitbucket", "Visual Studio", "Visual Studio Code", "JetBrains Rider",
                "IntelliJ IDEA", "Postman", "Swagger / OpenAPI", "Jira", "Confluence", "Trello", "Slack",
                "Figma", "Adobe XD", "Adobe Photoshop", "Adobe Illustrator", "Unit Testing", "xUnit",
                "NUnit", "MSTest", "Selenium", "Cypress", "SonarQube"
            },
                ["Data & AI"] = new[]
                {
                "Machine Learning", "Deep Learning", "TensorFlow", "PyTorch", "Scikit-learn", "Pandas", "NumPy",
                "Power BI", "Tableau", "Data Analysis", "Data Visualization", "Natural Language Processing",
                "Computer Vision", "ETL Processes", "Apache Spark", "Hadoop", "Data Warehousing", "Statistics",
                "SQL Server Reporting Services (SSRS)", "Advanced Excel"
            },
                ["Mobile"] = new[]
                {
                "Android Development", "iOS Development", "SwiftUI", "Jetpack Compose", "Ionic Framework",
                "Apache Cordova", ".NET MAUI", "App Store Deployment", "Google Play Deployment", "Mobile UI Design"
            },
                ["Soft skills"] = new[]
                {
                "Communication", "Teamwork", "Problem Solving", "Time Management", "Leadership",
                "Critical Thinking", "Adaptability", "Attention to Detail", "Project Management",
                "Agile Methodology", "Scrum", "Kanban", "Presentation Skills", "Negotiation",
                "Conflict Resolution", "Mentoring", "Decision Making", "Creativity", "Work Ethic", "Customer Service"
            },
                ["Security"] = new[]
                {
                "Cybersecurity", "Penetration Testing", "OWASP Top 10", "Network Security", "Information Security",
                "Cryptography", "Ethical Hacking", "Identity and Access Management", "SSL/TLS Configuration",
                "Firewall Configuration"
            },
                ["Design & UX"] = new[]
                {
                "UI Design", "UX Design", "Wireframing", "Prototyping", "Design Systems", "User Research",
                "Accessibility (WCAG)", "Responsive Design", "Design Thinking", "Usability Testing"
            },
                ["Testing & QA"] = new[]
                {
                "Manual Testing", "Automated Testing", "Test Case Design", "Regression Testing",
                "Performance Testing", "Load Testing", "API Testing", "TestNG", "JUnit", "Bug Tracking"
            },
                ["Business & other"] = new[]
                {
                "Business Analysis", "Requirements Gathering", "SQL Query Optimization", "Technical Writing",
                "API Integration", "Localization", "SEO", "Content Management Systems", "WordPress",
                "Salesforce", "SAP", "ERP Systems", "CRM Systems", "Accounting Software", "Marketing Analytics"
            }
            };

            var skillLookup = new Dictionary<string, Skill>(StringComparer.OrdinalIgnoreCase);

            foreach (var (category, names) in skillsByCategory)
            {
                foreach (var name in names)
                {
                    var skill = new Skill { Name = name, Category = category, IsActive = true };
                    context.Skills.Add(skill);
                    skillLookup[name] = skill;
                }
            }

            await context.SaveChangesAsync(); // need the generated Skill ids before adding aliases

            var aliasPairs = new (string Alias, string SkillName)[]
            {
            ("JS", "JavaScript"),
            ("Postgres", "PostgreSQL"),
            ("CSharp", "C#"),
            ("C-Sharp", "C#"),
            ("Node", "Node.js"),
            ("Nodejs", "Node.js"),
            ("K8s", "Kubernetes"),
            ("Mongo", "MongoDB"),
            ("VS Code", "Visual Studio Code"),
            ("MSSQL", "SQL Server"),
            ("Reactjs", "React"),
            ("Vuejs", "Vue.js"),
            ("ASPNET", "ASP.NET Core"),
            ("DotNet", ".NET Core"),
            ("TS", "TypeScript"),
            };

            foreach (var (alias, skillName) in aliasPairs)
            {
                if (skillLookup.TryGetValue(skillName, out var skill))
                    context.SkillAliases.Add(new SkillAlias { SkillId = skill.Id, Alias = alias });
            }

            await context.SaveChangesAsync();
        }
    }
}