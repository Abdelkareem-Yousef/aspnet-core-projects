using Microsoft.EntityFrameworkCore;
using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Repositories.Classes;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.DAL.Repositories.Implementations;

public class SkillRepository : GenericRepository<Skill>, ISkillRepository
{
    public SkillRepository(AppDBContext context) : base(context) { }

    public async Task<IEnumerable<Skill>> GetActiveAsync() =>
        await context.Skills
            .Include(s => s.Aliases)
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync();

    public async Task<Skill?> FindByNameOrAliasAsync(string text)
    {
        var normalized = text.Trim().ToLower();
        return await context.Skills
            .Include(s => s.Aliases)
            .FirstOrDefaultAsync(s =>
                s.Name.ToLower() == normalized ||
                s.Aliases.Any(a => a.Alias.ToLower() == normalized));
    }

    public async Task<bool> AliasExistsAsync(string alias) =>
        await   context.SkillAliases.AnyAsync(a => a.Alias.ToLower() == alias.Trim().ToLower());

    public async Task AddAliasAsync(SkillAlias alias)
    {
        await context.SkillAliases.AddAsync(alias);
        await context.SaveChangesAsync();
    }
}
