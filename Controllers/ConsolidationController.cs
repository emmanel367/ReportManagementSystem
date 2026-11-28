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
    public class ConsolidationController : Controller
    {
        // GET: Consolidation
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult CRUD()
        {
            try
            {
                var formData = HttpContext.Request.Form;
                var settings = ReportManagementSystem.Properties.Settings.Default;
                var connName = ConfigurationManager.AppSettings["ConnectionStringName"] ?? "DefaultConnection";
                var connSetting = WebConfigurationManager.ConnectionStrings[connName];

                using (var db = new Database(settings.DbType, settings.DbConnection))
                {
                    var response = new Editor(db, "Consolidation", "ID")
                        // Consolidation
                        .Model<Models.Consolidation>("Consolidation")

                        // Database
                        .Model<Models.Database>("Database")
                        .LeftJoin("dbo.Database", "Database.ID", "=", "Consolidation.DatabaseID")
                        .Field(new Field("Consolidation.DatabaseID")
                            .Options("dbo.Database", "ID", "ID")
                            .Validator(Validation.DbValues( new ValidationOpts { Empty = false }
                            ))
                        )

                        // Query
                        .Model<Models.Query>("Query")
                        .LeftJoin("dbo.Query", "Query.ID", "=", "Consolidation.QueryID")
                        .Field(new Field("Consolidation.QueryID")
                            .Options("dbo.Query", "ID", "ID")
                            .Validator(Validation.DbValues( new ValidationOpts { Empty = false }
                            ))
                        )

                        // Report
                        .Model<Models.Report>("Report")
                        .LeftJoin("dbo.Report", "Report.ID", "=", "Consolidation.ReportID")
                        .Field(new Field("Consolidation.ReportID")
                            .Options("dbo.Report", "ID", "ID")
                            .Validator(Validation.DbValues( new ValidationOpts { Empty = false }
                            ))
                        )

                        .Process(formData)
                        .Data();

                    return Json(response, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
