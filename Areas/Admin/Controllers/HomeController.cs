using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _8_практическая_работа.Data;
using _8_практическая_работа.Models;

namespace _8_практическая_работа.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var model = new AdminDashboardViewModel
        {
            ProductsCount = await _db.Products.CountAsync(),
            CategoriesCount = await _db.Categories.CountAsync(),
            OrdersCount = await _db.Orders.CountAsync(),
            UsersCount = await _db.Users.CountAsync(),
            TotalRevenue = await _db.Orders.SumAsync(o => o.TotalAmount)
        };

        return View(model);
    }
}
