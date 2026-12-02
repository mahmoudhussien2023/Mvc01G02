using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Mvc01G02.Models;

namespace Mvc01G02.Controllers
{
    public class ProductController: Controller
    {
        //[HttpGet] // bsseurl/product/ProductGetById
        //public Product ProductGetById ( int id)
        //{
        //    return new Product() { id = 1, Name = "Iphone 15 Pro Max", Price = 45000 };
        //}

        //[HttpGet] // /product/GetProducts
        //public List<Product> GetProducts(int id)
        //{
        //    return new List<Product>()
        //    {
        //        new Product {id = 1, Name= "laptop", Price= 34000},
        //        new Product {id = 2, Name= "iphone", Price= 24000},
        //        new Product {id = 3, Name= "airpods", Price= 3000},
                
        //    };

            
        //}

        public JsonResult GetProduct(int id)
        {
            return new JsonResult(new List<Product> {

                        new Product {id = 1, Name= "laptop", Price= 34000},
                        new Product {id = 2, Name= "iphone", Price= 24000},
                        new Product {id = 3, Name= "airpods", Price= 3000},
            });
        }

        [HttpGet]
        public ViewResult Index()
        {
            return new ViewResult();
        }

        [HttpGet] // baseurl /product/FileDownload
        public FileContentResult FileDownload()
        {
            var data = System.IO.File.ReadAllBytes("wwwroot/files/database.txt");
            return new FileContentResult(data , "application/txt");
        }

        [HttpGet] // baseurl//product/redirecttourl
        public RedirectResult redirectToUrl()
        {
            return new RedirectResult("https://www.google.com");
        }

        [HttpGet] //product/redirectAction
        public RedirectToActionResult redirectAction()
        {
            return new RedirectToActionResult("redirectToUrl","product", null);
        }


        public IActionResult Test(int id)
        {
            if (id == 1)
                return View();
            else if (id == 2)
                return Redirect("https://www.facebook.com");
            else if (id == 3)
                return Json(new Product { id = 1, Name = "iphone", Price = 300 });
            else
                return View();
        }
    }
}
