using E_Commerce_web_application.Data;
using E_Commerce_web_application.Models;
using E_Commerce_web_application.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_web_application.Controllers;

[Authorize(Policy = "CustomerOnly")]
public class CartController(AppDbContext dbContext, UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var items = await dbContext.ShoppingCartItems
            .AsNoTracking()
            .Where(item => item.UserId == userId)
            .OrderBy(item => item.AddedAt)
            .Select(item => new CartItemViewModel
            {
                CartItemId = item.Id,
                ProductId = item.ProductId,
                ProductName = item.Product!.Name,
                ImageUrl = item.Product.ImageUrl,
                UnitPrice = item.Product.Price,
                Quantity = item.Quantity,
                StockQuantity = item.Product.StockQuantity,
                IsActive = item.Product.IsActive
            })
            .ToListAsync();

        return View(new CartViewModel { Items = items });
    }

    [HttpGet]
    public IActionResult Add()
    {
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        if (quantity < 1 || quantity > CartItemViewModel.MaxQuantityPerItem)
        {
            TempData["Error"] = $"Quantity must be between 1 and {CartItemViewModel.MaxQuantityPerItem}.";
            return RedirectToAction(nameof(Index));
        }

        var product = await dbContext.Products
            .FirstOrDefaultAsync(item => item.Id == productId && item.IsActive);

        if (product is null)
        {
            TempData["Error"] = "This product is not available.";
            return RedirectToAction(nameof(Index));
        }

        if (product.StockQuantity == 0)
        {
            TempData["Error"] = "This product is out of stock.";
            return RedirectToAction(nameof(Index));
        }

        var cartItem = await dbContext.ShoppingCartItems
            .FirstOrDefaultAsync(item => item.UserId == userId && item.ProductId == productId);

        var newQuantity = (cartItem?.Quantity ?? 0) + quantity;
        var maxAllowed = Math.Min(product.StockQuantity, CartItemViewModel.MaxQuantityPerItem);
        if (newQuantity > maxAllowed)
        {
            TempData["Error"] = $"The maximum allowed quantity for this product is {maxAllowed}.";
            return RedirectToAction(nameof(Index));
        }

        if (cartItem is null)
        {
            dbContext.ShoppingCartItems.Add(new ShoppingCartItem
            {
                UserId = userId,
                ProductId = productId,
                Quantity = quantity
            });
        }
        else
        {
            cartItem.Quantity = newQuantity;
        }

        try
        {
            await dbContext.SaveChangesAsync();
            TempData["Success"] = "Item added to your cart.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "We couldn't update your cart. Please try again.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int cartItemId, int quantity)
    {
        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var cartItem = await dbContext.ShoppingCartItems
            .Include(item => item.Product)
            .FirstOrDefaultAsync(item => item.Id == cartItemId && item.UserId == userId);

        if (cartItem is null || cartItem.Product is null)
        {
            TempData["Error"] = "The cart item was not found.";
            return RedirectToAction(nameof(Index));
        }

        if (quantity < 1)
        {
            TempData["Error"] = "Quantity must be at least 1.";
            return RedirectToAction(nameof(Index));
        }

        if (!cartItem.Product.IsActive)
        {
            TempData["Error"] = "This product is no longer available.";
            return RedirectToAction(nameof(Index));
        }

        var maxAllowed = Math.Min(cartItem.Product.StockQuantity, CartItemViewModel.MaxQuantityPerItem);
        if (quantity > maxAllowed)
        {
            TempData["Error"] = $"The maximum allowed quantity for this product is {maxAllowed}.";
            return RedirectToAction(nameof(Index));
        }

        cartItem.Quantity = quantity;
        await dbContext.SaveChangesAsync();
        TempData["Success"] = "Cart updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int cartItemId)
    {
        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var cartItem = await dbContext.ShoppingCartItems
            .FirstOrDefaultAsync(item => item.Id == cartItemId && item.UserId == userId);

        if (cartItem is null)
        {
            TempData["Error"] = "The cart item was not found.";
            return RedirectToAction(nameof(Index));
        }

        dbContext.ShoppingCartItems.Remove(cartItem);
        await dbContext.SaveChangesAsync();
        TempData["Success"] = "Item removed from your cart.";
        return RedirectToAction(nameof(Index));
    }
}
