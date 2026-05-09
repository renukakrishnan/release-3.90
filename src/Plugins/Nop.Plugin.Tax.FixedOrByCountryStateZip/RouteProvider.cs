using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routes;

namespace Nop.Plugin.Tax.FixedOrByCountryStateZip
{
    public partial class RouteProvider : IRouteProvider
    {
        public void RegisterRoutes(IEndpointRouteBuilder routes)
        {
            routes.MapControllerRoute("Plugin.Tax.FixedOrByCountryStateZip.AddRateByCountryStateZip",
                 "Plugins/FixedOrByCountryStateZip/AddRateByCountryStateZip",
                 new { controller = "FixedOrByCountryStateZip", action = "AddRateByCountryStateZip" }
            );
        }

        public int Priority
        {
            get
            {
                return 0;
            }
        }
    }
}
