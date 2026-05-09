using Nop.Core.Data;
using Nop.Core.Domain.Localization;
using Nop.Core.Infrastructure;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;


namespace Nop.Web.Framework.Localization
{
    /// <summary>
    /// Provides properties and methods for defining a localized route.
    /// In ASP.NET Core, routing is handled differently via endpoint routing.
    /// This class is preserved as a marker/configuration class for localized routing support.
    /// </summary>
    public class LocalizedRoute
    {
        #region Fields

        private bool? _seoFriendlyUrlsForLanguagesEnabled;

        #endregion

        #region Properties

        public string Url { get; set; }
        public RouteValueDictionary Defaults { get; set; }
        public RouteValueDictionary Constraints { get; set; }
        public RouteValueDictionary DataTokens { get; set; }

        protected bool SeoFriendlyUrlsForLanguagesEnabled
        {
            get
            {
                if (!_seoFriendlyUrlsForLanguagesEnabled.HasValue)
                    _seoFriendlyUrlsForLanguagesEnabled = EngineContext.Current.Resolve<LocalizationSettings>().SeoFriendlyUrlsForLanguagesEnabled;

                return _seoFriendlyUrlsForLanguagesEnabled.Value;
            }
        }

        #endregion

        #region Constructors

        public LocalizedRoute(string url)
        {
            Url = url;
        }

        public LocalizedRoute(string url, RouteValueDictionary defaults)
        {
            Url = url;
            Defaults = defaults;
        }

        public LocalizedRoute(string url, RouteValueDictionary defaults, RouteValueDictionary constraints)
        {
            Url = url;
            Defaults = defaults;
            Constraints = constraints;
        }

        #endregion

        #region Methods

        public virtual void ClearSeoFriendlyUrlsCachedValue()
        {
            _seoFriendlyUrlsForLanguagesEnabled = null;
        }

        #endregion
    }
}
