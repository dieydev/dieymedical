using Microsoft.AspNetCore.Mvc;

namespace DieyMedical.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
