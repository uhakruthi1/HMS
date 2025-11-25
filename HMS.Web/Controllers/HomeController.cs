using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using HMS.Web.Models;

namespace HMS.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
    public IActionResult Dashboard()
    {
        return View();
    }
    public IActionResult Privacy()
    {
        return View();
    }

}
