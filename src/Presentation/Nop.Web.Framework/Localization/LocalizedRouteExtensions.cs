using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;


namespace Nop.Web.Framework.Localization
{
    public static class LocalizedRouteExtensions
    {
        /// <summary>
        /// Maps a localized route using ASP.NET Core endpoint routing.
        /// In ASP.NET Core, routing is configured via IEndpointRouteBuilder.MapControllerRoute.
        /// This extension is preserved for backward compatibility as a helper that wraps endpoint route registration.
        /// </summary>
        public static IEndpointRouteBuilder MapLocalizedRoute(this IEndpointRouteBuilder endpoints, string name, string pattern, object defaults = null, object constraints = null, string[] namespaces = null)
        {
            if (endpoints == null)
            {
                throw new ArgumentNullException(nameof(endpoints));
            }
            if (pattern == null)
            {
                throw new ArgumentNullException(nameof(pattern));
            }

            endpoints.MapControllerRoute(
                name: name,
                pattern: pattern,
                defaults: defaults,
                constraints: constraints != null ? new RouteValueDictionary(constraints) : null);

            return endpoints;
        }

        public static void ClearSeoFriendlyUrlsCachedValueForRoutes(this IEndpointRouteBuilder endpoints)
        {
            // In ASP.NET Core, route caching is managed differently.
            // This method is preserved for API compatibility.
        }
    }
}
