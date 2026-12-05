using System.Text.Json;
using ElecTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace ElecTech.Controllers;
public class WishlistController(ApplicationDbContext db) : Controller
{
    private const string Key="ElectechWishlist";
    private List<int> Read()=>JsonSerializer.Deserialize<List<int>>(HttpContext.Session.GetString(Key)??"[]")??new();
    public async Task<IActionResult> Index(){var ids=Read();return View(await db.Products.Include(p=>p.Category).Where(p=>ids.Contains(p.Id)).ToListAsync());}
    [HttpPost,ValidateAntiForgeryToken]
    public IActionResult Toggle(int id){var ids=Read();if(ids.Contains(id))ids.Remove(id);else ids.Add(id);HttpContext.Session.SetString(Key,JsonSerializer.Serialize(ids));return RedirectToAction(nameof(Index));}
}