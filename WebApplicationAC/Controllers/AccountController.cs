using Microsoft.AspNetCore.Mvc;

namespace WebApplicationAC.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
