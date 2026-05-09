using System;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Data;
using Nop.Core.Infrastructure;
using Nop.Services.Events;
using Nop.Services.Seo;
using Nop.Web.Framework.Localization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;


namespace Nop.Web.Framework.Seo
{
    /// <summary>
    /// Provides properties and methods for defining a SEO friendly route, and for getting information about the route.
    /// In ASP.NET Core, this is implemented as middleware/dynamic routing via IRouter.
    /// </summary>
    public partial class GenericPathRoute : LocalizedRoute, IRouter
    {
        #region Constructors

        public GenericPathRoute(string url)
            : base(url)
        {
        }

        public GenericPathRoute(string url, RouteValueDictionary defaults)
            : base(url, defaults)
        {
        }

        public GenericPathRoute(string url, RouteValueDictionary defaults, RouteValueDictionary constraints)
            : base(url, defaults, constraints)
        {
        }

        #endregion
        
        #region Methods

        public VirtualPathData GetVirtualPath(VirtualPathContext context)
        {
            return null;
        }

        public async Task RouteAsync(RouteContext context)
        {
            if (!DataSettingsHelper.DatabaseIsInstalled())
                return;

            var requestPath = context.HttpContext.Request.Path.Value?.TrimStart('/') ?? string.Empty;
            
            var urlRecordService = EngineContext.Current.Resolve<IUrlRecordService>();
            var slug = requestPath;
            
            //performance optimization - load a cached version
            var urlRecord = urlRecordService.GetBySlugCached(slug);
            
            if (urlRecord == null)
            {
                return;
            }

            if (!urlRecord.IsActive)
            {
                var activeSlug = urlRecordService.GetActiveSlug(urlRecord.EntityId, urlRecord.EntityName, urlRecord.LanguageId);
                if (string.IsNullOrWhiteSpace(activeSlug))
                {
                    return;
                }

                //the active one is found - redirect
                var webHelper = EngineContext.Current.Resolve<IWebHelper>();
                var response = context.HttpContext.Response;
                response.StatusCode = 301;
                response.Headers["Location"] = string.Format("{0}{1}", webHelper.GetStoreLocation(), activeSlug);
                context.Handler = httpContext => Task.CompletedTask;
                return;
            }

            //ensure that the slug is the same for the current language
            var workContext = EngineContext.Current.Resolve<IWorkContext>();
            var slugForCurrentLanguage = SeoExtensions.GetSeName(urlRecord.EntityId, urlRecord.EntityName, workContext.WorkingLanguage.Id);
            if (!String.IsNullOrEmpty(slugForCurrentLanguage) && 
                !slugForCurrentLanguage.Equals(slug, StringComparison.InvariantCultureIgnoreCase))
            {
                var webHelper = EngineContext.Current.Resolve<IWebHelper>();
                var response = context.HttpContext.Response;
                response.StatusCode = 302;
                response.Headers["Location"] = string.Format("{0}{1}", webHelper.GetStoreLocation(), slugForCurrentLanguage);
                context.Handler = httpContext => Task.CompletedTask;
                return;
            }

            //process URL
            var routeValues = new RouteValueDictionary();
            switch (urlRecord.EntityName.ToLowerInvariant())
            {
                case "product":
                    routeValues["controller"] = "Product";
                    routeValues["action"] = "ProductDetails";
                    routeValues["productid"] = urlRecord.EntityId;
                    routeValues["SeName"] = urlRecord.Slug;
                    break;
                case "category":
                    routeValues["controller"] = "Catalog";
                    routeValues["action"] = "Category";
                    routeValues["categoryid"] = urlRecord.EntityId;
                    routeValues["SeName"] = urlRecord.Slug;
                    break;
                case "manufacturer":
                    routeValues["controller"] = "Catalog";
                    routeValues["action"] = "Manufacturer";
                    routeValues["manufacturerid"] = urlRecord.EntityId;
                    routeValues["SeName"] = urlRecord.Slug;
                    break;
                case "vendor":
                    routeValues["controller"] = "Catalog";
                    routeValues["action"] = "Vendor";
                    routeValues["vendorid"] = urlRecord.EntityId;
                    routeValues["SeName"] = urlRecord.Slug;
                    break;
                case "newsitem":
                    routeValues["controller"] = "News";
                    routeValues["action"] = "NewsItem";
                    routeValues["newsItemId"] = urlRecord.EntityId;
                    routeValues["SeName"] = urlRecord.Slug;
                    break;
                case "blogpost":
                    routeValues["controller"] = "Blog";
                    routeValues["action"] = "BlogPost";
                    routeValues["blogPostId"] = urlRecord.EntityId;
                    routeValues["SeName"] = urlRecord.Slug;
                    break;
                case "topic":
                    routeValues["controller"] = "Topic";
                    routeValues["action"] = "TopicDetails";
                    routeValues["topicId"] = urlRecord.EntityId;
                    routeValues["SeName"] = urlRecord.Slug;
                    break;
                default:
                    //generate an event this way developers could insert their own types
                    EngineContext.Current.Resolve<IEventPublisher>()
                        .Publish(new CustomUrlRecordEntityNameRequested(routeValues, urlRecord));
                    break;
            }

            if (routeValues.ContainsKey("controller"))
            {
                context.RouteData.Values["controller"] = routeValues["controller"];
                context.RouteData.Values["action"] = routeValues["action"];
                foreach (var kvp in routeValues)
                {
                    context.RouteData.Values[kvp.Key] = kvp.Value;
                }
                // Let MVC handle the request
                context.Handler = httpContext => Task.CompletedTask;
            }
        }

        #endregion
    }
}
