using ElecTech.Data;
using ElecTech.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
namespace ElecTech.Controllers;
[Authorize(Roles="Admin")]
public class AdminController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.ProductCount=await db.Products.CountAsync(); ViewBag.OrderCount=await db.Orders.CountAsync();
        ViewBag.UserCount=await db.Users.CountAsync(); ViewBag.PendingCount=await db.Orders.CountAsync(o=>o.Status=="Placed");
        return View(await db.Orders.Include(o=>o.Items).OrderByDescending(o=>o.CreatedAt).Take(20).ToListAsync());
    }
    public async Task<IActionResult> Products() => View(await db.Products.Include(p=>p.Category).OrderBy(p=>p.Name).ToListAsync());
    public async Task<IActionResult> CreateProduct() { await Categories(); return View("ProductForm",new Product()); }
    public async Task<IActionResult> EditProduct(int id) { var p=await db.Products.FindAsync(id); if(p==null)return NotFound(); await Categories(); return View("ProductForm",p); }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveProduct(Product model)
    {
        if(!ModelState.IsValid) { await Categories(); return View("ProductForm",model); }
        if(model.Id==0) db.Products.Add(model); else db.Products.Update(model);
        await db.SaveChangesAsync(); return RedirectToAction(nameof(Products));
    }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id) { var p=await db.Products.FindAsync(id); if(p!=null){db.Products.Remove(p); await db.SaveChangesAsync();} return RedirectToAction(nameof(Products)); }
    public async Task<IActionResult> Orders() => View(await db.Orders.Include(o=>o.Items).OrderByDescending(o=>o.CreatedAt).ToListAsync());
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateOrder(int id,string status)
    {
        var o=await db.Orders.FindAsync(id); if(o!=null && new[]{"Placed","Processing","Shipped","Delivered","Cancelled"}.Contains(status)) { o.Status=status; await db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Orders));
    }
    private async Task Categories() => ViewBag.Categories=new SelectList(await db.Categories.ToListAsync(),"Id","Name");
}