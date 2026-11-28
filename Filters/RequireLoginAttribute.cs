using System;
using System.Web;
using System.Web.Mvc;

namespace ReportManagementSystem.Filters
{
    // Global action filter to require a session-based login
    public class RequireLoginAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // If the action or controller allows anonymous access, skip check
            var skipAuthorization = filterContext.ActionDescriptor.IsDefined(typeof(AllowAnonymousAttribute), inherit: true)
                || filterContext.ActionDescriptor.ControllerDescriptor.IsDefined(typeof(AllowAnonymousAttribute), inherit: true);

            if (skipAuthorization)
            {
                base.OnActionExecuting(filterContext);
                return;
            }

            var session = filterContext.HttpContext.Session;
            if (session == null || session["ID"] == null)
            {
                // Not logged in - redirect to Home/Index (login page)
                filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary(
                        new { controller = "Home", action = "Index" }
                    )
                );
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
