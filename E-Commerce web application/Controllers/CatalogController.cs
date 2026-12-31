using E_Commerce_web_application.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_web_application.Controllers;

public class CatalogController(AppDbContext dbContext) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int? categoryId, string? searchTerm)
    {
        var products = dbContext.Products
            .AsNoTracking()
            .Where(product => product.IsActive && product.Category != null && product.Category.IsActive);

        if (categoryId.HasValue)
        {
            products = products.Where(product => product.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.Trim();
            products = products.Where(product =>
                product.Name.Contains(searchTerm) ||
                (product.Description != null && product.Description.Contains(searchTerm)));
        }

        ViewBag.Categories = await dbContext.Categories
            .AsNoTracking()
            .Where(category => category.IsActive)
            .OrderBy(category => category.Name)
            .ToListAsync();
        ViewBag.CategoryId = categoryId;
        ViewBag.SearchTerm = searchTerm;

        return View(await products.OrderBy(product => product.Name).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Details(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return NotFound();
        }

        var product = await dbContext.Products
            .AsNoTracking()
            .Include(item => item.Category)
            .FirstOrDefaultAsync(item =>
                item.Slug == slug &&
                item.IsActive &&
                item.Category != null &&
                item.Category.IsActive);

        return product is null ? NotFound() : View(product);
    }
}
