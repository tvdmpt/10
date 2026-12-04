using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _8_практическая_работа.Data;
using _8_практическая_работа.Models;
using _8_практическая_работа.Services;

namespace _8_практическая_работа.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProductsController : Controller
{
    private readonly AppDbContext _db;
    private readonly ImageUploadService _imageUpload;
    private readonly CategoryCacheService _categoryCache;

    public ProductsController(AppDbContext db, ImageUploadService imageUpload, CategoryCacheService categoryCache)
    {
        _db = db;
        _imageUpload = imageUpload;
        _categoryCache = categoryCache;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _db.Products
            .Include(p => p.Category)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
        return View(products);
    }

    public async Task<IActionResult> Create()
    {
        await LoadCategories();
        return View(new ProductFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadCategories();
            return View(model);
        }

        string imageUrl = "/images/products/placeholder.svg";

        if (model.ImageFile != null)
        {
            var result = await _imageUpload.UploadProductImageAsync(model.ImageFile);
            if (!result.Success)
            {
                ModelState.AddModelError("ImageFile", result.Error);
                await LoadCategories();
                return View(model);
            }
            imageUrl = result.Path;
        }

        var product = new Product
        {
            Name = model.Name,
            Description = model.Description,
            Price = model.Price,
            CategoryId = model.CategoryId,
            ImageUrl = imageUrl,
            CreatedAt = DateTime.UtcNow
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        _categoryCache.Invalidate();

        TempData["Success"] = "Товар успешно создан";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();

        await LoadCategories();

        return View(new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId,
            CurrentImageUrl = product.ImageUrl
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            await LoadCategories();
            return View(model);
        }

        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();

        product.Name = model.Name;
        product.Description = model.Description;
        product.Price = model.Price;
        product.CategoryId = model.CategoryId;

        if (model.ImageFile != null)
        {
            var result = await _imageUpload.UploadProductImageAsync(model.ImageFile);
            if (!result.Success)
            {
                ModelState.AddModelError("ImageFile", result.Error);
                model.CurrentImageUrl = product.ImageUrl;
                await LoadCategories();
                return View(model);
            }

            _imageUpload.DeleteImageIfUploaded(product.ImageUrl);
            product.ImageUrl = result.Path;
        }

        await _db.SaveChangesAsync();
        _categoryCache.Invalidate();

        TempData["Success"] = "Товар успешно обновлён";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var product = await _db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null) return NotFound();
        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product != null)
        {
            _imageUpload.DeleteImageIfUploaded(product.ImageUrl);
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
            _categoryCache.Invalidate();
            TempData["Success"] = "Товар успешно удалён";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategories()
    {
        var categories = await _categoryCache.GetCategoriesAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name");
    }
}
