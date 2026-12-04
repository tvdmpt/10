using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using _8_практическая_работа.Data;
namespace _8_практическая_работа.Repositories;
public class Repository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _db;
    public Repository(AppDbContext db) => _db = db;
    public async Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> q = _db.Set<T>();
        foreach (var include in includes) q = q.Include(include);
        return await q.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
    }
    public async Task<(IReadOnlyList<T> Items, int Total)> GetPagedAsync(int page, int pageSize, params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> q = _db.Set<T>();
        foreach (var include in includes) q = q.Include(include);
        var total = await q.CountAsync();
        var items = await q.OrderBy(e => EF.Property<int>(e, "Id")).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }
    public Task AddAsync(T entity) => _db.Set<T>().AddAsync(entity).AsTask();
    public void Remove(T entity) => _db.Set<T>().Remove(entity);
    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}
