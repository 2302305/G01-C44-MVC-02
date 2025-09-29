using Microsoft.AspNetCore.Mvc;

namespace MVC_Ass_01.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        //public string Index(string name)
        //{
        //    return $"Hello {name}";
        //}
        public IActionResult Index(string name)
        {
            //var result = new ContentResult();
            //result.Content = name;
            //result.StatusCode = StatusCodes.Status200OK ;
            //result.StatusCode = (int)HttpStatusCode.OK;
            //result.ContentType = "application/json";
            //Razor View
            return View();
        }
        public RedirectResult Update()
        {

            var result = new RedirectResult("https://www.youtube.com/");
            return result;

        }
        public RedirectToActionResult UpdateAction()
        {

            //var result = new RedirectToActionResult(nameof(ProductController.ProductName), "Product", new { id = 100 });
            //return result;
            return RedirectToAction(nameof(ProductController.ProductName), "Product", new { id = 100 });

        }
        public IActionResult Index()
        {
            return Content("Hello from Index action");
        }
        public IActionResult Index2()
        {
            return RedirectToAction("Index", "Product", new { id = 1233456 });
        }
        //JsonResult
        //NotFoundResult
        //BadRequestObjectResult
        //ViewResult
    }
}
