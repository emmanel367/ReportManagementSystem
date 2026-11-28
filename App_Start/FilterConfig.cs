using System.Web;
using System.Web.Mvc;

namespace ReportManagementSystem
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            // Require login for all actions by default. Actions or controllers that allow anonymous access
            // can use [AllowAnonymous].
            filters.Add(new Filters.RequireLoginAttribute());
        }
    }
}
