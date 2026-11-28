using DataTables;
using ReportManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Database = DataTables.Database;

namespace ReportManagementSystem.Controllers
{
    public class UserGroupController : Controller
    {
        // GET: UserGroup
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult CRUD()
        {
            var settings = Properties.Settings.Default;
            var formData = HttpContext.Request.Form;
            var connName = ConfigurationManager.AppSettings["ConnectionStringName"] ?? "DefaultConnection";
            var connSetting = WebConfigurationManager.ConnectionStrings[connName];


            using (var db = new Database(settings.DbType, settings.DbConnection))
            {
                var response = new Editor(db, "UserGroup", "ID")
                    .Model<ReportManagementSystem.Models.UserGroup>()
                    .Process(formData)
                    .Data();

                return Json(response, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
