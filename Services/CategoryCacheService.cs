using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using _8_практическая_работа.Data;
using _8_практическая_работа.Models;

namespace _8_практическая_работа.Services;

public class CategoryCacheService
{
    private const string CategoriesKey = "categories_all";
    private readonly IMemoryCache _cache;
    private readonly AppDbContext _db;

    public CategoryCacheService(IMemoryCache cache, AppDbContext db)
    {
        _cache = cache;
        _db = db;
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await _cache.GetOrCreateAsync(CategoriesKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
            return await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        }) ?? new List<Category>();
    }

    public void Invalidate() => _cache.Remove(CategoriesKey);
}
