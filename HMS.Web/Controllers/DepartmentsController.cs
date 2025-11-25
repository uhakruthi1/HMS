using Microsoft.AspNetCore.Mvc;

namespace HMS.Webp.Controllers;
public class DepartmentsController : Controller
{
    public IActionResult Department()
    {
        return View();
    }
}