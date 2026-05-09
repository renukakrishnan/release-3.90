using System;
using System.Collections.Generic;
using System.Linq;
using Nop.Core;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;


namespace Nop.Web.Framework.Mvc
{
    /// <summary>
    /// This MetadataProvider adds some functionality on top of the default model metadata.
    /// It adds custom attributes (implementing IModelAttribute) to the model's metadata
    /// so that it can be retrieved later via DisplayMetadata.AdditionalValues.
    /// </summary>
    public class NopMetadataProvider : IDisplayMetadataProvider
    {
        public void CreateDisplayMetadata(DisplayMetadataProviderContext context)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));

            var attributes = context.Attributes;
            var additionalValues = attributes.OfType<IModelAttribute>().ToList();

            foreach (var additionalValue in additionalValues)
            {
                if (context.DisplayMetadata.AdditionalValues.ContainsKey(additionalValue.Name))
                    throw new NopException("There is already an attribute with the name of \"" + additionalValue.Name +
                                           "\" on this model.");
                context.DisplayMetadata.AdditionalValues.Add(additionalValue.Name, additionalValue);
            }
        }
    }
}
