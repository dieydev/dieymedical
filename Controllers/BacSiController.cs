using Microsoft.AspNetCore.Mvc;

namespace DieyMedical.Controllers
{
    public class BacSiController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }
    }
}
