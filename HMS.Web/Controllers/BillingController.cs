using Microsoft.AspNetCore.Mvc;

namespace HMS.Webp.Controllers;
public class BillingController : Controller
{
    public IActionResult Billing()
    {
        return View();
    }
}