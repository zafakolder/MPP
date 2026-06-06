using System.ComponentModel.DataAnnotations;
using МПП.Models;

namespace RockShop.Web.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Некорректный email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Пароль обязателен")]
        [MinLength(6, ErrorMessage = "Пароль не менее 6 символов")]
        public string PasswordHash { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Имя не более 100 символов")]
        public string FullName { get; set; }

        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string Role { get; set; } = "User"; // "Admin" или "User"

        // Навигация
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}