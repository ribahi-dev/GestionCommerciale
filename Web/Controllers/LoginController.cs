using Microsoft.AspNetCore.Mvc;
using Web.Data;
using Web.Entities;
using Web.Models;

namespace Web.Controllers
{
    public class LoginController : Controller
    {

        private readonly MyDbContext _DB;
        public LoginController(MyDbContext myDb)
        {
            _DB = myDb; 
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Registre()
        {
            ViewData["Titre"] = "Accueil";
            ViewData["Date"] = DateTime.Now;

            ViewBag.User = "Said WAHID";
            ViewBag.Age = 40;


            var s = 12;

            dynamic a = 12;
            a = "said wahid";

            ViewData["Profil"] = new List<string>
    {
        "Admin", "Utilisateur", "Autre"
    };

            return View();
        }

        [HttpPost]
        public IActionResult Registre(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {

                User user =  new User();

                user.FirstName = model.FullName;

                _DB.Users.Add(user);
                _DB.SaveChanges();
            }
            return View(model);
        }
    }
}
  