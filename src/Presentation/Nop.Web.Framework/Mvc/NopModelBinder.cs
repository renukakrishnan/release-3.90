using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;


namespace Nop.Web.Framework.Mvc
{
    /// <summary>
    /// ASP.NET Core model binder that trims string values and calls BindModel on BaseNopModel
    /// </summary>
    public class NopModelBinder : IModelBinder
    {
        private readonly IModelBinder _fallbackBinder;

        public NopModelBinder(IModelBinder fallbackBinder)
        {
            _fallbackBinder = fallbackBinder;
        }

        public async Task BindModelAsync(ModelBindingContext bindingContext)
        {
            await _fallbackBinder.BindModelAsync(bindingContext);

            if (bindingContext.Result.IsModelSet && bindingContext.Result.Model is BaseNopModel nopModel)
            {
                // Trim string properties
                var properties = bindingContext.ModelType.GetProperties()
                    .Where(p => p.PropertyType == typeof(string) && p.CanWrite);
                
                foreach (var prop in properties)
                {
                    // Skip properties marked with [NoTrim]
                    if (prop.GetCustomAttributes(typeof(NoTrimAttribute), true).Any())
                        continue;

                    var value = (string)prop.GetValue(nopModel);
                    if (!string.IsNullOrEmpty(value))
                    {
                        prop.SetValue(nopModel, value.Trim());
                    }
                }
            }
        }
    }
}
