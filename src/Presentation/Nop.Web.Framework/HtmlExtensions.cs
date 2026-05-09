using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Net;
using Nop.Core;
using Nop.Core.Infrastructure;
using Nop.Services.Localization;
using Nop.Services.Stores;
using Nop.Web.Framework.Localization;
using Nop.Web.Framework.Mvc;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;


namespace Nop.Web.Framework
{
    public static class HtmlExtensions
    {
        #region Admin area extensions

        public static IHtmlContent LocalizedEditor<T, TLocalizedModelLocal>(this IHtmlHelper<T> helper,
            string name,
            Func<int, IHtmlContent> localizedTemplate,
            Func<T, IHtmlContent> standardTemplate,
            bool ignoreIfSeveralStores = false)
            where T : ILocalizedModel<TLocalizedModelLocal>
            where TLocalizedModelLocal : ILocalizedModelLocal
        {
            var localizationSupported = helper.ViewData.Model.Locales.Count > 1;
            if (ignoreIfSeveralStores)
            {
                var storeService = EngineContext.Current.Resolve<IStoreService>();
                if (storeService.GetAllStores().Count >= 2)
                {
                    localizationSupported = false;
                }
            }
            if (localizationSupported)
            {
                var tabStrip = new StringBuilder();
                tabStrip.AppendLine(string.Format("<div id=\"{0}\" class=\"nav-tabs-custom nav-tabs-localized-fields\">", name));
                tabStrip.AppendLine("<ul class=\"nav nav-tabs\">");

                //default tab
                tabStrip.AppendLine("<li class=\"active\">");
                tabStrip.AppendLine(string.Format("<a data-tab-name=\"{0}-{1}-tab\" href=\"#{0}-{1}-tab\" data-toggle=\"tab\">{2}</a>",
                        name, 
                        "standard",
                        EngineContext.Current.Resolve<ILocalizationService>().GetResource("Admin.Common.Standard")));
                tabStrip.AppendLine("</li>");

                var languageService = EngineContext.Current.Resolve<ILanguageService>();
                foreach (var locale in helper.ViewData.Model.Locales)
                {
                    //languages
                    var language = languageService.GetLanguageById(locale.LanguageId);
                    if (language == null)
                        throw new Exception("Language cannot be loaded");

                    tabStrip.AppendLine("<li>");
                    var iconUrl = "/Content/images/flags/" + language.FlagImageFileName;
                    tabStrip.AppendLine(string.Format("<a data-tab-name=\"{0}-{1}-tab\" href=\"#{0}-{1}-tab\" data-toggle=\"tab\"><img alt='' src='{2}'>{3}</a>",
                            name, 
                            language.Id,
                            iconUrl,
                            WebUtility.HtmlEncode(language.Name)));

                    tabStrip.AppendLine("</li>");
                }
                tabStrip.AppendLine("</ul>");
                    
                //default tab
                tabStrip.AppendLine("<div class=\"tab-content\">");
                tabStrip.AppendLine(string.Format("<div class=\"tab-pane active\" id=\"{0}-{1}-tab\">", name, "standard"));
                using (var writer = new System.IO.StringWriter())
                {
                    standardTemplate(helper.ViewData.Model).WriteTo(writer, System.Text.Encodings.Web.HtmlEncoder.Default);
                    tabStrip.AppendLine(writer.ToString());
                }
                tabStrip.AppendLine("</div>");

                for (int i = 0; i < helper.ViewData.Model.Locales.Count; i++)
                {
                    //languages
                    var language = languageService.GetLanguageById(helper.ViewData.Model.Locales[i].LanguageId);

                    tabStrip.AppendLine(string.Format("<div class=\"tab-pane\" id=\"{0}-{1}-tab\">",
                        name,
                        language.Id));
                    using (var writer = new System.IO.StringWriter())
                    {
                        localizedTemplate(i).WriteTo(writer, System.Text.Encodings.Web.HtmlEncoder.Default);
                        tabStrip.AppendLine(writer.ToString());
                    }
                    tabStrip.AppendLine("</div>");
                }
                tabStrip.AppendLine("</div>");
                tabStrip.AppendLine("</div>");
                return new HtmlString(tabStrip.ToString());
            }
            else
            {
                return standardTemplate(helper.ViewData.Model);
            }
        }

        public static IHtmlContent DeleteConfirmation<T>(this IHtmlHelper<T> helper, string buttonsSelector) where T : BaseNopEntityModel
        {
            return DeleteConfirmation(helper, "", buttonsSelector);
        }

        public static IHtmlContent DeleteConfirmation<T>(this IHtmlHelper<T> helper, string actionName,
            string buttonsSelector) where T : BaseNopEntityModel
        {
            if (String.IsNullOrEmpty(actionName))
                actionName = "Delete";

            var modalId = helper.ViewData.ModelMetadata.ModelType.Name.ToLower() + "-delete-confirmation";

            var deleteConfirmationModel = new DeleteConfirmationModel
            {
                Id = helper.ViewData.Model.Id,
                ControllerName = helper.ViewContext.RouteData.Values["controller"]?.ToString(),
                ActionName = actionName,
                WindowId = modalId
            };

            var window = new StringBuilder();
            window.AppendLine(string.Format("<div id='{0}' class=\"modal fade\"  tabindex=\"-1\" role=\"dialog\" aria-labelledby=\"{0}-title\">", modalId));
            // Note: Partial rendering should be done via <partial> tag helper in views or ViewComponent
            window.AppendLine("<!-- Delete confirmation partial should be rendered here -->");
            window.AppendLine("</div>");

            window.AppendLine("<script>");
            window.AppendLine("$(document).ready(function() {");
            window.AppendLine(string.Format("$('#{0}').attr(\"data-toggle\", \"modal\").attr(\"data-target\", \"#{1}\")", buttonsSelector, modalId));
            window.AppendLine("});");
            window.AppendLine("</script>");

            return new HtmlString(window.ToString());
        }

        public static IHtmlContent ActionConfirmation(this IHtmlHelper helper, string buttonId, string actionName = "")
        {
            if (string.IsNullOrEmpty(actionName))
                actionName = helper.ViewContext.RouteData.Values["action"]?.ToString();

            var modalId = buttonId + "-action-confirmation";

            var actionConfirmationModel = new ActionConfirmationModel()
            {
                ControllerName = helper.ViewContext.RouteData.Values["controller"]?.ToString(),
                ActionName = actionName,
                WindowId = modalId
            };

            var window = new StringBuilder();
            window.AppendLine(string.Format("<div id='{0}' class=\"modal fade\"  tabindex=\"-1\" role=\"dialog\" aria-labelledby=\"{0}-title\">", modalId));
            // Note: Partial rendering should be done via <partial> tag helper in views or ViewComponent
            window.AppendLine("<!-- Action confirmation partial should be rendered here -->");
            window.AppendLine("</div>");

            window.AppendLine("<script>");
            window.AppendLine("$(document).ready(function() {");
            window.AppendLine(string.Format("$('#{0}').attr(\"data-toggle\", \"modal\").attr(\"data-target\", \"#{1}\");", buttonId, modalId));
            window.AppendLine(string.Format("$('#{0}-submit-button').attr(\"name\", $(\"#{1}\").attr(\"name\"));", modalId, buttonId));
            window.AppendLine(string.Format("$(\"#{0}\").attr(\"name\", \"\")", buttonId));
            window.AppendLine(string.Format("if($(\"#{0}\").attr(\"type\") == \"submit\")$(\"#{0}\").attr(\"type\", \"button\")", buttonId));
            window.AppendLine("});");
            window.AppendLine("</script>");

            return new HtmlString(window.ToString());
        }

        public static IHtmlContent OverrideStoreCheckboxFor<TModel, TValue>(this IHtmlHelper<TModel> helper,
            Expression<Func<TModel, bool>> expression,
            Expression<Func<TModel, TValue>> forInputExpression,
            int activeStoreScopeConfiguration)
        {
            var dataInputIds = new List<string>();
            dataInputIds.Add(helper.FieldIdFor(forInputExpression));
            return OverrideStoreCheckboxFor(helper, expression, activeStoreScopeConfiguration, null, dataInputIds.ToArray());
        }
        public static IHtmlContent OverrideStoreCheckboxFor<TModel, TValue1, TValue2>(this IHtmlHelper<TModel> helper,
            Expression<Func<TModel, bool>> expression,
            Expression<Func<TModel, TValue1>> forInputExpression1,
            Expression<Func<TModel, TValue2>> forInputExpression2,
            int activeStoreScopeConfiguration)
        {
            var dataInputIds = new List<string>();
            dataInputIds.Add(helper.FieldIdFor(forInputExpression1));
            dataInputIds.Add(helper.FieldIdFor(forInputExpression2));
            return OverrideStoreCheckboxFor(helper, expression, activeStoreScopeConfiguration, null, dataInputIds.ToArray());
        }
        public static IHtmlContent OverrideStoreCheckboxFor<TModel, TValue1, TValue2, TValue3>(this IHtmlHelper<TModel> helper,
            Expression<Func<TModel, bool>> expression,
            Expression<Func<TModel, TValue1>> forInputExpression1,
            Expression<Func<TModel, TValue2>> forInputExpression2,
            Expression<Func<TModel, TValue3>> forInputExpression3,
            int activeStoreScopeConfiguration)
        {
            var dataInputIds = new List<string>();
            dataInputIds.Add(helper.FieldIdFor(forInputExpression1));
            dataInputIds.Add(helper.FieldIdFor(forInputExpression2));
            dataInputIds.Add(helper.FieldIdFor(forInputExpression3));
            return OverrideStoreCheckboxFor(helper, expression, activeStoreScopeConfiguration, null, dataInputIds.ToArray());
        }
        public static IHtmlContent OverrideStoreCheckboxFor<TModel>(this IHtmlHelper<TModel> helper,
            Expression<Func<TModel, bool>> expression,
            string parentContainer,
            int activeStoreScopeConfiguration)
        {
            return OverrideStoreCheckboxFor(helper, expression, activeStoreScopeConfiguration, parentContainer);
        }
        private static IHtmlContent OverrideStoreCheckboxFor<TModel>(this IHtmlHelper<TModel> helper,
            Expression<Func<TModel, bool>> expression,
            int activeStoreScopeConfiguration,
            string parentContainer = null,
            params string[] datainputIds)
        {
            if (String.IsNullOrEmpty(parentContainer) && datainputIds == null)
                throw new ArgumentException("Specify at least one selector");

            var result = new StringBuilder();
            if (activeStoreScopeConfiguration > 0)
            {
                //render only when a certain store is chosen
                const string cssClass = "multi-store-override-option";
                string dataInputSelector = "";
                if (!String.IsNullOrEmpty(parentContainer))
                {
                    dataInputSelector = "#" + parentContainer + " input, #" + parentContainer + " textarea, #" + parentContainer + " select";
                }
                if (datainputIds != null && datainputIds.Length > 0)
                {
                    dataInputSelector = "#" + String.Join(", #", datainputIds);
                }
                var onClick = string.Format("checkOverriddenStoreValue(this, '{0}')", dataInputSelector);

                var expressionProvider = helper.ViewContext.HttpContext.RequestServices
                    .GetService(typeof(ModelExpressionProvider)) as ModelExpressionProvider;
                var fieldName = expressionProvider?.GetExpressionText(expression) 
                    ?? ExpressionHelper.GetExpressionText(expression);
                var fieldId = fieldName.Replace('.', '_').Replace('[', '_').Replace(']', '_');

                result.AppendFormat("<input type=\"checkbox\" id=\"{0}\" name=\"{1}\" class=\"{2}\" onclick=\"{3}\" data-for-input-selector=\"{4}\" />",
                    fieldId, fieldName, cssClass, onClick, dataInputSelector);
            }
            return new HtmlString(result.ToString());
        }
        
        /// <summary>
        /// Render CSS styles of selected index 
        /// </summary>
        /// <param name="helper">HTML helper</param>
        /// <param name="currentTabName">Current tab name (where appropriate CSS style should be rendred)</param>
        /// <param name="content">Tab content</param>
        /// <param name="isDefaultTab">Indicates that the tab is default</param>
        /// <param name="tabNameToSelect">Tab name to select</param>
        /// <returns>IHtmlContent</returns>
        public static IHtmlContent RenderBootstrapTabContent(this IHtmlHelper helper, string currentTabName,
            IHtmlContent content, bool isDefaultTab = false, string tabNameToSelect = "")
        {
            if (helper == null)
                throw new ArgumentNullException("helper");

            if (string.IsNullOrEmpty(tabNameToSelect))
                tabNameToSelect = helper.GetSelectedTabName();

            if (string.IsNullOrEmpty(tabNameToSelect) && isDefaultTab)
                tabNameToSelect = currentTabName;

            var sb = new StringBuilder();
            sb.AppendFormat("<div class=\"tab-pane{0}\" id=\"{1}\">", 
                tabNameToSelect == currentTabName ? " active" : "", 
                currentTabName);
            using (var writer = new System.IO.StringWriter())
            {
                content.WriteTo(writer, System.Text.Encodings.Web.HtmlEncoder.Default);
                sb.Append(writer.ToString());
            }
            sb.Append("</div>");

            return new HtmlString(sb.ToString());
        }

        /// <summary>
        /// Render CSS styles of selected index 
        /// </summary>
        /// <param name="helper">HTML helper</param>
        /// <param name="currentTabName">Current tab name (where appropriate CSS style should be rendred)</param>
        /// <param name="title">Tab title</param>
        /// <param name="isDefaultTab">Indicates that the tab is default</param>
        /// <param name="tabNameToSelect">Tab name to select</param>
        /// <param name="customCssClass">Tab name to select</param>
        /// <returns>IHtmlContent</returns>
        public static IHtmlContent RenderBootstrapTabHeader(this IHtmlHelper helper, string currentTabName,
            LocalizedString title, bool isDefaultTab = false, string tabNameToSelect = "", string customCssClass = "")
        {
            if (helper == null)
                throw new ArgumentNullException("helper");

            if (string.IsNullOrEmpty(tabNameToSelect))
                tabNameToSelect = helper.GetSelectedTabName();

            if (string.IsNullOrEmpty(tabNameToSelect) && isDefaultTab)
                tabNameToSelect = currentTabName;

            var liClassValue = "";
            if (tabNameToSelect == currentTabName)
            {
                liClassValue = "active";
            }
            if (!String.IsNullOrEmpty(customCssClass))
            {
                if (!String.IsNullOrEmpty(liClassValue))
                    liClassValue += " ";
                liClassValue += customCssClass;
            }

            var sb = new StringBuilder();
            sb.AppendFormat("<li class=\"{0}\">", liClassValue);
            sb.AppendFormat("<a data-tab-name=\"{0}\" href=\"#{0}\" data-toggle=\"tab\">{1}</a>",
                currentTabName, WebUtility.HtmlEncode(title.Text));
            sb.Append("</li>");

            return new HtmlString(sb.ToString());
        }

        /// <summary>
        /// Gets a selected tab name (used in admin area to store selected tab name)
        /// </summary>
        /// <returns>Name</returns>
        public static string GetSelectedTabName(this IHtmlHelper helper)
        {
            //keep this method synchornized with
            //"SaveSelectedTab" method of \Administration\Controllers\BaseAdminController.cs
            var tabName = string.Empty;
            const string dataKey = "nop.selected-tab-name";

            if (helper.ViewData.ContainsKey(dataKey))
                tabName = helper.ViewData[dataKey].ToString();

            if (helper.TempData.ContainsKey(dataKey))
                tabName = helper.TempData[dataKey].ToString();

            return tabName;
        }

        #region Form fields

        public static IHtmlContent Hint(this IHtmlHelper helper, string value)
        {
            var sb = new StringBuilder();
            sb.AppendFormat("<div title=\"{0}\" class=\"ico-help\">", WebUtility.HtmlEncode(value));
            sb.Append("<i class='fa fa-question-circle'></i>");
            sb.Append("</div>");
            return new HtmlString(sb.ToString());
        }

        public static IHtmlContent NopLabelFor<TModel, TValue>(this IHtmlHelper<TModel> helper,
                Expression<Func<TModel, TValue>> expression, bool displayHint = true)
        {
            var result = new StringBuilder();
            var hintResource = string.Empty;

            using (var writer = new System.IO.StringWriter())
            {
                helper.LabelFor(expression, new { @class = "control-label" }).WriteTo(writer, System.Text.Encodings.Web.HtmlEncoder.Default);
                result.Append(writer.ToString());
            }

            if (displayHint)
            {
                var metadata = helper.ViewData.ModelMetadata;
                // Try to get hint from NopResourceDisplayName if available
                var memberExpression = expression.Body as MemberExpression;
                if (memberExpression != null)
                {
                    var propInfo = memberExpression.Member;
                    var attrs = propInfo.GetCustomAttributes(typeof(NopResourceDisplayName), true);
                    if (attrs.Length > 0)
                    {
                        var resourceDisplayName = attrs[0] as NopResourceDisplayName;
                        if (resourceDisplayName != null)
                        {
                            var langId = EngineContext.Current.Resolve<IWorkContext>().WorkingLanguage.Id;
                            hintResource = EngineContext.Current.Resolve<ILocalizationService>()
                                .GetResource(resourceDisplayName.ResourceKey + ".Hint", langId, returnEmptyIfNotFound: true, logIfNotFound: false);
                            if (!String.IsNullOrEmpty(hintResource))
                            {
                                using (var writer = new System.IO.StringWriter())
                                {
                                    helper.Hint(hintResource).WriteTo(writer, System.Text.Encodings.Web.HtmlEncoder.Default);
                                    result.Append(writer.ToString());
                                }
                            }
                        }
                    }
                }
            }

            var sb = new StringBuilder();
            sb.AppendFormat("<div class=\"label-wrapper\">{0}</div>", result.ToString());

            return new HtmlString(sb.ToString());
        }

        public static IHtmlContent NopEditorFor<TModel, TValue>(this IHtmlHelper<TModel> helper,
            Expression<Func<TModel, TValue>> expression, string postfix = "",
            bool? renderFormControlClass = null, bool required = false)
        {
            var result = new StringBuilder();

            var metadata = helper.ViewData.ModelMetadata;
            var addFormControl = (!renderFormControlClass.HasValue && metadata.ModelType.Name.Equals("String")) ||
                (renderFormControlClass.HasValue && renderFormControlClass.Value);

            string editorHtml;
            using (var writer = new System.IO.StringWriter())
            {
                if (addFormControl)
                    helper.EditorFor(expression, new { htmlAttributes = new { @class = "form-control" } }).WriteTo(writer, System.Text.Encodings.Web.HtmlEncoder.Default);
                else
                    helper.EditorFor(expression).WriteTo(writer, System.Text.Encodings.Web.HtmlEncoder.Default);
                editorHtml = writer.ToString();
            }

            if (required)
                result.AppendFormat(
                    "<div class=\"input-group input-group-required\">{0}<div class=\"input-group-btn\"><span class=\"required\">*</span></div></div>",
                    editorHtml);
            else
                result.Append(editorHtml);

            return new HtmlString(result.ToString());
        }

        public static IHtmlContent NopDropDownList<TModel>(this IHtmlHelper<TModel> helper, string name,
            IEnumerable<SelectListItem> itemList, object htmlAttributes = null, 
            bool renderFormControlClass = true, bool required = false)
        {
            var result = new StringBuilder();

            var attrs = HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes);
            if (renderFormControlClass)
                attrs = AddFormControlClassToHtmlAttributes(attrs);

            string dropDownHtml;
            using (var writer = new System.IO.StringWriter())
            {
                helper.DropDownList(name, itemList, attrs).WriteTo(writer, System.Text.Encodings.Web.HtmlEncoder.Default);
                dropDownHtml = writer.ToString();
            }

            if (required)
                result.AppendFormat(
                    "<div class=\"input-group input-group-required\">{0}<div class=\"input-group-btn\"><span class=\"required\">*</span></div></div>",
                    dropDownHtml);
            else
                result.Append(dropDownHtml);

            return new HtmlString(result.ToString());
        }

        public static IHtmlContent NopDropDownListFor<TModel, TValue>(this IHtmlHelper<TModel> helper,
            Expression<Func<TModel, TValue>> expression, IEnumerable<SelectListItem> itemList,
            object htmlAttributes = null, bool renderFormControlClass = true, bool required = false)
        {
            var result = new StringBuilder();

            var attrs = HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes);
            if (renderFormControlClass)
                attrs = AddFormControlClassToHtmlAttributes(attrs);

            string dropDownHtml;
            using (var writer = new System.IO.StringWriter())
            {
                helper.DropDownListFor(expression, itemList, attrs).WriteTo(writer, System.Text.Encodings.Web.HtmlEncoder.Default);
                dropDownHtml = writer.ToString();
            }

            if (required)
                result.AppendFormat(
                    "<div class=\"input-group input-group-required\">{0}<div class=\"input-group-btn\"><span class=\"required\">*</span></div></div>",
                    dropDownHtml);
            else
                result.Append(dropDownHtml);

            return new HtmlString(result.ToString());
        }

        public static IHtmlContent NopTextAreaFor<TModel, TValue>(this IHtmlHelper<TModel> helper,
            Expression<Func<TModel, TValue>> expression, object htmlAttributes = null,
            bool renderFormControlClass = true, int rows = 4, int columns = 20, bool required = false)
        {
            var result = new StringBuilder();

            var attrs = HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes);
            if (renderFormControlClass)
                attrs = AddFormControlClassToHtmlAttributes(attrs);

            string textAreaHtml;
            using (var writer = new System.IO.StringWriter())
            {
                helper.TextAreaFor(expression, rows, columns, attrs).WriteTo(writer, System.Text.Encodings.Web.HtmlEncoder.Default);
                textAreaHtml = writer.ToString();
            }

            if (required)
                result.AppendFormat(
                    "<div class=\"input-group input-group-required\">{0}<div class=\"input-group-btn\"><span class=\"required\">*</span></div></div>",
                    textAreaHtml);
            else
                result.Append(textAreaHtml);

            return new HtmlString(result.ToString());
        }


        public static IHtmlContent NopDisplayFor<TModel, TValue>(this IHtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression)
        {
            string displayHtml;
            using (var writer = new System.IO.StringWriter())
            {
                helper.DisplayFor(expression).WriteTo(writer, System.Text.Encodings.Web.HtmlEncoder.Default);
                displayHtml = writer.ToString();
            }

            var sb = new StringBuilder();
            sb.AppendFormat("<div class=\"form-text-row\">{0}</div>", displayHtml);
            return new HtmlString(sb.ToString());
        }

        public static IHtmlContent NopDisplay<TModel>(this IHtmlHelper<TModel> helper, string expression)
        {
            var sb = new StringBuilder();
            sb.AppendFormat("<div class=\"form-text-row\">{0}</div>", expression);
            return new HtmlString(sb.ToString());
        }

        public static RouteValueDictionary AddFormControlClassToHtmlAttributes(IDictionary<string, object> htmlAttributes)
        {
            if (!htmlAttributes.ContainsKey("class") || htmlAttributes["class"] == null || string.IsNullOrEmpty(htmlAttributes["class"].ToString()))
                htmlAttributes["class"] = "form-control";
            else
                if (!htmlAttributes["class"].ToString().Contains("form-control"))
                htmlAttributes["class"] += " form-control";

            return new RouteValueDictionary(htmlAttributes);
        }

        #endregion

        #endregion

        #region Common extensions

        public static IHtmlContent RequiredHint(this IHtmlHelper helper, string additionalText = null)
        {
            var innerText = "*";
            if (!String.IsNullOrEmpty(additionalText))
                innerText += " " + additionalText;

            return new HtmlString($"<span class=\"required\">{WebUtility.HtmlEncode(innerText)}</span>");
        }

        public static string FieldNameFor<T, TResult>(this IHtmlHelper<T> html, Expression<Func<T, TResult>> expression)
        {
            return ExpressionHelper.GetExpressionText(expression);
        }
        public static string FieldIdFor<T, TResult>(this IHtmlHelper<T> html, Expression<Func<T, TResult>> expression)
        {
            var id = ExpressionHelper.GetExpressionText(expression);
            // replace dots and brackets with underscores
            id = id.Replace('.', '_').Replace('[', '_').Replace(']', '_');
            return id;
        }

        /// <summary>
        /// Creates a days, months, years drop down list using an HTML select control. 
        /// The parameters represent the value of the "name" attribute on the select control.
        /// </summary>
        /// <param name="html">HTML helper</param>
        /// <param name="dayName">"Name" attribute of the day drop down list.</param>
        /// <param name="monthName">"Name" attribute of the month drop down list.</param>
        /// <param name="yearName">"Name" attribute of the year drop down list.</param>
        /// <param name="beginYear">Begin year</param>
        /// <param name="endYear">End year</param>
        /// <param name="selectedDay">Selected day</param>
        /// <param name="selectedMonth">Selected month</param>
        /// <param name="selectedYear">Selected year</param>
        /// <param name="localizeLabels">Localize labels</param>
        /// <param name="htmlAttributes">HTML attributes</param>
		/// <param name="wrapTags">Wrap HTML select controls with span tags for styling/layout</param>
        /// <returns></returns>
        public static IHtmlContent DatePickerDropDowns(this IHtmlHelper html,
            string dayName, string monthName, string yearName,
            int? beginYear = null, int? endYear = null,
            int? selectedDay = null, int? selectedMonth = null, int? selectedYear = null,
            bool localizeLabels = true, object htmlAttributes = null, bool wrapTags = false)
        {
            var daysList = new StringBuilder();
            var monthsList = new StringBuilder();
            var yearsList = new StringBuilder();

            var htmlAttributesDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes);
            var attrString = new StringBuilder();
            foreach (var attr in htmlAttributesDictionary)
            {
                attrString.AppendFormat(" {0}=\"{1}\"", attr.Key, WebUtility.HtmlEncode(attr.Value?.ToString() ?? ""));
            }
            var attrs = attrString.ToString();

            string dayLocale, monthLocale, yearLocale;
            if (localizeLabels)
            {
                var locService = EngineContext.Current.Resolve<ILocalizationService>();
                dayLocale = locService.GetResource("Common.Day");
                monthLocale = locService.GetResource("Common.Month");
                yearLocale = locService.GetResource("Common.Year");
            }
            else
            {
                dayLocale = "Day";
                monthLocale = "Month";
                yearLocale = "Year";
            }

            var days = new StringBuilder();
            days.AppendFormat("<option value='{0}'>{1}</option>", "0", dayLocale);
            for (int i = 1; i <= 31; i++)
                days.AppendFormat("<option value='{0}'{1}>{0}</option>", i,
                    (selectedDay.HasValue && selectedDay.Value == i) ? " selected=\"selected\"" : null);

            var months = new StringBuilder();
            months.AppendFormat("<option value='{0}'>{1}</option>", "0", monthLocale);
            for (int i = 1; i <= 12; i++)
            {
                months.AppendFormat("<option value='{0}'{1}>{2}</option>",
                                    i,
                                    (selectedMonth.HasValue && selectedMonth.Value == i) ? " selected=\"selected\"" : null,
                                    CultureInfo.CurrentUICulture.DateTimeFormat.GetMonthName(i));
            }

            var years = new StringBuilder();
            years.AppendFormat("<option value='{0}'>{1}</option>", "0", yearLocale);

            if (beginYear == null)
                beginYear = DateTime.UtcNow.Year - 100;
            if (endYear == null)
                endYear = DateTime.UtcNow.Year;

            if (endYear > beginYear)
            {
                for (int i = beginYear.Value; i <= endYear.Value; i++)
                    years.AppendFormat("<option value='{0}'{1}>{0}</option>", i,
                        (selectedYear.HasValue && selectedYear.Value == i) ? " selected=\"selected\"" : null);
            }
            else
            {
                for (int i = beginYear.Value; i >= endYear.Value; i--)
                    years.AppendFormat("<option value='{0}'{1}>{0}</option>", i,
                        (selectedYear.HasValue && selectedYear.Value == i) ? " selected=\"selected\"" : null);
            }

            daysList.AppendFormat("<select name=\"{0}\"{1}>{2}</select>", dayName, attrs, days);
            monthsList.AppendFormat("<select name=\"{0}\"{1}>{2}</select>", monthName, attrs, months);
            yearsList.AppendFormat("<select name=\"{0}\"{1}>{2}</select>", yearName, attrs, years);

            if (wrapTags) 
            {
                string wrapDaysList = "<span class=\"days-list select-wrapper\">" + daysList + "</span>";
                string wrapMonthsList = "<span class=\"months-list select-wrapper\">" + monthsList + "</span>";
                string wrapYearsList = "<span class=\"years-list select-wrapper\">" + yearsList + "</span>";

                return new HtmlString(string.Concat(wrapDaysList, wrapMonthsList, wrapYearsList));
            }
            else
            {
                return new HtmlString(string.Concat(daysList, monthsList, yearsList));
            }
        }

        public static IHtmlContent Widget(this IHtmlHelper helper, string widgetZone, object additionalData = null, string area = null)
        {
            // In ASP.NET Core, Html.Action is replaced by ViewComponents
            // This should be converted to invoke a ViewComponent
            return new HtmlString($"<!-- Widget zone: {widgetZone} - use ViewComponent in ASP.NET Core -->");
        }

        /// <summary>
        /// Renders the standard label with a specified suffix added to label text
        /// </summary>
        /// <typeparam name="TModel">Model</typeparam>
        /// <typeparam name="TValue">Value</typeparam>
        /// <param name="html">HTML helper</param>
        /// <param name="expression">Expression</param>
        /// <param name="htmlAttributes">HTML attributes</param>
        /// <param name="suffix">Suffix</param>
        /// <returns>Label</returns>
        public static IHtmlContent LabelFor<TModel, TValue>(this IHtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, object htmlAttributes, string suffix)
        {
            string htmlFieldName = ExpressionHelper.GetExpressionText(expression);
            var metadata = html.ViewData.ModelMetadata;
            string resolvedLabelText = metadata.DisplayName ?? (metadata.PropertyName ?? htmlFieldName.Split(new[] { '.' }).Last());
            if (string.IsNullOrEmpty(resolvedLabelText))
            {
                return HtmlString.Empty;
            }
            
            if (!String.IsNullOrEmpty(suffix))
            {
                resolvedLabelText = String.Concat(resolvedLabelText, suffix);
            }

            var fieldId = htmlFieldName.Replace('.', '_').Replace('[', '_').Replace(']', '_');
            var dictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes);
            
            var sb = new StringBuilder();
            sb.AppendFormat("<label for=\"{0}\"", WebUtility.HtmlEncode(fieldId));
            foreach (var attr in dictionary)
            {
                sb.AppendFormat(" {0}=\"{1}\"", attr.Key, WebUtility.HtmlEncode(attr.Value?.ToString() ?? ""));
            }
            sb.AppendFormat(">{0}</label>", WebUtility.HtmlEncode(resolvedLabelText));

            return new HtmlString(sb.ToString());
        }

        #endregion
    }

    /// <summary>
    /// Helper class for expression text extraction (replaces System.Web.Mvc.ExpressionHelper)
    /// </summary>
    internal static class ExpressionHelper
    {
        public static string GetExpressionText<TModel, TValue>(Expression<Func<TModel, TValue>> expression)
        {
            return GetExpressionText((LambdaExpression)expression);
        }

        public static string GetExpressionText(LambdaExpression expression)
        {
            if (expression.Body is MemberExpression memberExpression)
            {
                return GetMemberExpressionText(memberExpression);
            }
            if (expression.Body is UnaryExpression unaryExpression && unaryExpression.Operand is MemberExpression operand)
            {
                return GetMemberExpressionText(operand);
            }
            return string.Empty;
        }

        private static string GetMemberExpressionText(MemberExpression expression)
        {
            var parts = new List<string>();
            var current = expression;
            while (current != null)
            {
                parts.Add(current.Member.Name);
                current = current.Expression as MemberExpression;
            }
            parts.Reverse();
            return string.Join(".", parts);
        }
    }
}
