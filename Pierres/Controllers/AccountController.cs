using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pierres.Models;
using Pierres.ViewModels;

namespace Pierres.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signIn;

    public AccountController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn)
    {
        _users = users;
        _signIn = signIn;
    }

    public IActionResult Index() => View();

    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
        var result = await _users.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        await _signIn.SignInAsync(user, isPersistent: false);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _signIn.PasswordSignInAsync(model.Email, model.Password,
            isPersistent: false, lockoutOnFailure: true);
        if (result.Succeeded) return RedirectToAction(nameof(Index));

        ModelState.AddModelError(string.Empty,
            result.IsLockedOut ? "Account temporarily locked. Please try again later." : "Invalid login attempt.");
        return View(model);
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> LogOff()
    {
        await _signIn.SignOutAsync();
        return RedirectToAction(nameof(Index));
    }
}
