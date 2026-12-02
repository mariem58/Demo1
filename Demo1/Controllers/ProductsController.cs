using Demo1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Demo1.Controllers
{
    //[Route("/Test/[action]")]
    public class ProductsController : Controller
    {
        public IActionResult Search([FromRoute (Name ="id")] int code, [FromQuery(Name ="ID2")] int otherId)
        {
            return View();
        }
        //Baseurl/Products/Index
        public ViewResult Index()
        {
            //var result= new ViewResult();
            //return result;
            return View();
            //return RedirectToRoute("Members");
        }

        //baseurl/json
        //[HttpGet("json")]
        public JsonResult GetJsonData()
        {
            var products = new List<Product>()
            {
                new Product { Id = 1, name = "LapTop" },
                new Product { Id = 2, name = "PC" },
                new Product { Id = 3, name = "AC" },
            };
            return Json(products);
        }

        public JsonResult GetProducts()
        {
            var products = new List<Product>()
            {
                new Product { Id = 1, name = "LapTop" },
                new Product { Id = 2, name = "PC" },
                new Product { Id = 3, name = "AC" },
            };
            return Json(products);
        }

        public RedirectToActionResult Redirect() { 
            return RedirectToAction(nameof(GetProducts));
        }

        public ContentResult ContentPlainText()
        {
            return Content("<h1>Hello Content for Plain Text</h1>","text/html");
        }

        public FileResult DownloadFile() {
            var filepath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "css", "site.css");
            var fileBytes=System.IO.File.ReadAllBytes(filepath);
            return File(fileBytes, "text/css", "MyCSS.css");
        }

        public RedirectResult RedirecToFacebook() {
            return Redirect("https://www.facebook.com/");
        }
    }
}
