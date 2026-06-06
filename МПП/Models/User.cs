using Microsoft.AspNetCore.Identity;
using RockShop.Web.Models;

public class User : IdentityUser
{
    public string? FullName { get; set; }
    public string? Address { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}