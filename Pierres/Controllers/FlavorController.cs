using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pierres.Models;

namespace Pierres.Controllers;

public class FlavorsController : Controller
{
    private readonly PierresContext _db;

    public FlavorsController(PierresContext db) => _db = db;

    public IActionResult Index() => View(_db.Flavors.OrderBy(f => f.Type).ToList());

    public IActionResult Details(int id)
    {
        var flavor = _db.Flavors.Include(f => f.Treats).ThenInclude(join => join.Treat)
            .FirstOrDefault(f => f.FlavorId == id);
        return flavor is null ? NotFound() : View(flavor);
    }

    [Authorize]
    public IActionResult Create() => View();

    [Authorize, HttpPost]
    public IActionResult Create([Bind("Type")] Flavor flavor)
    {
        if (!ModelState.IsValid) return View(flavor);
        flavor.Type = flavor.Type.Trim();
        _db.Flavors.Add(flavor);
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public IActionResult Edit(int id)
    {
        var flavor = _db.Flavors.Find(id);
        if (flavor is null) return NotFound();
        PopulateTreats();
        return View(flavor);
    }

    [Authorize, HttpPost]
    public IActionResult Edit(int id, [Bind("Type")] Flavor input, int treatId = 0)
    {
        var flavor = _db.Flavors.Find(id);
        if (flavor is null) return NotFound();
        if (!ModelState.IsValid)
        {
            input.FlavorId = id;
            PopulateTreats();
            return View(input);
        }

        flavor.Type = input.Type.Trim();
        if (treatId != 0 && _db.Treats.Any(t => t.TreatId == treatId) &&
            !_db.TreatFlavor.Any(join => join.TreatId == treatId && join.FlavorId == id))
        {
            _db.TreatFlavor.Add(new TreatFlavor { TreatId = treatId, FlavorId = id });
        }
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public IActionResult AddTreat(int id)
    {
        var flavor = _db.Flavors.Find(id);
        if (flavor is null) return NotFound();
        PopulateTreats();
        return View(flavor);
    }

    [Authorize, HttpPost]
    public IActionResult AddTreat(int id, int treatId)
    {
        if (!_db.Flavors.Any(f => f.FlavorId == id) || !_db.Treats.Any(t => t.TreatId == treatId))
            return NotFound();
        if (!_db.TreatFlavor.Any(join => join.TreatId == treatId && join.FlavorId == id))
        {
            _db.TreatFlavor.Add(new TreatFlavor { TreatId = treatId, FlavorId = id });
            _db.SaveChanges();
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize]
    public IActionResult Delete(int id)
    {
        var flavor = _db.Flavors.Find(id);
        return flavor is null ? NotFound() : View(flavor);
    }

    [Authorize, HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var flavor = _db.Flavors.Find(id);
        if (flavor is null) return NotFound();
        _db.Flavors.Remove(flavor);
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [Authorize, HttpPost]
    public IActionResult DeleteTreat(int joinId)
    {
        var join = _db.TreatFlavor.Find(joinId);
        if (join is null) return NotFound();
        var flavorId = join.FlavorId;
        _db.TreatFlavor.Remove(join);
        _db.SaveChanges();
        return RedirectToAction(nameof(Details), new { id = flavorId });
    }

    private void PopulateTreats() =>
        ViewBag.TreatId = new SelectList(_db.Treats.OrderBy(t => t.Type), "TreatId", "Type");
}
