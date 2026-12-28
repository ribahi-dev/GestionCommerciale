using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    [Authorize]

    public class SettingsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
