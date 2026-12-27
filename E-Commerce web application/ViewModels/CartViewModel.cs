namespace E_Commerce_web_application.ViewModels;

public class CartItemViewModel
{
    public const int MaxQuantityPerItem = 100;

    public int CartItemId { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public int StockQuantity { get; set; }

    public bool IsActive { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;

    public int MaxQuantity => Math.Min(StockQuantity, MaxQuantityPerItem);

    public bool IsAvailable => IsActive && Quantity >= 1 && Quantity <= MaxQuantity;
}

public class CartViewModel
{
    public List<CartItemViewModel> Items { get; set; } = new();

    public int TotalItems => Items.Sum(item => item.Quantity);

    public decimal Subtotal => Items.Sum(item => item.LineTotal);

    public decimal ShippingCost => 0m;

    public decimal GrandTotal => Subtotal + ShippingCost;

    public bool IsEmpty => Items.Count == 0;

    public bool CanCheckout => !IsEmpty && Items.All(item => item.IsAvailable);
}
