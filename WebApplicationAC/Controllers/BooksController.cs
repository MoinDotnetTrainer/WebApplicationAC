using Microsoft.AspNetCore.Mvc;
using WebApplicationAC.Models;

namespace WebApplicationAC.Controllers
{
    public class BooksController : Controller
    {

        public Appdb _db;
        public BooksController() {
            _db = new Appdb();
        }

        [HttpGet]
        public IActionResult AddBooks()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddBooks(BooksModel data)
        {
            if (ModelState.IsValid)
            {
                _db.Books.Add(data);
                _db.SaveChanges();
            }
            return View();
        }
    }
}
