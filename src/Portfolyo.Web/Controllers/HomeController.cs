using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolyo.Web.Data;
using Portfolyo.Web.Models;

namespace Portfolyo.Web.Controllers;

public class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            Profile = await db.Profiles.AsNoTracking().FirstOrDefaultAsync() ?? new Profile(),
            Experiences = await db.Experiences.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync(),
            Educations = await db.Educations.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync(),
            Skills = await db.Skills.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync(),
            Hobbies = await db.Hobbies.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync(),
            Conferences = await db.Conferences.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync()
        };
        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
