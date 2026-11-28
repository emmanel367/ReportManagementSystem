using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using System.Web.Security;
using ReportManagementSystem.Models;
using ReportManagementSystem.Helpers;

namespace ReportManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly string connectionString;
        public HomeController()
        {
            // Prefer the named connection string "ReportManagementSystem" so HomeController and ReportController
            // use the same database connection. If it's not present, fall back to AppSettings["ConnectionStringName"]
            // or "DefaultConnection" to preserve existing behavior.
            var connSetting = ConfigurationManager.ConnectionStrings["ReportManagementSystem"];
            var conn = ReportManagementSystem.Properties.Settings.Default.ConnectionString_RptMgr;

            if (connSetting == null || string.IsNullOrWhiteSpace(connSetting.ConnectionString))
            {
                var connName = ConfigurationManager.AppSettings["ConnectionStringName"] ?? "DefaultConnection";
                connSetting = WebConfigurationManager.ConnectionStrings[connName];
            }

            if (connSetting == null || string.IsNullOrWhiteSpace(connSetting.ConnectionString))
            {
                throw new ConfigurationErrorsException("Connection string 'ReportManagementSystem' not found and no fallback connection configured.");
            }

            connectionString = connSetting.ConnectionString;
        }

        [AllowAnonymous]
        public ActionResult Index()
        {
            return View();
        }
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public JsonResult Login(Models.Login login)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new { message = "InvalidModel" }, JsonRequestBehavior.AllowGet);
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("SP_Login", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = login.Username ?? (object)DBNull.Value;
                    cmd.Parameters.Add("@Password", SqlDbType.VarChar, 100).Value = login.Password ?? (object)DBNull.Value;

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            bool active = Convert.ToBoolean(reader["Active"]);
                            if (!active)
                            {
                                return Json(new { message = "Inactive_Account" }, JsonRequestBehavior.AllowGet);
                            }

                            // SESSION VALUES
                            Session["ID"] = reader["ID"];
                            Session["Username"] = reader["Username"];
                            Session["Email"] = reader["Email"];
                            Session["UserGroupID"] = reader["UserGroupID"];
                            Session["FirstName"] = reader["FirstName"];
                            Session["LastName"] = reader["LastName"];

                            int userId = Convert.ToInt32(reader["ID"]);
                            var permissions = PermissionHelper.GetUserPermissions(userId);
                            bool resetPassword = Convert.ToBoolean(reader["Reset_Password"]);


                            return Json(new
                            {
                                message = "Success",
                                userId = reader["ID"],
                                username = reader["Username"],
                                userGroupId = reader["UserGroupID"],
                                permissions
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
                }

                return Json(new { message = "Invalid Username or Password" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { message = "Error", error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult Dashboard()
        {
            if (Session["ID"] == null)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Username = Session["Username"];
            ViewBag.FirstName = Session["FirstName"];
            ViewBag.LastName = Session["LastName"];

            return View();
        }

        [HttpGet]
        public ActionResult Logout()
        {
            try
            {
                Session.Clear();
                Session.Abandon();

                if (Request.Cookies[FormsAuthentication.FormsCookieName] != null)
                {
                    var cookie = new System.Web.HttpCookie(FormsAuthentication.FormsCookieName, "")
                    {
                        Expires = DateTime.Now.AddDays(-1)
                    };
                    Response.Cookies.Add(cookie);
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return RedirectToAction("Index");
            }
        }
    }
}