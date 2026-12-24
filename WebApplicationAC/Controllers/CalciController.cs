using Microsoft.AspNetCore.Mvc;
using WebApplicationAC.Models;

namespace WebApplicationAC.Controllers
{
    public class CalciController : Controller
    {
        [HttpGet] // Exe on Load
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]  // Exe on SUbmit
        public IActionResult Add(Values obj)
        {

            // Calci
            int z = obj.x + obj.y;
            TempData["res"] = z;
            return View();
        }

        [HttpGet] // Exe on Load
        public IActionResult Sub()
        {
            return View();
        }
        [HttpPost]  // Exe on SUbmit
        public IActionResult Sub(Values obj)
        {

            // Calci
            int z = obj.x - obj.y;
            TempData["res"] = z;
            return View();
        }
    }
}
