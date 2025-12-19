using Microsoft.AspNetCore.Mvc;

namespace Front_To_Back_Business.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
