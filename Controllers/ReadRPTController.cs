using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ReportManagementSystem.Controllers
{
    public class ReadRPTController : Controller
    {
        // GET: ReadRPT
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Report(string Company)
        {
            return View();
        }
    }
}