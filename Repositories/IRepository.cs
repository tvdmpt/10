using System.Linq.Expressions;
namespace _8_практическая_работа.Repositories;
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes);
    Task<(IReadOnlyList<T> Items, int Total)> GetPagedAsync(int page, int pageSize, params Expression<Func<T, object>>[] includes);
    Task AddAsync(T entity);
    void Remove(T entity);
    Task<int> SaveChangesAsync();
}
