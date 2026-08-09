using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page UI changes from dev2.";
            return View();
        }

        public ActionResult Contact()
        {
            return Content("This is the contact page changes by dev1.");
        }
    }
}