using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using WebApplicationAC.Models;

namespace WebApplicationAC.Controllers
{
    public class UsersOpsController : Controller
    {
        public Appdb _db;
        public UsersOpsController()
        {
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
                int res = _db.SaveChanges(); // Exe that insert ops , number 0 for failure , 1 for success
                if (res > 0)
                {
                    return RedirectToAction("Login");
                }
            }

            return View();
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Login(LoginModel data)
        {
            if (ModelState.IsValid)
            {

                ClaimsIdentity claimobj = null;
                bool isAuthenticated = false;
                // chk credentails from db 
                var res = (from s in _db.Users select s)
                    .Any(x => x.Email == data.Email && x.Password == data.Password);

                var Userrole = (from s in _db.Users
                                where s.Email == data.Email
                                select s).FirstOrDefault();




                //aditya users
                // Amita , admin
                //gunjan users

                // Identity role based on EMailID
                if (res)
                {
                    claimobj = new ClaimsIdentity(new[] {
                        new Claim (ClaimTypes.Email,data.Email),
                        new Claim(ClaimTypes.Role,Userrole.Role)
                    }, CookieAuthenticationDefaults.AuthenticationScheme);
                    isAuthenticated = true;

                    if (isAuthenticated)
                    {
                        HttpContext.Session.SetString("login", data.Email);
                        var principals = new ClaimsPrincipal(claimobj);
                        var redirect = HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principals);
                        return RedirectToAction("HomePage", redirect);
                    }
                    else
                    {
                        return View();
                    }


                }
                else
                {
                    TempData["errormsg"] = "Invailid Credentials";

                    return View();
                }
            }
            return View();
        }

        public IActionResult HomePage()
        {
            if (HttpContext.Session.GetString("login") == null)
            {
                return RedirectToAction("Login");
            }
            ViewBag.res = HttpContext.Session.GetString("sessionkey");
            return View();
        }


        [HttpGet] // load displayusers I get the data
        public IActionResult DisplayUsers()
        {
            if (HttpContext.Session.GetString("login") == null)
            {
                return RedirectToAction("Login");
            }
            List<UsersModel> data = (from s in _db.Users select s).ToList();
            return View(data); // all 
        }


        [HttpGet]
        public IActionResult EditUsers(int Id)
        {
            if (HttpContext.Session.GetString("login") == null)
            {
                return RedirectToAction("Login");
            }
            UsersModel data = (from s in _db.Users where s.Id == Id select s).FirstOrDefault();
            return View(data); // row
        }

        [HttpPost]
        public IActionResult EditUsers(UsersModel data)
        {
            if (ModelState.IsValid)
            {
                _db.Users.Update(data);
                int res = _db.SaveChanges();
                if (res > 0)
                {
                    return RedirectToAction("DisplayUsers");
                }
            }
            return View();
        }

        [HttpGet]

        public IActionResult DeleteUsers(int Id)
        {
            if (HttpContext.Session.GetString("login") == null)
            {
                return RedirectToAction("Login");
            }
            UsersModel data = (from s in _db.Users where s.Id == Id select s).FirstOrDefault();
            return View(data); // row
        }

        [HttpPost, ActionName("DeleteUsers")]

        public IActionResult DeleteConfirm(int Id)
        {
            var data = _db.Users.Find(Id);
            if (data != null)
            {
                _db.Users.Remove(data);
                int res = _db.SaveChanges();
                if (res > 0)
                {
                    return RedirectToAction("DisplayUsers");
                }
            }
            return View(data); // row
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Testing()
        {

            string str = null;
            TempData["res"] = str.Length;
            return View();
        }

    }
}
