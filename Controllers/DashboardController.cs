using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace ReportManagementSystem.Controllers
{
    public class DashboardController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            if (Session["ID"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpGet]
        public ActionResult Summary()
        {
            if (Session["ID"] == null)
            {
                Response.StatusCode = 401;
                Response.TrySkipIisCustomErrors = true;
                return Json(new { message = "Authentication is required." }, JsonRequestBehavior.AllowGet);
            }

            var today = DateTime.Today;
            var startDate = today.AddDays(-6);
            var loginDates = Enumerable.Range(0, 7).Select(offset => startDate.AddDays(offset)).ToList();
            var loginCounts = loginDates.ToDictionary(date => date, date => 0);
            var settings = Properties.Settings.Default;

            using (var connection = new SqlConnection(settings.DbConnection))
            {
                connection.Open();

                using (var command = new SqlCommand(@"
                    SELECT
                        (SELECT COUNT(*) FROM [User]) AS UserCount,
                        (SELECT COUNT(*) FROM [User] WHERE [Active] = 1) AS ActiveUserCount,
                        (SELECT COUNT(*) FROM [Company]) AS CompanyCount,
                        (SELECT COUNT(*) FROM [Query]) AS QueryCount,
                        (SELECT COUNT(*) FROM [Report]) AS ReportCount,
                        (SELECT COUNT(*) FROM [Consolidation]) AS ConsolidationCount;", connection))
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException("Dashboard summary data was not returned.");
                    }

                    var userCount = reader.GetInt32(0);
                    var activeUserCount = reader.GetInt32(1);
                    var companyCount = reader.GetInt32(2);
                    var queryCount = reader.GetInt32(3);
                    var reportCount = reader.GetInt32(4);
                    var consolidationCount = reader.GetInt32(5);
                    reader.Close();

                    using (var loginCommand = new SqlCommand(@"
                        SELECT CONVERT(date, [Last_Login]) AS LoginDate, COUNT(*) AS LoginCount
                        FROM [User]
                        WHERE [Last_Login] >= @StartDate AND [Last_Login] < @EndDate
                        GROUP BY CONVERT(date, [Last_Login])
                        ORDER BY LoginDate;", connection))
                    {
                        loginCommand.Parameters.AddWithValue("@StartDate", startDate);
                        loginCommand.Parameters.AddWithValue("@EndDate", today.AddDays(1));

                        using (var loginReader = loginCommand.ExecuteReader())
                        {
                            while (loginReader.Read())
                            {
                                loginCounts[loginReader.GetDateTime(0)] = loginReader.GetInt32(1);
                            }
                        }
                    }

                    return Json(new
                    {
                        userCount,
                        activeUserCount,
                        inactiveUserCount = userCount - activeUserCount,
                        companyCount,
                        queryCount,
                        reportCount,
                        consolidationCount,
                        loginLabels = loginDates.Select(date => date.ToString("ddd")),
                        loginValues = loginDates.Select(date => loginCounts[date]),
                        updatedAt = DateTime.Now.ToString("o")
                    }, JsonRequestBehavior.AllowGet);
                }
            }
        }
    }
}
