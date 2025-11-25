using Microsoft.AspNetCore.Mvc;

namespace HMS.Webp.Controllers;
public class PatientsController : Controller
{
    public IActionResult Patient()
    {
        return View();
    }
}