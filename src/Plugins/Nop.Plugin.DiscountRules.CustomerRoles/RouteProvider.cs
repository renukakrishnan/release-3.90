using Nop.Web.Framework.Mvc.Routes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;


namespace Nop.Plugin.DiscountRules.CustomerRoles
{
    public partial class RouteProvider : IRouteProvider
    {
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.DiscountRules.CustomerRoles.Configure",
                pattern: "Plugins/DiscountRulesCustomerRoles/Configure",
                defaults: new { controller = "DiscountRulesCustomerRoles", action = "Configure" }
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
