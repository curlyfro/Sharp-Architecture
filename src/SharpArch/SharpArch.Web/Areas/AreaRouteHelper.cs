using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Constraints;
using System.Collections.Generic;
using System.Reflection;
using System;

namespace SharpArch.Web.Areas
{
    public static class AreaRouteHelper
    {
        /// <summary>
        /// An extension method to facilitate the registration of area routes.  Described by Steve Sanderson
        /// at http://blog.codeville.net/2008/11/05/app-areas-in-aspnet-mvc-take-2/
        /// </summary>
        public static void CreateArea(this RouteCollection routes, string areaName, string controllersNamespace, params Route[] routeEntries) {
            foreach (var route in routeEntries) {
                // Access constraints through a property or method if we need to modify constraints
                // Use reflection to get the constraints
                var constraintsProperty = typeof(Route).GetProperty("Constraints");
                var constraints = constraintsProperty.GetValue(route) as IDictionary<string, IRouteConstraint>;

                // If null, we need to create and set it via reflection
                if (constraints == null) {
                    // Create a new dictionary of the correct type
                    constraints = new Dictionary<string, IRouteConstraint>();

                    // We'll use reflection to set it later when needed
                }

                // Create default values dictionary if it doesn't exist
                var defaults = route.Defaults ?? new RouteValueDictionary();
                // Set the area in the defaults dictionary
                defaults["area"] = areaName;

// Get the DataTokens using reflection since the setter is inaccessible
                var dataTokensProperty = typeof(Route).GetProperty("DataTokens");
                var dataTokens = (RouteValueDictionary)dataTokensProperty.GetValue(route);

                // If the DataTokens are null, create a new dictionary and use reflection to set it
                if (dataTokens == null)
                {
                    dataTokens = new RouteValueDictionary();
                    // Use reflection to set the DataTokens
                    dataTokensProperty.SetValue(route, dataTokens);
                }

                constraints["area"] = new RegexRouteConstraint(areaName);

                // Use reflection to set the Constraints property if needed
                // Only set if we created a new dictionary above
                if (constraints.Count == 1) { // This indicates we just added the first constraint
                    try {
                        // Find a method to set constraints or use the property
                        var method = typeof(Route).GetMethod("set_Constraints",
                            BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                        if (method != null) {
                            method.Invoke(route, new object[] { constraints });
                        }
                    }
                    catch (Exception) {
                        // Fallback if setting directly doesn't work
                    }
                }
                // Already set above
                // route.Defaults.Add("area", areaName);

                // Update the namespaces in the data tokens
                dataTokens["namespaces"] = new string[] { controllersNamespace };

                // In ASP.NET Core, we just add the route - duplicate handling is done differently
                routes.Add(route);
            }
        }
    }
}
