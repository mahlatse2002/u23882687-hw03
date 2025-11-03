using System;
using System.Web.Mvc;

namespace BikeStore.Web.Controllers
{
    public class HomeController : Controller
    {
        // GET: /Home/Index
        public ActionResult Index()
        {
            ViewBag.Title = "Home";
            ViewBag.Now = DateTime.Now;
            return View();
        }
    }
}
