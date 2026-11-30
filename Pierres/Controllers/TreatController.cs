using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pierres.Models;
using Pierres.ViewModels;

namespace Pierres.Controllers;

public class TreatsController : Controller
{
    private readonly PierresContext _db;

    public TreatsController(PierresContext db) => _db = db;

    public IActionResult Index() => View(_db.Treats
        .Include(t => t.Flavors).ThenInclude(join => join.Flavor)
        .OrderBy(t => t.Type).ToList());

    public IActionResult Details(int id)
    {
        var treat = _db.Treats.Include(t => t.Flavors).ThenInclude(join => join.Flavor)
            .FirstOrDefault(t => t.TreatId == id);
        return treat is null ? NotFound() : View(treat);
    }

    [Authorize]
    public IActionResult Create()
    {
        PopulateFlavors();
        return View(new TreatFormViewModel());
    }

    [Authorize, HttpPost]
    public IActionResult Create(TreatFormViewModel input)
    {
        ValidatePrice(input.Price);
        if (input.FlavorId is null)
            ModelState.AddModelError(nameof(input.FlavorId), "Choose a flavor for this treat.");
        else if (!_db.Flavors.Any(f => f.FlavorId == input.FlavorId))
            ModelState.AddModelError(nameof(input.FlavorId), "Choose an available flavor.");

        if (!ModelState.IsValid)
        {
            PopulateFlavors(input.FlavorId);
            return View(input);
        }

        var treat = new Treat { Type = input.Type.Trim(), ImageUrl = input.ImageUrl?.Trim(), Ingredients = input.Ingredients?.Trim(), PriceCents = (long)(input.Price * 100) };
        treat.Flavors.Add(new TreatFlavor { FlavorId = input.FlavorId!.Value });
        _db.Treats.Add(treat);
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public IActionResult Edit(int id)
    {
        var treat = _db.Treats.Include(t => t.Flavors).FirstOrDefault(t => t.TreatId == id);
        if (treat is null) return NotFound();
        PopulateFlavors();
        ViewBag.TreatId = id;
        return View(new TreatFormViewModel { Type = treat.Type, ImageUrl = treat.ImageUrl, Ingredients = treat.Ingredients, Price = treat.PriceCents / 100m });
    }

    [Authorize, HttpPost]
    public IActionResult Edit(int id, TreatFormViewModel input)
    {
        var treat = _db.Treats.Find(id);
        if (treat is null) return NotFound();
        ValidatePrice(input.Price);
        if (input.FlavorId is not null && !_db.Flavors.Any(f => f.FlavorId == input.FlavorId))
            ModelState.AddModelError(nameof(input.FlavorId), "Choose an available flavor.");

        if (!ModelState.IsValid)
        {
            PopulateFlavors(input.FlavorId);
            ViewBag.TreatId = id;
            return View(input);
        }

        treat.Type = input.Type.Trim();
        treat.ImageUrl = input.ImageUrl?.Trim();
        treat.Ingredients = input.Ingredients?.Trim();
        treat.PriceCents = (long)(input.Price * 100);
        if (input.FlavorId is int flavorId &&
            !_db.TreatFlavor.Any(join => join.TreatId == id && join.FlavorId == flavorId))
        {
            _db.TreatFlavor.Add(new TreatFlavor { TreatId = id, FlavorId = flavorId });
        }
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public IActionResult Delete(int id)
    {
        var treat = _db.Treats.Find(id);
        return treat is null ? NotFound() : View(treat);
    }

    [Authorize, HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var treat = _db.Treats.Find(id);
        if (treat is null) return NotFound();
        _db.Treats.Remove(treat);
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    private void ValidatePrice(decimal price)
    {
        if (price * 100 != decimal.Truncate(price * 100))
            ModelState.AddModelError("Price", "Use no more than two decimal places.");
    }

    private void PopulateFlavors(int? selectedId = null)
    {
        var flavors = _db.Flavors.OrderBy(f => f.Type).ToList();
        ViewBag.Flavors = new SelectList(flavors, "FlavorId", "Type", selectedId);
        ViewBag.HasFlavors = flavors.Count > 0;
    }
}
