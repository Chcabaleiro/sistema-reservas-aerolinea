using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using obligatorioDos.Models;

namespace obligatorioDos.Controllers;

public class HomeController : Controller
{


    public IActionResult Index()
    {
        return View();
    }



}
