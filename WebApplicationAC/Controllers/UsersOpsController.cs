using Microsoft.AspNetCore.Mvc;
using WebApplicationAC.Models;

namespace WebApplicationAC.Controllers
{
    public class UsersOpsController : Controller
    {
        public Appdb _db;
        public UsersOpsController() {
            _db = new Appdb();// exe auto 
        }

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
                //data --> db --> EF core 
                // Ef core --> framework in .Net --> communicate iwth the db
                // data manuplication
                // insert update ,delete read etc

                _db.Users.Add(data); // ORM // Insert ops --> backend
                _db.SaveChanges(); // Exe that insert ops
            }
          
                return View();
        }
    }
}
