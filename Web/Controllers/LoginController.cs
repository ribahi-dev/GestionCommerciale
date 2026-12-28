using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Web.Data;
using Web.Entities;
using Web.Models;

namespace Web.Controllers
{
    [Authorize]
    public class LoginController : Controller
    {

        private readonly MyDbContext _DB;
        public LoginController(MyDbContext myDb)
        {
            _DB = myDb; 
        }

        [HttpGet]
        [AllowAnonymous]

        public IActionResult Index()
        {
            return View();
        }


// Dans LoginController
[HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Index(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = _DB.Users.FirstOrDefault(a =>
            a.Password == model.Password && a.EMail == model.Email);

        if (user is null)
        {
            ViewData["Message"] = "Utilisateur introuvable";
            return View(model);
        }

        var claims = new[]
        {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.FirstName),
        new Claim(ClaimTypes.Email, user.EMail)
            };

        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme, principal);

        return RedirectToAction("Index", "Conversation");
    }


    [HttpGet]
        [AllowAnonymous]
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
        [AllowAnonymous]

        public IActionResult Registre(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {

                User user =  new User();

                user.FirstName = model.FullName;
                user.EMail = model.Email;
                user.Password = model.Password;


                _DB.Users.Add(user);
                _DB.SaveChanges();
            }
            return View(model);
        }



    }
}
  