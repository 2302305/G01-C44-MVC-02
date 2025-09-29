using Microsoft.AspNetCore.Mvc;

namespace MVC_Ass_01.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
