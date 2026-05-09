using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Nop.Core.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;


namespace Nop.Web.Framework.Themes
{
    /// <summary>
    /// Themeable view location expander for ASP.NET Core Razor view engine.
    /// Replaces the MVC 5 VirtualPathProviderViewEngine with an IViewLocationExpander implementation.
    /// </summary>
    public class ThemeableViewLocationExpander : IViewLocationExpander
    {
        private const string ThemeKey = "theme";

        public void PopulateValues(ViewLocationExpanderContext context)
        {
            var themeContext = EngineContext.Current.Resolve<IThemeContext>();
            context.Values[ThemeKey] = themeContext.WorkingThemeName;
        }

        public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
        {
            context.Values.TryGetValue(ThemeKey, out string theme);

            if (!string.IsNullOrEmpty(theme))
            {
                // Add theme-specific view locations before default ones
                var themeLocations = new List<string>
                {
                    $"/Themes/{theme}/Views/{{1}}/{{0}}.cshtml",
                    $"/Themes/{theme}/Views/Shared/{{0}}.cshtml"
                };

                viewLocations = themeLocations.Concat(viewLocations);
            }

            return viewLocations;
        }
    }

    /// <summary>
    /// Helper classes preserved for backward compatibility with view location format strings.
    /// </summary>
    public class AreaAwareViewLocation
    {
        protected readonly string _virtualPathFormatString;

        public AreaAwareViewLocation(string virtualPathFormatString)
        {
            _virtualPathFormatString = virtualPathFormatString;
        }

        public virtual string Format(string viewName, string controllerName, string areaName, string theme)
        {
            return string.Format(CultureInfo.InvariantCulture, _virtualPathFormatString, viewName, controllerName, areaName, theme);
        }
    }

    public class ViewLocation
    {
        protected readonly string _virtualPathFormatString;

        public ViewLocation(string virtualPathFormatString)
        {
            _virtualPathFormatString = virtualPathFormatString;
        }

        public virtual string Format(string viewName, string controllerName, string areaName, string theme)
        {
            return string.Format(CultureInfo.InvariantCulture, _virtualPathFormatString, viewName, controllerName, theme);
        }
    }
}
