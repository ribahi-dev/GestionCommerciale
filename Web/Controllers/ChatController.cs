using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Data;

namespace Web.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly MyDbContext _DB;

        public IActionResult Index()
        {
            return View();
        }
    }
}
