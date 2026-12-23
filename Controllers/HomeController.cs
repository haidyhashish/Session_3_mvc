using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();

    public IActionResult Error() => Content("Something went wrong.");
}
