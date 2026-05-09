using Microsoft.AspNetCore.Routing;


namespace Nop.Web.Framework.Mvc.Routes
{
    public interface IRouteProvider
    {
        void RegisterRoutes(IEndpointRouteBuilder routes);

        int Priority { get; }
    }
}
