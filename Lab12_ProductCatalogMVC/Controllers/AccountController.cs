using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProductCatalogMVC.Models;
namespace ProductCatalogMVC.Controllers;
public sealed class AccountController : Controller
{
    private readonly UserManager<IdentityUser> _users;
    private readonly SignInManager<IdentityUser> _signIn;
    public AccountController(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn)
    { _users = users; _signIn = signIn; }
    [AllowAnonymous]
    public IActionResult Register() => View(new RegisterInput());
    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterInput input)
    {
        if (!ModelState.IsValid) return View(input);
        var user = new IdentityUser { UserName = input.Email, Email = input.Email };
        IdentityResult result = await _users.CreateAsync(user, input.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
            return View(input);
        }
        await _users.AddToRoleAsync(user, "User");
        await _signIn.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Products");
    }
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginInput());
    }
    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginInput input, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid) return View(input);
        var result = await _signIn.PasswordSignInAsync(input.Email, input.Password, false, lockoutOnFailure: false);
        if (!result.Succeeded) { ModelState.AddModelError("", "Неправильна пошта або пароль."); return View(input); }
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
        return RedirectToAction("Index", "Products");
    }
    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> Logout()
    {
        await _signIn.SignOutAsync();
        return RedirectToAction("Index", "Products");
    }
    [AllowAnonymous]
    public IActionResult Denied() => View();
}
