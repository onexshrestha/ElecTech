using System.Text.Json;
using ElecTech.Data;
using ElecTech.Models;
using ElecTech.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace ElecTech.Controllers;
public class CartController(ApplicationDbContext db) : Controller
{
    private const string Key = "ElectechCart";
    private Dictionary<int,int> Read() => JsonSerializer.Deserialize<Dictionary<int,int>>(HttpContext.Session.GetString(Key) ?? "{}") ?? new();
    private void Save(Dictionary<int,int> cart) => HttpContext.Session.SetString(Key, JsonSerializer.Serialize(cart));
    private async Task<List<CartLine>> Lines()
    {
        var cart=Read(); var ids=cart.Keys.ToList();
        var products=await db.Products.Where(p=>ids.Contains(p.Id)).ToListAsync();
        return products.Select(p=>new CartLine { Product=p, Quantity=cart[p.Id] }).ToList();
    }
    public async Task<IActionResult> Index() => View(await Lines());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int id)
    {
        var p=await db.Products.FindAsync(id); if(p==null) return NotFound();
        var cart=Read(); cart[id]=Math.Min(cart.GetValueOrDefault(id)+1, p.Stock); Save(cart);
        TempData["Message"]="Product added to your cart."; return RedirectToAction("Index","Home");
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id,int quantity)
    {
        var cart=Read(); var p=await db.Products.FindAsync(id);
        if(p!=null && quantity>0) cart[id]=Math.Min(quantity,p.Stock); else cart.Remove(id);
        Save(cart); return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Remove(int id) { var c=Read(); c.Remove(id); Save(c); return RedirectToAction(nameof(Index)); }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Clear() { Save(new()); return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Checkout()
    {
        if(!User.Identity!.IsAuthenticated) return RedirectToPage("/Account/Login", new { area="Identity", returnUrl="/Cart/Checkout" });
        var lines=await Lines(); if(lines.Count==0) return RedirectToAction(nameof(Index));
        ViewBag.Lines=lines; ViewBag.Total=lines.Sum(x=>x.Product.Price*x.Quantity);
        return View(new CheckoutViewModel { CustomerName=User.Identity.Name ?? "", Email=User.Identity.Name ?? "" });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
    {
        var lines=await Lines(); if(lines.Count==0) return RedirectToAction(nameof(Index));
        foreach(var line in lines) if(line.Quantity>line.Product.Stock) ModelState.AddModelError("",$"Insufficient stock for {line.Product.Name}.");
        if(!ModelState.IsValid) { ViewBag.Lines=lines; ViewBag.Total=lines.Sum(x=>x.Product.Price*x.Quantity); return View("Checkout",model); }
        var order=new Order { UserId=User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value, CustomerName=model.CustomerName, Email=model.Email, Phone=model.Phone, ShippingAddress=model.ShippingAddress, TotalAmount=lines.Sum(x=>x.Product.Price*x.Quantity), PaymentMethod="Cash on Delivery", PaymentStatus="Pending", Status="Placed" };
        foreach(var line in lines) { line.Product.Stock-=line.Quantity; order.Items.Add(new OrderItem { ProductId=line.Product.Id, ProductName=line.Product.Name, Quantity=line.Quantity, UnitPrice=line.Product.Price }); }
        db.Orders.Add(order); await db.SaveChangesAsync(); Save(new());
        return RedirectToAction(nameof(Confirmation),new{id=order.Id});
    }
    public async Task<IActionResult> Confirmation(int id)
    {
        var order=await db.Orders.Include(o=>o.Items).FirstOrDefaultAsync(o=>o.Id==id && o.UserId==User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        return order==null?NotFound():View(order);
    }
}