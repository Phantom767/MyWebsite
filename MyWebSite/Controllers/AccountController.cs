using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyWebSite.Models;

namespace MyWebSite.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<IdentityUser> _signInManager;

    public AccountController(SignInManager<IdentityUser> signInManager)
    {
        _signInManager = signInManager;
    }

    [HttpGet]
    public async Task<IActionResult> Login(string? returnUrl)
    {
        //Целенаправленно завершаем текущий сеанс работы перед новым логином
        await _signInManager.SignOutAsync();

        //Раздел сайта (URL), куда перенаправить пользователя после успешного логина
        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginViewModel());
        // var user = User.Identity;
        // if (user != null && user.IsAuthenticated)        
        // {
        //     return Redirect(returnUrl ?? "/");
        // }
        // return View(new LoginViewModel());
        
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl)
    {
        if (ModelState.IsValid)
        {
            var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, false);
            if (result.Succeeded)
                return Redirect(returnUrl ?? "/");
            ModelState.AddModelError(nameof(LoginViewModel.UserName), "Неверный логин или пароль");
        }
        return View(model);
    }
    
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}