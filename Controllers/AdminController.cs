
using ElecTech.Data;
using ElecTech.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ElecTech.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(
    ApplicationDbContext db,
    IWebHostEnvironment environment) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.ProductCount = await db.Products.CountAsync();
        ViewBag.OrderCount = await db.Orders.CountAsync();
        ViewBag.UserCount = await db.Users.CountAsync();
        ViewBag.PendingCount = await db.Orders.CountAsync(o => o.Status == "Placed");

        return View(await db.Orders
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .Take(20)
            .ToListAsync());
    }

    public async Task<IActionResult> Products() =>
        View(await db.Products
            .Include(p => p.Category)
            .OrderBy(p => p.Name)
            .ToListAsync());

    public async Task<IActionResult> CreateProduct()
    {
        await Categories();
        return View("ProductForm", new Product());
    }

    public async Task<IActionResult> EditProduct(int id)
    {
        var p = await db.Products.FindAsync(id);

        if (p == null)
            return NotFound();

        await Categories();
        return View("ProductForm", p);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveProduct(Product model, IFormFile? imageFile)
    {
        // Validate uploaded image
        if (imageFile != null && imageFile.Length > 0)
        {
            var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("imageFile",
                    "Only JPG, JPEG, PNG and WEBP images are allowed.");
            }

            if (imageFile.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("imageFile",
                    "Image size must not exceed 5 MB.");
            }
        }

        if (!ModelState.IsValid)
        {
            await Categories();
            return View("ProductForm", model);
        }

        // Find existing product when editing
        Product? existingProduct = null;

        if (model.Id != 0)
        {
            existingProduct = await db.Products.FindAsync(model.Id);

            if (existingProduct == null)
                return NotFound();

            // Preserve the existing image if no new image is uploaded
            model.ImageUrl = existingProduct.ImageUrl;
        }

        string? oldImageUrl = existingProduct?.ImageUrl;

        // Upload a new image if selected
        if (imageFile != null && imageFile.Length > 0)
        {
            var uploadFolder = Path.Combine(
                environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"),
                "images",
                "products");

            Directory.CreateDirectory(uploadFolder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName).ToLowerInvariant()}";

            var filePath = Path.Combine(uploadFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            model.ImageUrl = $"/images/products/{fileName}";
        }

        if (model.Id == 0)
        {
            db.Products.Add(model);
        }
        else
        {
            db.Entry(existingProduct!).CurrentValues.SetValues(model);
        }

        await db.SaveChangesAsync();

        // Remove previous uploaded image after successful update
        if (!string.IsNullOrEmpty(oldImageUrl) &&
            oldImageUrl != model.ImageUrl &&
            oldImageUrl.StartsWith("/images/products/", StringComparison.OrdinalIgnoreCase))
        {
            var oldFileName = Path.GetFileName(oldImageUrl);

            var oldFilePath = Path.Combine(
                environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"),
                "images",
                "products",
                oldFileName);

            if (System.IO.File.Exists(oldFilePath))
                System.IO.File.Delete(oldFilePath);
        }

        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var p = await db.Products.FindAsync(id);

        if (p != null)
        {
            db.Products.Remove(p);
            await db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Products));
    }

    public async Task<IActionResult> Orders() =>
        View(await db.Orders
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateOrder(int id, string status)
    {
        var o = await db.Orders.FindAsync(id);

        if (o != null &&
            new[] { "Placed", "Processing", "Shipped", "Delivered", "Cancelled" }.Contains(status))
        {
            o.Status = status;
            await db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Orders));
    }

    private async Task Categories()
    {
        ViewBag.Categories = new SelectList(
            await db.Categories.ToListAsync(),
            "Id",
            "Name");
    }
}
