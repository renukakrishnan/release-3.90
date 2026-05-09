using Nop.Services.Seo;
using Microsoft.AspNetCore.Routing;


namespace Nop.Web.Framework.Seo
{
    /// <summary>
    /// Event to handle unknow URL record entity names
    /// </summary>
    public class CustomUrlRecordEntityNameRequested
    {
        public CustomUrlRecordEntityNameRequested(RouteValueDictionary routeValues, UrlRecordService.UrlRecordForCaching urlRecord)
        {
            this.RouteValues = routeValues;
            this.UrlRecord = urlRecord;
        }

        public RouteValueDictionary RouteValues { get; private set; }
        public UrlRecordService.UrlRecordForCaching UrlRecord { get; private set; }
    }
}
