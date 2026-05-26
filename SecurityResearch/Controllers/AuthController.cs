using Microsoft.AspNetCore.Mvc;
using SecurityResearch.Models;
using SecurityResearch.Services.Interfaces;

namespace SecurityResearch.Controllers;

public class AuthController : Controller
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        var result = _authService.Login(model.Username, model.Password);

        if (result.Success)
        {
            HttpContext.Session.SetString("username", result.User!.Username);
            return RedirectToAction("Index", "Dashboard");
        }

        ViewBag.Error = result.ErrorMessage;
        return View(model);
    }
}