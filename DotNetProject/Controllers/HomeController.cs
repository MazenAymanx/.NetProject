using DotNetProject.Models;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DotNetProject.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
