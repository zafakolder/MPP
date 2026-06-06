using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using МПП.Models;

namespace RockShop.Web.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string? UserId { get; set; }  // null – для гостя

        [ForeignKey("UserId")]
        public User? User { get; set; }

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [Required]
        public string Status { get; set; } = "New"; // New, Paid, Shipped

        [Required]
        public string ShippingAddress { get; set; }

        public decimal TotalAmount { get; set; }  // вычисляется при сохранении

        // Гость может оставить контакты
        public string? GuestEmail { get; set; }
        public string? GuestPhone { get; set; }

        // Навигация
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}