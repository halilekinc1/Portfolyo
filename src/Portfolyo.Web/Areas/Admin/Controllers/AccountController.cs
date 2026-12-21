using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Portfolyo.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class AccountController(IConfiguration configuration) : Controller
{
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        ViewBag.NotConfigured = !IsConfigured(out _, out _);
        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!IsConfigured(out var adminUser, out var adminHash))
        {
            ViewBag.NotConfigured = true;
            return View();
        }

        var userOk = string.Equals(username?.Trim(), adminUser, StringComparison.Ordinal);
        var passwordOk = new PasswordHasher<object>()
            .VerifyHashedPassword(new object(), adminHash, password ?? "") != PasswordVerificationResult.Failed;

        if (!userOk || !passwordOk)
        {
            ViewBag.Error = "Kullanıcı adı veya şifre hatalı.";
            return View();
        }

        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, adminUser)], CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Dashboard");
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home", new { area = "" });
    }

    private bool IsConfigured(out string user, out string hash)
    {
        user = configuration["Admin:Username"] ?? "";
        hash = configuration["Admin:PasswordHash"] ?? "";
        return user.Length > 0 && hash.Length > 0;
    }
}
