using Microsoft.AspNetCore.Mvc;
using MVC_Ass_01.Models;

namespace MVC_Ass_01.Controllers
{
    public class ProductController : Controller
    {
        //ModelBinder =>Route Data
        //=> Query String data
        public IActionResult ProductName(int id)
        {
            return View();
        }
        public string Create(Product product)
        {
            return $"Pruduct id  {product.Id} :: {product.Name}";
        }
    }
}
