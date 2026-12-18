using Microsoft.AspNetCore.Mvc;
using MVC.Models;

namespace MVC.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GetProducts()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Product 1", Price = 10.99m },
                new Product { Id = 2, Name = "Product 2", Price = 19.99m },
                new Product { Id = 3, Name = "Product 3", Price = 5.99m }
            };

            return Json(products);
        }

        public RedirectToActionResult Redirect()
        {
            return RedirectToAction(nameof(GetProducts));
        }

        public ContentResult Content()
        {
            return Content("This is a content result from the ProductController.");
        }
    }
}