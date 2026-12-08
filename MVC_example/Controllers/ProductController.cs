using MVC_example.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_example.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(Product p)
        {
            // fixed price for each product
            if (p.ProductName == "Laptop")
                p.PricePerItem = 50000;
            else if (p.ProductName == "Mobile")
                p.PricePerItem = 20000;
            else if (p.ProductName == "Television")
                p.PricePerItem = 30000;
            else if (p.ProductName == "Refrigerator")
                p.PricePerItem = 25000;

            p.TotalCost = p.Quantity * p.PricePerItem;
            return View("Result", p);
        }
    }
}