using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.Configuration;
using System.Web.Mvc;

namespace ReportManagementSystem.Controllers
{
    public class ReportController : Controller
    {
        // GET: Report
        public ActionResult Index(string Company="", string Report = "", int Period = 0, int Period2 = 0)
        {
            var settings = ReportManagementSystem.Properties.Settings.Default;
            var connName = ConfigurationManager.AppSettings["ConnectionStringName"] ?? "DefaultConnection";
            var connSetting = WebConfigurationManager.ConnectionStrings[connName];

            string Full_Report_Path = "";

            try
            {
                //1. Get the consolidation details
                string ConnectionString_RptMgr = settings.ConnectionString_RptMgr;// "Server=LocalHost;Database=ReportManagementSystem;Trusted_Connection=True;";
                string SQL_RptMgr = @"
                    SELECT
	                    CPY.[Description] AS [Company]	
	                    ,DB.[Description] AS [Database]
                        ,DB.[PhysicalName] AS [DatabasePhysicalName]
	                    ,QRY.[Description] AS [Query]
	                    ,RPT.[Description] AS [Report]
                    FROM [Consolidation] AS CON
                    LEFT JOIN [Database] AS DB ON CON.DatabaseID = DB.ID
                    LEFT JOIN [Company] AS CPY ON DB.CompanyID = CPY.ID
                    LEFT JOIN [Query] AS QRY ON CON.QueryID = QRY.ID
                    LEFT JOIN [Report] AS RPT ON CON.ReportID = RPT.ID
                    WHERE CPY.[Description] = @Company
                        AND RPT.[Description] = @Report
                    ";

                //2. Get / Connect to the Reporting Databases -------------
                string ConnectionString_DBs = settings.ConnectionString_DBs; //"Server=LocalHost;Database=ReportManagementSystem;Trusted_Connection=True;";
                string SQL_DBs = "";
                //
                DataTable DataTable_RptMgr = new DataTable();
                DataTable DataTable_Report = new DataTable();
                DataTable DataTable_Database = new DataTable();

                using (SqlConnection SqlConnection_RptMgr = new SqlConnection(ConnectionString_RptMgr))
                {
                    SqlDataAdapter SqlDataAdapter_RptMgr = new SqlDataAdapter(SQL_RptMgr, SqlConnection_RptMgr);
                    SqlDataAdapter_RptMgr.SelectCommand.Parameters.AddWithValue("@Company", (object)Company ?? DBNull.Value);
                    SqlDataAdapter_RptMgr.SelectCommand.Parameters.AddWithValue("@Report", (object)Report ?? DBNull.Value);

                    // Fills the DataTable with data from the database
                    SqlDataAdapter_RptMgr.Fill(DataTable_RptMgr);

                    //Form the UNION Query
                    int Row_Number = 1;
                   
                    foreach (DataRow DR in DataTable_RptMgr.Rows)
                    {
                        SQL_DBs = DR.Field<string>("Query");
                        //Replace @Company & @Database
                        SQL_DBs = SQL_DBs.Replace("@Company", $"'{Company}'");
                        SQL_DBs = SQL_DBs.Replace("@Database", $"'{DR.Field<string>("Database")}'");
                        SQL_DBs = SQL_DBs.Replace("@PhysicalName", $"{DR.Field<string>("DatabasePhysicalName")}");
                        SQL_DBs = SQL_DBs.Replace("@Period", $"{Period}");
                        //--Replace Period2 if exists or provided
                        SQL_DBs = SQL_DBs.Replace("@Period2", $"{Period2}");

                        if (Row_Number == 1)
                        {
                            //SQL_DBs = DR.Field<string>("Query");
                            FillDataTable(ref DataTable_Report, SQL_DBs, ConnectionString_DBs);
                        }
                        else
                        {
                            //SQL_DBs += " UNION ALL " + DR.Field<string>("Query");
                            FillDataTable(ref DataTable_Database, SQL_DBs, ConnectionString_DBs);
                            DataTable_Report.Merge(DataTable_Database);
                        }

                        Row_Number += 1;
                    }
                }

                ReportDocument Report_Document = new ReportDocument();
                Full_Report_Path = Path.Combine(Server.MapPath("~/Reports/Crystal/"), Report);

                //Load report document
                Report_Document.Load(Full_Report_Path);
                //
                Report_Document.Refresh();
                //Populate report with data
                Report_Document.SetDataSource(DataTable_Report);
                //
                Session["Report_Document"] = Report_Document;

                ViewBag.Status = "Success";
                ViewBag.Status_Message = "Report Generated Successfully";

                return View();
            }
            catch (Exception Ex)
            {
                ViewBag.Status = "Error";
                ViewBag.Status_Message = "Report Path: " + Full_Report_Path;
                ViewBag.Status_Message = Ex.Message.ToString();

                return View();
            }
        }

        //private static void GenerateReport(
        //    ReportDocument Report_Document, string SQL_Query, string DbConnection, string Full_Report_Path)
        //{
        //    try
        //    {
        //        SqlDataAdapter SQL_Data_Adapter = new SqlDataAdapter(SQL_Query, DbConnection);

        //        DataTable Data_Table = new DataTable();
        //        SQL_Data_Adapter.Fill(Data_Table);

        //        //Load report document
        //        Report_Document.Load(Full_Report_Path);
        //        //
        //        Report_Document.Refresh();
        //        //Populate report with data
        //        Report_Document.SetDataSource(Data_Table);
        //    }
        //    catch (Exception ex)
        //    {
        //        while (ex.InnerException != null)
        //        {
        //            ex = ex.InnerException;
        //        }

        //        throw new Exception(ex.ToString());
        //    }
        //}
        public static void FillDataTable(ref DataTable Data_Table, string SQL_Query, string DbConnection)
        {
            try
            {
                SqlDataAdapter SQL_Data_Adapter = new SqlDataAdapter(SQL_Query, DbConnection);

                SQL_Data_Adapter.Fill(Data_Table);
            }
            catch (Exception ex)
            {
                while (ex.InnerException != null)
                {
                    ex = ex.InnerException;
                }

                throw new Exception(ex.ToString());
            }
        }
    }
}