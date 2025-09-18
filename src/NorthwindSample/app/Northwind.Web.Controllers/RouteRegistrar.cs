using SharpArch.Web.Areas;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;


namespace Northwind.Web.Controllers
{
    public class RouteRegistrar
    {
        public static void RegisterRoutesTo(IEndpointRouteBuilder endpoints) {
            // In ASP.NET Core, static files are handled by middleware rather than routes
            // So we don't need to explicitly ignore .axd files or favicon.ico

            // The areas below must be registered from greater subareas to fewer;
            // i.e., the root area should be the last area registered

            // Example illustrative route with a nested area
            //endpoints.MapAreaControllerRoute(
            //    name: "Organization_Department",
            //    areaName: "Organization_Department",
            //    pattern: "Organization/Department/{controller}/{action=Index}"
            //);

            endpoints.MapAreaControllerRoute(
                name: "Organization",
                areaName: "Organization",
                pattern: "Organization/{controller}/{action=Index}/{id?}"
            );

            // Routing config for the root area
            endpoints.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}"
            );
        }
    }
}
