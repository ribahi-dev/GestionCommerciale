using Microsoft.AspNetCore.Mvc;
using Web.Data;

namespace Web.Controllers
{
    public class ChatController : Controller
    {
        private readonly MyDbContext _DB;

        public IActionResult Index()
        {
            return View();
        }
    }
}
