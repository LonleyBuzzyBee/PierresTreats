using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pierres.Models;

namespace Pierres.Controllers;

public class HomeController : Controller
{
    private readonly PierresContext _db;

    public HomeController(PierresContext db) => _db = db;

    [HttpGet("/")]
    public IActionResult Index()
    {
        var treats = _db.Treats.AsNoTracking()
            .Include(treat => treat.Flavors).ThenInclude(join => join.Flavor)
            .OrderBy(treat => treat.Type)
            .ToList();
        return View(treats);
    }

    [HttpGet]
    public IActionResult Error() => View();
}
