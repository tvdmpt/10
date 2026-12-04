using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _8_практическая_работа.Data;
using _8_практическая_работа.Helpers;
using _8_практическая_работа.Models;

namespace _8_практическая_работа.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _db;

    public AccountController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        if (await _db.Users.AnyAsync(u => u.Login == model.Login))
        {
            ModelState.AddModelError("Login", "Этот логин уже занят");
            return View(model);
        }

        string hash = PasswordHasher.Hash(model.Password, out string salt);

        var user = new User
        {
            Login = model.Login,
            Name = model.Name,
            PasswordHash = hash,
            Salt = salt,
            Role = "User",
            IsActive = true
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        await SignInUser(user, false);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Login == model.Login);
        if (user == null || !PasswordHasher.Verify(model.Password, user.Salt, user.PasswordHash))
        {
            ModelState.AddModelError("", "Неверный логин или пароль");
            return View(model);
        }

        if (!user.IsActive)
        {
            ModelState.AddModelError("", "Пользователь заблокирован");
            return View(model);
        }

        await SignInUser(user, model.RememberMe);
        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied() => View();

    private async Task SignInUser(User user, bool rememberMe)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Role, user.Role)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = rememberMe,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            });
    }
}
