using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using OnlineShop.Models;

namespace OnlineShop.Controllers;

public class CategoryController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Categories.OrderBy(x => x.Id).ToListAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryEdit input)
    {
        var name = input.Name?.Trim() ?? "";
        if (!ModelState.IsValid || name.Length == 0 || await db.Categories.AnyAsync(x => x.Name == name))
        {
            TempData["Error"] = "Enter a unique category name.";
            return RedirectToAction(nameof(Index));
        }
        db.Categories.Add(new Category { Name = name });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var category = await db.Categories.FindAsync(id);
        return category is null ? NotFound() : View(new CategoryEdit { Id = category.Id, Name = category.Name });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryEdit input)
    {
        var category = await db.Categories.FindAsync(input.Id);
        if (category is null) return NotFound();
        var name = input.Name?.Trim() ?? "";
        if (!ModelState.IsValid || name.Length == 0 || await db.Categories.AnyAsync(x => x.Name == name && x.Id != input.Id))
        {
            ModelState.AddModelError(nameof(input.Name), "Enter a unique category name.");
            return View(input);
        }
        category.Name = name;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkUpdate(List<CategoryEdit> items)
    {
        var names = items.Select(x => x.Name?.Trim() ?? "").ToList();
        var ids = items.Select(x => x.Id).ToList();
        var categories = await db.Categories.ToDictionaryAsync(x => x.Id);
        if (!ModelState.IsValid || ids.Count != categories.Count || ids.Distinct().Count() != categories.Count ||
            names.Any(string.IsNullOrWhiteSpace) || names.Distinct(StringComparer.OrdinalIgnoreCase).Count() != names.Count ||
            ids.Any(x => !categories.ContainsKey(x)))
        {
            TempData["Error"] = "Each category needs a unique name.";
            return RedirectToAction(nameof(Index));
        }

        using var transaction = await db.Database.BeginTransactionAsync();
        for (var i = 0; i < items.Count; i++) categories[items[i].Id].Name = "temp-" + items[i].Id;
        await db.SaveChangesAsync();
        for (var i = 0; i < items.Count; i++) categories[items[i].Id].Name = names[i];
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await db.Categories.FindAsync(id);
        if (category is null) return RedirectToAction(nameof(Index));
        if (await db.Products.AnyAsync(x => x.CategoryId == id))
        {
            TempData["Error"] = "Move or delete products before deleting their category.";
            return RedirectToAction(nameof(Index));
        }
        db.Categories.Remove(category);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
