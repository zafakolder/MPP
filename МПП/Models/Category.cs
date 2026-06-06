using System.ComponentModel.DataAnnotations;
using МПП.Models;

namespace RockShop.Web.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        // Навигация
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}