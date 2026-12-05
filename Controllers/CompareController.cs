using ElecTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace ElecTech.Controllers;
public class CompareController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? ids)
    {
        var selected=(ids ?? "").Split(',',StringSplitOptions.RemoveEmptyEntries).Select(x=>int.TryParse(x,out var id)?id:0).Where(x=>x>0).Distinct().Take(3).ToList();
        ViewBag.SelectedIds=string.Join(",",selected);
        return View(await db.Products.Include(p=>p.Category).Where(p=>selected.Contains(p.Id)).ToListAsync());
    }
}