using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolyo.Web.Data;
using Portfolyo.Web.Models;

namespace Portfolyo.Web.Areas.Admin.Controllers;

/// <summary>List, add, edit and delete for one CV section. Each section only names its entity.</summary>
[Area("Admin")]
[Authorize]
public abstract class CrudController<T>(AppDbContext db) : Controller where T : class, IEntity, new()
{
    public async Task<IActionResult> Index()
    {
        var items = await db.Set<T>().AsNoTracking().ToListAsync();
        var sortOrder = typeof(T).GetProperty("SortOrder");
        if (sortOrder != null)
        {
            items = items.OrderBy(x => (int)sortOrder.GetValue(x)!).ToList();
        }
        return View(items);
    }

    public IActionResult Create() => View("Form", new T());

    [HttpPost]
    public async Task<IActionResult> Create(T item)
    {
        item.Id = 0;
        if (!ModelState.IsValid)
        {
            return View("Form", item);
        }
        db.Add(item);
        await db.SaveChangesAsync();
        TempData["Message"] = "Kayıt eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Set<T>().FindAsync(id);
        return item is null ? NotFound() : View("Form", item);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, T item)
    {
        if (id != item.Id || !await db.Set<T>().AnyAsync(x => x.Id == id))
        {
            return NotFound();
        }
        if (!ModelState.IsValid)
        {
            return View("Form", item);
        }
        db.Update(item);
        await db.SaveChangesAsync();
        TempData["Message"] = "Kayıt güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Set<T>().FindAsync(id);
        if (item != null)
        {
            db.Remove(item);
            await db.SaveChangesAsync();
            TempData["Message"] = "Kayıt silindi.";
        }
        return RedirectToAction(nameof(Index));
    }
}

public class ExperienceController(AppDbContext db) : CrudController<Experience>(db);
public class EducationController(AppDbContext db) : CrudController<Education>(db);
public class SkillController(AppDbContext db) : CrudController<Skill>(db);
public class HobbyController(AppDbContext db) : CrudController<Hobby>(db);
public class ConferenceController(AppDbContext db) : CrudController<Conference>(db);
