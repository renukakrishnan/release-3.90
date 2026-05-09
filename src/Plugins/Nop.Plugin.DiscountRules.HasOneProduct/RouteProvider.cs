using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routes;

namespace Nop.Plugin.DiscountRules.HasOneProduct
{
    public partial class RouteProvider : IRouteProvider
    {
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.DiscountRules.HasOneProduct.Configure",
                pattern: "Plugins/DiscountRulesHasOneProduct/Configure",
                defaults: new { controller = "DiscountRulesHasOneProduct", action = "Configure" }
            );
            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.DiscountRules.HasOneProduct.ProductAddPopup",
                pattern: "Plugins/DiscountRulesHasOneProduct/ProductAddPopup",
                defaults: new { controller = "DiscountRulesHasOneProduct", action = "ProductAddPopup" }
            );
            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.DiscountRules.HasOneProduct.ProductAddPopupList",
                pattern: "Plugins/DiscountRulesHasOneProduct/ProductAddPopupList",
                defaults: new { controller = "DiscountRulesHasOneProduct", action = "ProductAddPopupList" }
            );
            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.DiscountRules.HasOneProduct.LoadProductFriendlyNames",
                pattern: "Plugins/DiscountRulesHasOneProduct/LoadProductFriendlyNames",
                defaults: new { controller = "DiscountRulesHasOneProduct", action = "LoadProductFriendlyNames" }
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
