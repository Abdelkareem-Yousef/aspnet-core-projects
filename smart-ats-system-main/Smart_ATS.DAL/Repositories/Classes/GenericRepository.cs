using Smart_ATS.DAL.Repositories.Interfaces;
using Smart_ATS.DAL.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Smart_ATS.DAL.Repositories.Classes
{
    public abstract class GenericRepository<T> : IDisposable, IGenericRepository<T> where T : class
    {
        protected readonly AppDBContext context;
        protected readonly DbSet<T> dbSet;

        public GenericRepository(AppDBContext _context)
        {
            context = _context;
            dbSet = context.Set<T>();
        }

        public async Task Addasync(T entity)
        {
            await dbSet.AddAsync(entity);
            await context.SaveChangesAsync();
        }

        public async Task Deleteasync(T entity)
        {
            dbSet.Remove(entity);
            await context.SaveChangesAsync();
        }



        public async Task<IEnumerable<T>> GetAllAsync() =>await dbSet.ToListAsync();
 
        public async Task<T?> GetByIdAsync(int id) => await dbSet.FindAsync(id);


        public async Task Updateasync(T entity)
        {
            dbSet.Update(entity);
            await context.SaveChangesAsync();
        }

        public void Dispose()
        {
            context?.Dispose();
        }
    }
}
