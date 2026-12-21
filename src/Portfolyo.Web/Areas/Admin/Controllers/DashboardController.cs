using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolyo.Web.Data;

namespace Portfolyo.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class DashboardController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Counts = new (string Name, string Controller, int Count)[]
        {
            ("Deneyimler", "Experience", await db.Experiences.CountAsync()),
            ("Eğitim", "Education", await db.Educations.CountAsync()),
            ("Yetenekler", "Skill", await db.Skills.CountAsync()),
            ("Hobiler", "Hobby", await db.Hobbies.CountAsync()),
            ("Konferanslar", "Conference", await db.Conferences.CountAsync())
        };
        return View();
    }
}
