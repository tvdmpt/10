using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _8_практическая_работа.Data;
using _8_практическая_работа.Models;

namespace _8_практическая_работа.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly AppDbContext _db;

    public CartController(AppDbContext db)
    {
        _db = db;
    }

    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index()
    {
        int userId = GetUserId();
        var items = await _db.CartItems
            .Include(c => c.Product)
            .ThenInclude(p => p.Category)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        return View(new CartViewModel { Items = items });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int productId)
    {
        int userId = GetUserId();

        var product = await _db.Products.FindAsync(productId);
        if (product == null) return NotFound();

        var existing = await _db.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

        if (existing != null)
            existing.Quantity++;
        else
            _db.CartItems.Add(new CartItem { UserId = userId, ProductId = productId, Quantity = 1 });

        await _db.SaveChangesAsync();

        int cartCount = await _db.CartItems
            .Where(c => c.UserId == userId)
            .SumAsync(c => c.Quantity);

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = true, cartCount });

        TempData["Success"] = "Товар добавлен в корзину";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
    {
        int userId = GetUserId();

        var item = await _db.CartItems
            .Include(c => c.Product)
            .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId);

        if (item == null) return NotFound();

        quantity = Math.Clamp(quantity, 1, 99);
        item.Quantity = quantity;
        await _db.SaveChangesAsync();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            decimal itemTotal = item.Product.Price * item.Quantity;
            decimal cartTotal = await _db.CartItems
                .Where(c => c.UserId == userId)
                .Include(c => c.Product)
                .SumAsync(c => c.Product.Price * c.Quantity);

            int cartCount = await _db.CartItems
                .Where(c => c.UserId == userId)
                .SumAsync(c => c.Quantity);

            return Json(new
            {
                success = true,
                itemTotal = itemTotal.ToString("F2"),
                cartTotal = cartTotal.ToString("F2"),
                cartCount
            });
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveFromCart(int cartItemId)
    {
        int userId = GetUserId();

        var item = await _db.CartItems
            .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId);

        if (item == null) return NotFound();

        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();

        int cartCount = await _db.CartItems
            .Where(c => c.UserId == userId)
            .SumAsync(c => c.Quantity);

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            decimal cartTotal = await _db.CartItems
                .Where(c => c.UserId == userId)
                .Include(c => c.Product)
                .SumAsync(c => c.Product.Price * c.Quantity);

            return Json(new { success = true, cartTotal = cartTotal.ToString("F2"), cartCount });
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> GetCartCount()
    {
        if (!User.Identity?.IsAuthenticated ?? true)
            return Json(0);

        int userId = GetUserId();
        int count = await _db.CartItems
            .Where(c => c.UserId == userId)
            .SumAsync(c => c.Quantity);

        return Json(count);
    }
}
