using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;


namespace Nop.Web.Framework.Seo
{
    public static class GenericPathRouteExtensions
    {
        /// <summary>
        /// Maps a generic path route using ASP.NET Core endpoint routing.
        /// In ASP.NET Core, SEO-friendly URL routing should be handled via custom IRouter
        /// or middleware. This extension is preserved as a helper for endpoint route registration.
        /// </summary>
        public static IEndpointRouteBuilder MapGenericPathRoute(this IEndpointRouteBuilder endpoints, string name, string pattern, object defaults = null, object constraints = null, string[] namespaces = null)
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
    }
}
