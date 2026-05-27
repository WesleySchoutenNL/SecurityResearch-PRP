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

    [HttpGet]
    public IActionResult TestError()
    {
        try
        {
            // Dit zal een database error geven
            var user = _authService.Login("admin", "wrong");
            throw new Exception("Opzettelijke fout voor testing");
        }
        catch (Exception ex)
        {
            // ❌ KWETSBAAR: Stack trace tonen
            return Ok($"Error: {ex.Message}\n{ex.StackTrace}");
        }
    }

    [HttpGet]
    public IActionResult Debug()
    {
        // ❌ KWETSBAAR: Gevoelige informatie tonen
        return Ok(new
        {
            AppVersion = "1.0.0",
            Database = "MySQL",
            Environment = "Development",
            ConnectionString = "Server=localhost;..." // SUPER KWETSBAAR!
        });
    }
}