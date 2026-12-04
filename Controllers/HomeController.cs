using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _8_практическая_работа.Data;
using _8_практическая_работа.Models;
using _8_практическая_работа.Services;

namespace _8_практическая_работа.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    private readonly CategoryCacheService _categoryCache;

    public HomeController(AppDbContext db, CategoryCacheService categoryCache)
    {
        _db = db;
        _categoryCache = categoryCache;
    }

    public async Task<IActionResult> Index(string? search, int? category, string sort = "name_asc", int page = 1)
    {
        const int pageSize = 6;

        if (page < 1) page = 1;

        var products = _db.Products.Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            products = products.Where(p => p.Name.Contains(search) || p.Description.Contains(search));

        if (category.HasValue && category.Value > 0)
            products = products.Where(p => p.CategoryId == category.Value);

        products = sort switch
        {
            "name_desc" => products.OrderByDescending(p => p.Name),
            "price_asc" => products.OrderBy(p => p.Price),
            "price_desc" => products.OrderByDescending(p => p.Price),
            _ => products.OrderBy(p => p.Name),
        };

        int totalItems = await products.CountAsync();
        int totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
        if (page > totalPages) page = totalPages;

        var items = await products
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var categories = await _categoryCache.GetCategoriesAsync();

        var viewModel = new CatalogViewModel
        {
            Products = items,
            Categories = categories,
            SelectedCategory = category,
            SearchQuery = search ?? "",
            SortBy = sort,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages,
            TotalItems = totalItems
        };

        return View(viewModel);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
    }
}
