
using ElecTech.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ElecTech.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<SupportMessage> SupportMessages => Set<SupportMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ASP.NET Identity tables
        builder.Entity<ApplicationUser>().ToTable("aspnetusers");
        builder.Entity<IdentityRole>().ToTable("aspnetroles");
        builder.Entity<IdentityUserRole<string>>().ToTable("aspnetuserroles");
        builder.Entity<IdentityUserClaim<string>>().ToTable("aspnetuserclaims");
        builder.Entity<IdentityUserLogin<string>>().ToTable("aspnetuserlogins");
        builder.Entity<IdentityUserToken<string>>().ToTable("aspnetusertokens");
        builder.Entity<IdentityRoleClaim<string>>().ToTable("aspnetroleclaims");

        // Existing application tables
        builder.Entity<Category>().ToTable("categories");
        builder.Entity<Product>().ToTable("products");
        builder.Entity<Order>().ToTable("orders");
        builder.Entity<OrderItem>().ToTable("orderitems");
        builder.Entity<SupportMessage>().ToTable("SupportMessages");

        builder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId);

        builder.Entity<Order>()
            .HasMany(o => o.Items)
            .WithOne(i => i.Order)
            .HasForeignKey(i => i.OrderId);
    }
}
