using MVC_example.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_example.Controllers
{
    public class StuController : Controller
    {
        // GET: Stu
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        // receives the submitted form and sends the model to the Details view
        [HttpPost]
        public ActionResult Index(Student s)
        {
            return View("Details", s);
        }
    }
}