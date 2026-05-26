using Microsoft.AspNetCore.Mvc;

namespace SecurityResearch.Controllers;

public class DashboardController : Controller
{
    public IActionResult Index()
    {
        //Kwetsbaar: geen sessie check
        //Veilig: wel sessie check
        var username = HttpContext.Session.GetString("username");

        if (username == null)
            return RedirectToAction("Login", "Auth");

        ViewBag.Username = username;
        return View();
    }
}