using Microsoft.AspNetCore.Mvc;
using DemoMVC.Models; // asssuming you have a Models namspace for your models


namespace DemoMVC.Controllers
{
    public class ProductsController : Controller
    { // Controllers are responsible for handiling user rreq and returning responses
        //get: /Products/Index
        public IActionResult Index()
        {
            var products = new List<Product>
            {
                new Product {Id =1 ,Name = "Laptop", Price=999.00M},
                new Product {Id = 2, Name = "Mouse", Price=250.00M},
                new Product {Id = 3, Name = "Printer", Price=550.00M}
            };
            return View(products);
        }

        // get: /Products/Create (Displaying form)
        public  IActionResult Create()
        {   
            return View(); // returns the view for creating a new product via form
        }


        //Post: /Products/Create (Handiling form submissions)
        [HttpPost]
        public IActionResult Create(Product product)
        {
            if(ModelState.IsValid) // checking the validation rules
            {
                //saving to db
                return RedirectToAction("Index");
                //redirecting  to Index action after successful creation
            }
            return View(product);
        }
    }
}
