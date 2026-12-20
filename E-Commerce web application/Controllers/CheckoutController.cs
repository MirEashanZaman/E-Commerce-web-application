using System.Data.Common;
using E_Commerce_web_application.Data;
using E_Commerce_web_application.Models;
using E_Commerce_web_application.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_web_application.Controllers;

[Authorize(Policy = "CustomerOnly")]
public class CheckoutController(
    AppDbContext dbContext,
    UserManager<ApplicationUser> userManager,
    ILogger<CheckoutController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var cart = await LoadCartAsync(userId);
        if (cart.IsEmpty)
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        if (!cart.CanCheckout)
        {
            TempData["Error"] = "Please fix the items in your cart before checkout.";
            return RedirectToAction("Index", "Cart");
        }

        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return NotFound();
        }

        var model = new CheckoutViewModel
        {
            Cart = cart,
            ShippingFullName = user.FullName,
            ShippingPhone = user.PhoneNumber ?? string.Empty,
            ShippingAddressLine1 = user.DefaultShippingAddress is { Length: <= 200 }
                ? user.DefaultShippingAddress
                : string.Empty
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutViewModel model)
    {
        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        model.Cart = await LoadCartAsync(userId);
        if (model.Cart.IsEmpty)
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        if (!model.Cart.CanCheckout)
        {
            TempData["Error"] = "Please fix the items in your cart before checkout.";
            return RedirectToAction("Index", "Cart");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await using var transaction = await dbContext.Database.BeginTransactionAsync();

            var cart = await LoadCartAsync(userId);
            if (cart.IsEmpty || !cart.CanCheckout)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Please fix the items in your cart before checkout.";
                return RedirectToAction("Index", "Cart");
            }

            var cartItemIds = cart.Items.Select(item => item.CartItemId).ToList();
            var deletedCartItems = await dbContext.ShoppingCartItems
                .Where(item => item.UserId == userId && cartItemIds.Contains(item.Id))
                .ExecuteDeleteAsync();

            if (deletedCartItems != cart.Items.Count)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Your cart has changed. Please review it and try again.";
                return RedirectToAction("Index", "Cart");
            }

            foreach (var item in cart.Items.OrderBy(item => item.ProductId))
            {
                var updatedProducts = await dbContext.Products
                    .Where(product => product.Id == item.ProductId
                        && product.IsActive
                        && product.StockQuantity >= item.Quantity)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(product => product.StockQuantity, product => product.StockQuantity - item.Quantity));

                if (updatedProducts == 0)
                {
                    await transaction.RollbackAsync();
                    TempData["Error"] = $"There is no longer enough stock for {item.ProductName}.";
                    return RedirectToAction("Index", "Cart");
                }
            }

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                ShippingFullName = model.ShippingFullName,
                ShippingAddressLine1 = model.ShippingAddressLine1,
                ShippingCity = model.ShippingCity,
                ShippingPostalCode = model.ShippingPostalCode,
                ShippingPhone = model.ShippingPhone,
                TotalAmount = cart.GrandTotal,
                OrderItems = cart.Items.Select(item => new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductNameSnapshot = item.ProductName,
                    UnitPriceSnapshot = item.UnitPrice,
                    Quantity = item.Quantity,
                    LineTotalSnapshot = item.LineTotal
                }).ToList()
            };

            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync();
            await transaction.CommitAsync();

            return RedirectToAction(nameof(Success), new { id = order.Id });
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Checkout failed for the current user.");
            TempData["Error"] = "We couldn't place your order. Please try again.";
            return RedirectToAction("Index", "Cart");
        }
        catch (DbException exception)
        {
            logger.LogError(exception, "Checkout failed for the current user.");
            TempData["Error"] = "We couldn't place your order. Please try again.";
            return RedirectToAction("Index", "Cart");
        }
    }

    [HttpGet]
    public async Task<IActionResult> Success(int id)
    {
        var userId = userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var order = await dbContext.Orders
            .AsNoTracking()
            .Include(item => item.OrderItems)
            .FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId);

        if (order is null)
        {
            return NotFound();
        }

        return View(order);
    }

    private async Task<CartViewModel> LoadCartAsync(string userId)
    {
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

        return new CartViewModel { Items = items };
    }
}
