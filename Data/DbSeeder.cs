using _8_практическая_работа.Helpers;
using _8_практическая_работа.Models;

namespace _8_практическая_работа.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Products.Any()) return;

        if (!db.Users.Any())
        {
            SeedUsers(db);
            db.SaveChanges();
        }

        if (!db.Categories.Any())
        {
            SeedCategories(db);
            db.SaveChanges();
        }

        SeedProducts(db);
        db.SaveChanges();
    }

    private static void SeedUsers(AppDbContext db)
    {
        string adminHash = PasswordHasher.Hash("Admin123!", out string adminSalt);
        string userHash = PasswordHasher.Hash("User123!", out string userSalt);

        db.Users.AddRange(
            new User { Login = "admin", Name = "Администратор", PasswordHash = adminHash, Salt = adminSalt, Role = "Admin" },
            new User { Login = "user", Name = "Иван Петров", PasswordHash = userHash, Salt = userSalt, Role = "User" }
        );
    }

    private static void SeedCategories(AppDbContext db)
    {
        db.Categories.AddRange(
            new Category { Name = "Электроника" },
            new Category { Name = "Одежда" },
            new Category { Name = "Книги" },
            new Category { Name = "Спорт" }
        );
    }

    private static void SeedProducts(AppDbContext db)
    {
        var electronics = db.Categories.First(c => c.Name == "Электроника");
        var clothing = db.Categories.First(c => c.Name == "Одежда");
        var books = db.Categories.First(c => c.Name == "Книги");
        var sports = db.Categories.First(c => c.Name == "Спорт");

        db.Products.AddRange(
            new Product { Name = "Смартфон Galaxy A54", Description = "Современный смартфон с отличной камерой и ярким дисплеем", Price = 29999, CategoryId = electronics.Id, ImageUrl = "/images/products/electronics_1.svg" },
            new Product { Name = "Ноутбук ThinkPad X1", Description = "Надёжный ноутбук для работы и учёбы", Price = 84999, CategoryId = electronics.Id, ImageUrl = "/images/products/electronics_2.svg" },
            new Product { Name = "Наушники AirPods Pro", Description = "Беспроводные наушники с шумоподавлением", Price = 14999, CategoryId = electronics.Id, ImageUrl = "/images/products/electronics_3.svg" },
            new Product { Name = "Футболка хлопковая", Description = "Мягкая хлопковая футболка прямого кроя", Price = 1299, CategoryId = clothing.Id, ImageUrl = "/images/products/clothing_1.svg" },
            new Product { Name = "Джинсы классические", Description = "Классические джинсы из качественного денима", Price = 3499, CategoryId = clothing.Id, ImageUrl = "/images/products/clothing_2.svg" },
            new Product { Name = "Куртка зимняя", Description = "Тёплая зимняя куртка с капюшоном", Price = 8999, CategoryId = clothing.Id, ImageUrl = "/images/products/clothing_3.svg" },
            new Product { Name = "C# в деталях", Description = "Подробное руководство по языку программирования C#", Price = 1599, CategoryId = books.Id, ImageUrl = "/images/products/books_1.svg" },
            new Product { Name = "ASP.NET Core MVC", Description = "Практическое руководство по созданию веб-приложений", Price = 1899, CategoryId = books.Id, ImageUrl = "/images/products/books_2.svg" },
            new Product { Name = "SQL для начинающих", Description = "Основы работы с базами данных и SQL-запросами", Price = 999, CategoryId = books.Id, ImageUrl = "/images/products/books_3.svg" },
            new Product { Name = "Кроссовки беговые", Description = "Лёгкие кроссовки с амортизацией для бега", Price = 5499, CategoryId = sports.Id, ImageUrl = "/images/products/sports_1.svg" },
            new Product { Name = "Гантели 2x5 кг", Description = "Набор гантелей из стали с неопреновым покрытием", Price = 2499, CategoryId = sports.Id, ImageUrl = "/images/products/sports_2.svg" },
            new Product { Name = "Коврик для йоги", Description = "Эластичный коврик для фитнеса и йоги", Price = 1599, CategoryId = sports.Id, ImageUrl = "/images/products/sports_3.svg" }
        );
    }
}
