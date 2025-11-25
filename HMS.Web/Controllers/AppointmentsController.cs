using Microsoft.AspNetCore.Mvc;

namespace HMS.Webp.Controllers;
public class AppointmentsController : Controller
{
    public IActionResult Appointment()
    {
        return View();
    }
}