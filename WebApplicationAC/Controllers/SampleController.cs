using Microsoft.AspNetCore.Mvc;

namespace WebApplicationAC.Controllers
{
    public class SampleController : Controller
    {
        // ACtionMethods

        // IACtionResult 

        public IActionResult Demo()
        {
            return View(); // UI
        }

        public IActionResult Add()
        {
            int x = 34, y = 564, z;
            z = x + y;
            TempData["res"] = z; // Result will be transfered to UI
            return View();
        }


        [HttpGet]
        public IActionResult Sub()
        {
            // Insted of hardcoding the values, we can take the values from UI using Request.Form collection
            // taking value dyanically at runtime

            return View();
        }

        [HttpPost]
        public IActionResult Sub(string s)
        {
            int x = Convert.ToInt32(Request.Form["x"].ToString());
            int y = Convert.ToInt32(Request.Form["y"].ToString());

            int z = x - y;
            TempData["res"] = z;
            return View();
        }

            // x & y --> controller (Logic task) x-y


            [HttpGet]
        public IActionResult GetDateTime()
        {
            TempData["Date"] = System.DateTime.Now.ToLongTimeString();
            return View();
        }

        [HttpPost] // exe on submit click
        public IActionResult GetDateTime(string s)
        {
            TempData["Date"] = System.DateTime.Now.ToLongTimeString();
            return View();
        }
    }
}
