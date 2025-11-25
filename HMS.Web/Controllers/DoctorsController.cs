using Microsoft.AspNetCore.Mvc;

namespace HMS.Webp.Controllers;
public class DoctorsController : Controller
{
    public IActionResult Doctor()
    {
        return View();
    }
}