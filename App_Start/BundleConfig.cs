using System.Web;
using System.Web.Optimization;

namespace ReportManagementSystem
{
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-3.4.1.js",
                        "~/Scripts/jquery.dataTables.min.js",
                        "~/Scripts/dataTables.buttons.min.js",
                        "~/Scripts/dataTables.select.min.js",
                        "~/Scripts/dataTables.dateTime.min.js",
                        "~/Scripts/dataTables.editor.js",
                        "~/Scripts/bootstrap.js",
                        "~/Scripts/site.js"
                        ));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/jquery.dataTables.min.css",
                      "~/Content/buttons.dataTables.min.css",
                      "~/Content/select.dataTables.min.css",
                      "~/Content/dataTables.dateTime.min.css",
                      "~/Content/editor.dataTables.min.css",
                      "~/Content/bootstrap.css",
                      "~/Content/site.css"
                      ));
        }
    }
}
