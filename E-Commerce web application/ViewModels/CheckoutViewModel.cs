using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace E_Commerce_web_application.ViewModels;

public class CheckoutViewModel
{
    [Required]
    [StringLength(100)]
    [Display(Name = "Full Name")]
    public string ShippingFullName { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    [Display(Name = "Address")]
    public string ShippingAddressLine1 { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "City")]
    public string ShippingCity { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Display(Name = "Postal Code")]
    public string ShippingPostalCode { get; set; } = string.Empty;

    [Required]
    [Phone]
    [StringLength(30)]
    [Display(Name = "Phone Number")]
    public string ShippingPhone { get; set; } = string.Empty;

    public const string CashOnDelivery = "CashOnDelivery";

    [Required]
    [AllowedValues(CashOnDelivery, ErrorMessage = "Please select a valid payment method.")]
    [Display(Name = "Payment Method")]
    public string PaymentMethod { get; set; } = CashOnDelivery;

    [BindNever]
    [ValidateNever]
    public CartViewModel Cart { get; set; } = new();
}
