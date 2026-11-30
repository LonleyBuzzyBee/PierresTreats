using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pierres.Models;

namespace Pierres.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly PierresContext _db;

    public CartController(PierresContext db) => _db = db;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public IActionResult Index()
    {
        var items = _db.CartItems.AsNoTracking().Include(item => item.Treat)
            .Where(item => item.UserId == UserId).OrderBy(item => item.Treat.Type).ToList();
        return View(items);
    }

    [HttpPost]
    public IActionResult Add(int treatId, int quantity = 1)
    {
        if (quantity is < 1 or > 99) return BadRequest();
        var treat = _db.Treats.Find(treatId);
        if (treat is null) return NotFound();
        if (treat.PriceCents <= 0)
        {
            TempData["CartMessage"] = "This treat needs a price before it can be added to the cart.";
            return RedirectToAction("Details", "Treats", new { id = treatId });
        }

        var item = _db.CartItems.SingleOrDefault(item => item.UserId == UserId && item.TreatId == treatId);
        if (item is null)
            _db.CartItems.Add(new CartItem { UserId = UserId, TreatId = treatId, Quantity = quantity });
        else
            item.Quantity = Math.Min(99, item.Quantity + quantity);
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Update(int id, int quantity)
    {
        if (quantity is < 0 or > 99) return BadRequest();
        var item = _db.CartItems.SingleOrDefault(item => item.CartItemId == id && item.UserId == UserId);
        if (item is null) return NotFound();
        if (quantity == 0) _db.CartItems.Remove(item);
        else item.Quantity = quantity;
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Checkout()
    {
        var cart = await _db.CartItems.Include(item => item.Treat)
            .Where(item => item.UserId == UserId).ToListAsync();
        if (cart.Count == 0) return RedirectToAction(nameof(Index));
        if (cart.Any(item => item.Treat.PriceCents <= 0))
        {
            TempData["CartMessage"] = "A treat in your cart no longer has a valid price.";
            return RedirectToAction(nameof(Index));
        }

        var order = new BakeryOrder
        {
            UserId = UserId,
            TotalCents = cart.Sum(item => checked(item.Treat.PriceCents * item.Quantity)),
            Items = cart.Select(item => new BakeryOrderItem
            {
                TreatId = item.TreatId,
                TreatName = item.Treat.Type,
                UnitPriceCents = item.Treat.PriceCents,
                Quantity = item.Quantity
            }).ToList()
        };
        _db.BakeryOrders.Add(order);
        _db.CartItems.RemoveRange(cart);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Confirmation), new { id = order.BakeryOrderId });
    }

    public IActionResult Confirmation(int id)
    {
        var order = _db.BakeryOrders.AsNoTracking().Include(order => order.Items)
            .SingleOrDefault(order => order.BakeryOrderId == id && order.UserId == UserId);
        return order is null ? NotFound() : View(order);
    }

    public IActionResult Orders()
    {
        var orders = _db.BakeryOrders.AsNoTracking().Include(order => order.Items)
            .Where(order => order.UserId == UserId)
            .OrderByDescending(order => order.CreatedUtc).ToList();
        return View(orders);
    }
}
