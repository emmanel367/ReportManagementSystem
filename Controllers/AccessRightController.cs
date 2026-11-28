using DataTables;
using ReportManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Database = DataTables.Database;

namespace ReportManagementSystem.Controllers
{
    public class AccessRightController : Controller
    {
        // GET: AccessRight
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult CRUD()
        {
            var settings = Properties.Settings.Default;
            var formData = HttpContext.Request.Form;

            using (var db = new Database(settings.DbType, settings.DbConnection))
            {
                var response = new Editor(db, "AccessRight", "ID")
                    .Model<ReportManagementSystem.Models.AccessRight>()
                    .Process(formData)
                    .Data();

                return Json(response, JsonRequestBehavior.AllowGet);
            }
        }
    }
}