using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;


namespace SharpArch.Web.Areas
{
    /// <summary>
    /// Replacement view engine to support the organization of views into areas.  Taken from the
    /// sample provided by Phil Haack at http://haacked.com/archive/2008/11/04/areas-in-aspnetmvc.aspx.
    /// It's been modified to allow area views to sit within subfolders under /Views
    /// </summary>
    public class AreaViewEngine : IViewEngine
    {
        private string[] ViewLocationFormats { get; }
        private string[] AreaViewLocationFormats { get; }

        public AreaViewEngine() {
            ViewLocationFormats = new[] {
                "/{0}.cshtml",
                "/Views/{1}/{0}.cshtml",
                "/Views/Shared/{0}.cshtml",
            };

            AreaViewLocationFormats = new[] {
                "/Areas/{2}/Views/{1}/{0}.cshtml",
                "/Areas/{2}/Views/Shared/{0}.cshtml",
                "/Views/Shared/{0}.cshtml",
            };
        }

        public ViewEngineResult FindView(ActionContext context, string viewName, bool isMainPage)
        {
            var controllerContext = new ControllerContext(context);
            if (context.RouteData.Values.ContainsKey("area"))
            {
                string area = context.RouteData.Values["area"].ToString();
                string controller = context.RouteData.Values["controller"].ToString();

                // Not implemented - just stubbing to make it compile
                return ViewEngineResult.NotFound(viewName, new[] { "Not implemented" });
            }

            // Default behavior - not found
            return ViewEngineResult.NotFound(viewName, new[] { "Not implemented" });
        }

        public ViewEngineResult GetView(string executingFilePath, string viewPath, bool isMainPage)
        {
            // Default behavior - not found
            return ViewEngineResult.NotFound(viewPath, new[] { "Not implemented" });
        }

        private static string FormatViewName(ControllerContext controllerContext, string viewName) {
            string controllerName = controllerContext.RouteData.Values["controller"]?.ToString() ?? string.Empty;
            string area = controllerContext.RouteData.Values["area"].ToString();
            return "/Areas/" + area + "/Views/" + controllerName + "/" + viewName;
        }

        private static string FormatSharedViewName(ControllerContext controllerContext, string viewName) {
            string area = controllerContext.RouteData.Values["area"].ToString();
            return "/Areas/" + area + "/Views/Shared/" + viewName;
        }
    }
}
