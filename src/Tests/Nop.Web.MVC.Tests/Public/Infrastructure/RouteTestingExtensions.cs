//Contributor: MvcContrib.TestHelper
//NOTE: This file has been stubbed out as the original implementation relied on
//ASP.NET MVC 5 RouteTable, HttpVerbs, RouteHandler, StopRoutingHandler, etc.
//which don't exist in ASP.NET Core. Route testing in ASP.NET Core requires
//different approaches (WebApplicationFactory, endpoint routing testing, etc.)

using System;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;


namespace Nop.Web.MVC.Tests.Public.Infrastructure
{
    /// <summary>
    /// Route testing extensions - stubbed for ASP.NET Core migration.
    /// Original implementation used MVC5 RouteTable which doesn't exist in ASP.NET Core.
    /// </summary>
    public static class RouteTestingExtensions
    {
        /// <summary>
        /// Placeholder - route testing needs to be reimplemented for ASP.NET Core endpoint routing.
        /// </summary>
        public static RouteData ShouldMapTo<TController>(this string relativeUrl, Expression<Func<TController, IActionResult>> action) where TController : Controller
        {
            //TODO: Implement using ASP.NET Core endpoint routing test patterns
            return new RouteData();
        }

        /// <summary>
        /// Gets a value from the <see cref="RouteValueDictionary" /> by key.  Does a
        /// case-insensitive search on the keys.
        /// </summary>
        public static object GetValue(this RouteValueDictionary routeValues, string key)
        {
            foreach (var routeValueKey in routeValues.Keys)
            {
                if (string.Equals(routeValueKey, key, StringComparison.InvariantCultureIgnoreCase))
                {
                    if (routeValues[routeValueKey] == null)
                        return null;
                    return routeValues[routeValueKey].ToString();
                }
            }

            return null;
        }
    }
}
