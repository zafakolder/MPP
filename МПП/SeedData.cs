using RockShop.Web.Models;

namespace RockShop.Web.Data
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Если уже есть данные – выходим
            if (context.Users.Any() || context.Categories.Any())
                return;

            // 1. Добавляем категории
            var categories = new[]
            {
                new Category { Name = "Футболки" },
                new Category { Name = "Аксессуары" },
                new Category { Name = "Постеры" }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();

            // 2. Добавляем товары
            var products = new[]
            {
                new Product { Name = "Футболка Metallica", Price = 25.99m, StockQuantity = 50, CategoryId = categories[0].Id, ImageUrl = "/images/metallica.jpg" },
                new Product { Name = "Кольцо с черепом", Price = 12.50m, StockQuantity = 30, CategoryId = categories[1].Id, ImageUrl = "/images/ring.jpg" },
                new Product { Name = "Постер Nirvana", Price = 9.99m, StockQuantity = 20, CategoryId = categories[2].Id, ImageUrl = "/images/nirvana.jpg" }
            };
            context.Products.AddRange(products);
            context.SaveChanges();

            // 3. Добавляем пользователя
            var user = new User
            {
                Email = "rockfan@example.com",
                PasswordHash = "AQAAAAIAAYagAAAAE...", // в реальности хэш, здесь заглушка
                FullName = "Рокер Петров",
                Phone = "+7 999 123-45-67",
                Address = "ул. Рок-н-ролла, д. 42",
                Role = "User"
            };
            context.Users.Add(user);
            context.SaveChanges();

            // 4. Добавляем заказ для этого пользователя
            var order = new Order
            {
                UserId = user.Id,
                OrderDate = DateTime.UtcNow,
                Status = "Paid",
                ShippingAddress = user.Address,
                TotalAmount = 25.99m + 9.99m,
                GuestEmail = null,
                GuestPhone = null
            };
            context.Orders.Add(order);
            context.SaveChanges();

            // 5. Добавляем позиции заказа
            var orderItems = new[]
            {
                new OrderItem { OrderId = order.Id, ProductId = products[0].Id, Quantity = 1, UnitPrice = products[0].Price },
                new OrderItem { OrderId = order.Id, ProductId = products[2].Id, Quantity = 1, UnitPrice = products[2].Price }
            };
            context.OrderItems.AddRange(orderItems);
            context.SaveChanges();
        }
    }
}