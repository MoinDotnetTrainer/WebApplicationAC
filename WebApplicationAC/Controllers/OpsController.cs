using Microsoft.AspNetCore.Mvc;
using WebApplicationAC.Models;

namespace WebApplicationAC.Controllers
{
    public class OpsController : Controller
    {

        [HttpGet]
        public IActionResult Hrs2Seconds()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Hrs2Seconds(HrsValue data)
        {
            int finalres = data.Hrs * 3600;
            TempData["res"] = finalres;
            return View();
        }
    }
}
