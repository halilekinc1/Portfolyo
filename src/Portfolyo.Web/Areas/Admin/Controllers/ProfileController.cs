using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolyo.Web.Data;
using Portfolyo.Web.Models;
using Portfolyo.Web.Services;

namespace Portfolyo.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class ProfileController(AppDbContext db, IWebHostEnvironment env) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await db.Profiles.FirstOrDefaultAsync() ?? new Profile());
    }

    [HttpPost]
    public async Task<IActionResult> Index(Profile input, IFormFile? photo)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var profile = await db.Profiles.FirstOrDefaultAsync();
        if (profile is null)
        {
            profile = new Profile();
            db.Profiles.Add(profile);
        }

        profile.FullName = input.FullName;
        profile.Title = input.Title;
        profile.Location = input.Location;
        profile.Email = input.Email;
        profile.About = input.About;
        profile.GitHubUrl = input.GitHubUrl;
        profile.LinkedInUrl = input.LinkedInUrl;

        if (photo is { Length: > 0 })
        {
            var (path, error) = await ImageUpload.SaveAsync(photo, env.WebRootPath);
            if (error != null)
            {
                ModelState.AddModelError("photo", error);
                input.PhotoPath = profile.PhotoPath;
                return View(input);
            }
            ImageUpload.DeleteOld(profile.PhotoPath, env.WebRootPath);
            profile.PhotoPath = path;
        }

        await db.SaveChangesAsync();
        TempData["Message"] = "Profil kaydedildi.";
        return RedirectToAction(nameof(Index));
    }
}
