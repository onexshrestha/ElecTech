
using ElecTech.Data;
using ElecTech.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElecTech.Controllers;

public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, int? categoryId, string? sort, decimal? maxPrice, string? brand)
    {
        var query = db.Products.Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search) || p.Brand.Contains(search) || p.Category!.Name.Contains(search));

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice);

        if (!string.IsNullOrWhiteSpace(brand))
            query = query.Where(p => p.Brand == brand);

        query = sort switch
        {
            "low" => query.OrderBy(p => p.Price),
            "high" => query.OrderByDescending(p => p.Price),
            "rating" => query.OrderByDescending(p => p.Rating),
            _ => query.OrderByDescending(p => p.IsFeatured).ThenBy(p => p.Name)
        };

        ViewBag.Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync();
        ViewBag.Brands = await db.Products.Select(p => p.Brand).Distinct().OrderBy(x => x).ToListAsync();

        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.Sort = sort;
        ViewBag.MaxPrice = maxPrice ?? 1500;
        ViewBag.Brand = brand;

        return View(await query.ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return NotFound();

        ViewBag.Recommendations = await db.Products
            .Where(p => p.CategoryId == product.CategoryId && p.Id != id)
            .OrderByDescending(p => p.Rating)
            .Take(4)
            .ToListAsync();

        return View(product);
    }

    public IActionResult HelpCenter()
    {
        return View();
    }

    public IActionResult ShippingReturns()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ContactSupport(
        [Bind("Name,Email,Subject,Message")] SupportMessage supportMessage)
    {
        if (!ModelState.IsValid)
        {
            TempData["SupportError"] = "Please provide valid information in all fields.";
            return RedirectToAction(nameof(HelpCenter));
        }

        supportMessage.SubmittedAt = DateTime.UtcNow;
        supportMessage.IsRead = false;

        db.SupportMessages.Add(supportMessage);

        await db.SaveChangesAsync();

        TempData["SupportSuccess"] = "Your message has been submitted successfully. Our support team will review it.";

        return RedirectToAction(nameof(HelpCenter));
    }
}
