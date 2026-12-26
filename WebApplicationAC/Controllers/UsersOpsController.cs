using Microsoft.AspNetCore.Mvc;
using WebApplicationAC.Models;

namespace WebApplicationAC.Controllers
{
    public class UsersOpsController : Controller
    {

        [HttpGet]
        public IActionResult RegisterUsers()
        {
            return View();
        }


        [HttpPost]
        public IActionResult RegisterUsers(UsersModel data)
        {
            // data
            // from here data goes to db -->
            // perform validation
            if (ModelState.IsValid) // false
            {
                return Json(new { msg = "All good" });
            }
          
                return View();
        }
    }
}
