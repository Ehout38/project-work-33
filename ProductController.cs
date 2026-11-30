using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using OnlineShop.Models;

namespace OnlineShop.Controllers;

public class ProductController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(new ProductPage
        {
            Products = await db.Products.Include(x => x.Category).OrderBy(x => x.Id).ToListAsync(),
            Categories = await db.Categories.OrderBy(x => x.Name).ToListAsync()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductEdit input)
    {
        if (!ModelState.IsValid || !await db.Categories.AnyAsync(x => x.Id == input.CategoryId))
        {
            TempData["Error"] = "Check the new product fields.";
            return RedirectToAction(nameof(Index));
        }

        db.Products.Add(new Product
        {
            Name = input.Name.Trim(), Description = input.Description?.Trim() ?? "",
            Price = input.Price, CategoryId = input.CategoryId
        });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkUpdate(List<ProductEdit> items)
    {
        if (!ModelState.IsValid || items.Select(x => x.Id).Distinct().Count() != items.Count)
        {
            TempData["Error"] = "Check the product values.";
            return RedirectToAction(nameof(Index));
        }

        var ids = items.Select(x => x.Id).ToList();
        var products = await db.Products.Where(x => ids.Contains(x.Id)).ToDictionaryAsync(x => x.Id);
        var validCategories = await db.Categories.Select(x => x.Id).ToListAsync();
        if (products.Count != items.Count || items.Any(x => !validCategories.Contains(x.CategoryId) || string.IsNullOrWhiteSpace(x.Name)))
        {
            TempData["Error"] = "Check the product values.";
            return RedirectToAction(nameof(Index));
        }

        foreach (var item in items)
        {
            var product = products[item.Id];
            product.Name = item.Name.Trim();
            product.Description = item.Description?.Trim() ?? "";
            product.Price = item.Price;
            product.CategoryId = item.CategoryId;
        }

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is not null)
        {
            db.Products.Remove(product);
            await db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
