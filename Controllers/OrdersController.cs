using ElecTech.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace ElecTech.Controllers;
[Authorize]
public class OrdersController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var id=User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value;
        return View(await db.Orders.Include(o=>o.Items).Where(o=>o.UserId==id).OrderByDescending(o=>o.CreatedAt).ToListAsync());
    }
    public async Task<IActionResult> Track(int id)
    {
        var userId=User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value;
        var order=await db.Orders.Include(o=>o.Items).FirstOrDefaultAsync(o=>o.Id==id && o.UserId==userId);
        return order==null?NotFound():View(order);
    }
}