using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_web_application.Models;

public class Order
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, 9999999.99)]
    public decimal TotalAmount { get; set; }

    [Required]
    [StringLength(100)]
    public string ShippingFullName { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string ShippingAddressLine1 { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string ShippingCity { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string ShippingPostalCode { get; set; } = string.Empty;

    [Required]
    [Phone]
    [StringLength(30)]
    public string ShippingPhone { get; set; } = string.Empty;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
