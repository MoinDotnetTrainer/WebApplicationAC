using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplicationAC.Controllers
{
    public class StateController : Controller
    {
       [Authorize(Roles ="Admin")]
        public IActionResult Page1()
        {
            ViewBag.vbkey = "Some data coming from Viewbag:" + System.DateTime.Today;
            ViewData["vdkey"] = "Some data coming from View data:" + System.DateTime.Today;
            TempData["tdkey"] = "Some data coming from Temp data:" + System.DateTime.Today;
            HttpContext.Session.SetString("sessionkey","some data from session");
            
            return RedirectToAction("Page4");
           // return View();
        }

        
        public IActionResult Page2()
        {
            ViewBag.res = HttpContext.Session.GetString("sessionkey");
            return View();
        }
        [AllowAnonymous] // any role can accees
        public IActionResult Page3()
        {
            ViewBag.res = HttpContext.Session.GetString("sessionkey");
            return View();
        }
        public IActionResult Page4()
        {
            // first request page1 to page4 --> ref page4 (second req) --> lost

            //ViewBag.data = TempData["tdkey"];
            // tempdata.keep
            //TempData.Keep("tdkey");

            ViewBag.res = HttpContext.Session.GetString("sessionkey");
            ViewBag.data = TempData.Peek("tdkey");


            return View();
        }
    }
}
