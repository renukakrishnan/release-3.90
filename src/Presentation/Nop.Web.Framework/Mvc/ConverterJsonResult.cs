using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Nop.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace Nop.Web.Framework.Mvc
{
    /// <summary>
    /// Represents custom JsonResult with using Json converters
    /// </summary>
    public class ConverterJsonResult : ActionResult
    {
        #region Fields

        private readonly JsonConverter[] _converters;

        #endregion

        #region Ctor

        public ConverterJsonResult(params JsonConverter[] converters)
        {
            _converters = converters;
        }

        #endregion

        #region Properties

        public object Data { get; set; }

        public string ContentType { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Enables processing of the result of an action method
        /// </summary>
        /// <param name="context">The context within which the result is executed</param>
        public override async Task ExecuteResultAsync(ActionContext context)
        {
            if (context == null)
                throw new ArgumentNullException("context");

            var response = context.HttpContext.Response;
            response.ContentType = !string.IsNullOrEmpty(ContentType) ? ContentType : MimeTypes.ApplicationJson;

            //serialize data with any converters
            if (Data != null)
            {
                var serialized = JsonConvert.SerializeObject(Data, _converters);
                await response.WriteAsync(serialized);
            }
        }

        #endregion
    }
}
