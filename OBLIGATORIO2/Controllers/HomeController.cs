using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OBLIGATORIO2.Models;

namespace OBLIGATORIO2.Controllers;

public class HomeController : Controller
{
  

    public IActionResult Index()
    {
        return View();
    }


}
