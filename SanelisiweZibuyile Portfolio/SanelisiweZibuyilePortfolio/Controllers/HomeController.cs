using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SanelisiweZibuyilePortfolio.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            return Redirect(Url.Action("Index", "Home") + "#about");
        }

        public ActionResult Contact()
        {
            return Redirect(Url.Action("Index", "Home") + "#contact");
        }
    }
}