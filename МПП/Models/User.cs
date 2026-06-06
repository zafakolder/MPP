using Microsoft.AspNetCore.Identity;

namespace RockShop.Web.Models
{
    public class User : IdentityUser
    {
        public string? FullName { get; set; }
        public string? Address { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Навигационные свойства
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}