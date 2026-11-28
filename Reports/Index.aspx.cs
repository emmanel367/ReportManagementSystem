using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;

namespace iSource_Editor
{
    public partial class Report : System.Web.UI.Page
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            ReportDocument Report_Document = (ReportDocument)Session["Report_Document"];
            CrystalReportViewer_General.ReportSource = Report_Document;
        }
    }
}