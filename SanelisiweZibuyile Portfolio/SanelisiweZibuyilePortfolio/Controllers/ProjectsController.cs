using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SanelisiweZibuyilePortfolio.Controllers
{
    public class ProjectsController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ReservoirHillsClinic()
        {
            return View("ReserviorHillClinic");
        }

        public ActionResult ReserviorHillClinic()
        {
            return RedirectToAction("ReservoirHillsClinic");
        }

        public ActionResult DeloitteAnalytics()
        {
            return View();
        }
    }
}
