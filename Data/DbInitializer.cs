using ElecTech.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace ElecTech.Data;
public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "Customer" })
            if (!await roleManager.RoleExistsAsync(role)) await roleManager.CreateAsync(new IdentityRole(role));
        if (await db.Categories.AnyAsync()) return;
        var names = new[] { "Smartphones", "Laptops", "Audio", "Gaming", "Accessories" };
        var categories = names.Select(n => new Category { Name = n }).ToList();
        db.Categories.AddRange(categories);
        await db.SaveChangesAsync();
        var sample = new[]
        {
            new Product { Name="Nova X Pro", CategoryId=categories[0].Id, Brand="Nova", Price=119051, Rating=4.8m, Stock=12, Description="Premium smartphone with a vivid OLED display and long-lasting battery.", SpecificationsJson="{\"Display\":\"6.7 inch OLED\",\"RAM\":\"12 GB\",\"Storage\":\"256 GB\",\"Battery\":\"5000 mAh\"}", IsFeatured=true },
            new Product { Name="AeroBook 14", CategoryId=categories[1].Id, Brand="Aero", Price=148851, Rating=4.7m, Stock=8, Description="Portable laptop for productivity, study and everyday work.", SpecificationsJson="{\"Display\":\"14 inch IPS\",\"RAM\":\"16 GB\",\"Storage\":\"512 GB SSD\",\"Battery\":\"70 Wh\"}", IsFeatured=true },
            new Product { Name="Volt Buds Max", CategoryId=categories[2].Id, Brand="Volt", Price=19221, Rating=4.6m, Stock=20, Description="Wireless earbuds with active noise cancellation.", SpecificationsJson="{\"Type\":\"ANC Earbuds\",\"Battery\":\"36 hrs\",\"Bluetooth\":\"5.4\",\"Waterproof\":\"IPX5\"}" },
            new Product { Name="Pixel Tab Air", CategoryId=categories[0].Id, Brand="Pixel", Price=74351, Rating=4.5m, Stock=9, Description="Lightweight tablet for entertainment and productivity.", SpecificationsJson="{\"Display\":\"11 inch LCD\",\"RAM\":\"8 GB\",\"Storage\":\"128 GB\",\"Battery\":\"8000 mAh\"}" },
            new Product { Name="Aero Game G7", CategoryId=categories[3].Id, Brand="Aero", Price=104151, Rating=4.9m, Stock=6, Description="High-performance gaming system for demanding games.", SpecificationsJson="{\"GPU\":\"8 GB\",\"RAM\":\"16 GB\",\"Storage\":\"1 TB SSD\",\"Refresh\":\"165 Hz\"}", IsFeatured=true },
            new Product { Name="Volt Power Hub", CategoryId=categories[4].Id, Brand="Volt", Price=8791, Rating=4.4m, Stock=30, Description="Compact multiport USB-C power hub.", SpecificationsJson="{\"Ports\":\"8-in-1\",\"Power\":\"100 W\",\"USB\":\"USB-C\",\"Warranty\":\"2 Years\"}" },
            new Product { Name="Nova Watch X", CategoryId=categories[4].Id, Brand="Nova", Price=29651, Rating=4.7m, Stock=15, Description="Smart watch with AMOLED display and built-in GPS.", SpecificationsJson="{\"Display\":\"AMOLED\",\"Battery\":\"12 Days\",\"GPS\":\"Built-in\",\"Waterproof\":\"5 ATM\"}" },
            new Product { Name="Pixel Vision 4K", CategoryId=categories[4].Id, Brand="Pixel", Price=51901, Rating=4.6m, Stock=5, Description="4K display with high refresh rate and HDR support.", SpecificationsJson="{\"Resolution\":\"4K\",\"Refresh\":\"144 Hz\",\"HDR\":\"Yes\",\"Ports\":\"HDMI 2.1\"}" }
        };
        db.Products.AddRange(sample);
        await db.SaveChangesAsync();
    }
}