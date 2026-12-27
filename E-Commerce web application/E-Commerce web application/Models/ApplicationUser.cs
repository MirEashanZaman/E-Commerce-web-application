using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace E_Commerce_web_application.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(300)]
    public string? DefaultShippingAddress { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
