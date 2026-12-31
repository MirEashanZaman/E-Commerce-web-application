using E_Commerce_web_application.Data;
using E_Commerce_web_application.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace E_Commerce_web_application.Controllers
{
    public class HomeController(AppDbContext dbContext) : Controller
    {
        public async Task<IActionResult> Index()
        {
            ViewBag.Categories = await dbContext.Categories
                .AsNoTracking()
                .Where(category => category.IsActive)
                .OrderBy(category => category.Name)
                .ToListAsync();

            ViewBag.FeaturedProducts = await dbContext.Products
                .AsNoTracking()
                .Where(product => product.IsActive && product.Category != null && product.Category.IsActive)
                .Include(product => product.Category)
                .OrderByDescending(product => product.CreatedAt)
                .Take(8)
                .ToListAsync();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
