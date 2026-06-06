using Microsoft.AspNetCore.Identity;
using RockShop.Web.Models;

namespace RockShop.Web.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Применяем миграции
            await context.Database.EnsureCreatedAsync();

            // Создаём роли
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Создаём администратора
            var adminEmail = "admin@rockshop.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new User
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Administrator",
                    CreatedAt = DateTime.UtcNow
                };
                var result = await userManager.CreateAsync(admin, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }

            // Добавляем тестовые категории, если их нет
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { Name = "Футболки" },
                    new Category { Name = "Аксессуары" },
                    new Category { Name = "Постеры" }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}