using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProductCatalogMVC.Models;
namespace ProductCatalogMVC.Data;
public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (string role in new[] { "User", "Admin" })
            if (!await roles.RoleExistsAsync(role))
            {
                var result = await roles.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
            }
        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(new Category { Name = "Ноутбуки" }, new Category { Name = "Периферія" },
                new Category { Name = "Комплектуючі" }, new Category { Name = "Аксесуари" });
            await db.SaveChangesAsync();
        }
        if (!await db.Products.AnyAsync())
        {
            var categories = await db.Categories.ToDictionaryAsync(x => x.Name, x => x.Id);
            var products = new (string Name, decimal Price, string Category)[]
            {
                ("Навчальний ноутбук 14", 24500m, "Ноутбуки"), ("Робочий ноутбук 15", 33900m, "Ноутбуки"),
                ("Миша USB", 399m, "Периферія"), ("Клавіатура механічна", 1999m, "Периферія"),
                ("Монітор 24", 4800m, "Периферія"), ("SSD 1 ТБ", 3200m, "Комплектуючі"),
                ("Оперативна пам'ять 16 ГБ", 2100m, "Комплектуючі"), ("USB-C хаб", 950m, "Аксесуари"),
                ("Чохол для ноутбука", 740m, "Аксесуари"), ("Вебкамера Full HD", 1650m, "Периферія")
            };
            db.Products.AddRange(products.Select(p => new Product { Name = p.Name, Price = p.Price, CategoryId = categories[p.Category], Description = "Демонстраційний товар навчального каталогу" }));
            await db.SaveChangesAsync();
        }
        string? adminEmail = Environment.GetEnvironmentVariable("LAB12_ADMIN_EMAIL");
        string? adminPassword = Environment.GetEnvironmentVariable("LAB12_ADMIN_PASSWORD");
        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            var users = services.GetRequiredService<UserManager<IdentityUser>>();
            var admin = await users.FindByEmailAsync(adminEmail);
            if (admin is null)
            {
                admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                var result = await users.CreateAsync(admin, adminPassword);
                if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
            }
            if (!await users.IsInRoleAsync(admin, "Admin"))
            {
                var result = await users.AddToRoleAsync(admin, "Admin");
                if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}
