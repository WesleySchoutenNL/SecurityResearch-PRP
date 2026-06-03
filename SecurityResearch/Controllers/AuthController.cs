using Microsoft.AspNetCore.Mvc;
using SecurityResearch.Models;
using SecurityResearch.Repositories.Interfaces;
using SecurityResearch.Services.Interfaces;
using System.Configuration;

namespace SecurityResearch.Controllers;

public class AuthController : Controller
{
    private readonly IAuthService _authService;
    private readonly IWebHostEnvironment _hostEnvironment;  // ← TOEVOEGEN!
    private readonly IConfiguration _configuration;



    public AuthController(IAuthService authService, IWebHostEnvironment hostEnvironment, IConfiguration configuration)
    {
        _authService = authService;
        _hostEnvironment = hostEnvironment;
        _configuration = configuration;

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
        bool useVulnerable = _configuration.GetValue<bool>("UseVulnerableImplementation");

        // ✅ VEILIG: Debug endpoint verborgen in Secure mode
        if (!useVulnerable)
            return NotFound(); // 404 error - pagina bestaat niet

        // ❌ KWETSBAAR: Debug info zichtbaar in Vulnerable mode
        return Ok(new
        {
            AppVersion = "1.0.0",
            Database = "MySQL",
            Environment = "Development",
            ConnectionString = "Server=localhost;..."
        });
    }

    [HttpPost]
    public IActionResult Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = _authService.Register(model.Username, model.Password, model.Email);

        if (result.Success)
            return RedirectToAction("Login");

        ViewBag.Error = result.ErrorMessage;
        return View(model);
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }
}