
namespace Smart_ATS.DAL.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : class 
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task Addasync(T entity);
        Task Updateasync(T entity);
        Task Deleteasync(T entity);
    }
}
