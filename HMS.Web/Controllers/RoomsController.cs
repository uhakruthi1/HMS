using Microsoft.AspNetCore.Mvc;

namespace HMS.Webp.Controllers;
public class RoomsController : Controller
{
    public IActionResult Room()
    {
        return View();
    }
}