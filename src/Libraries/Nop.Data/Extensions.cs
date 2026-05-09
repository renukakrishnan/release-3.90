using System;
using Microsoft.EntityFrameworkCore;
using Nop.Core;

namespace Nop.Data
{
    public static class Extensions
    {
        /// <summary>
        /// Get unproxied entity type
        /// </summary>
        /// <remarks> If your Entity Framework context is proxy-enabled, 
        /// the runtime will create a proxy instance of your entities, 
        /// i.e. a dynamically generated class which inherits from your entity class 
        /// and overrides its virtual properties by inserting specific code useful for example 
        /// for tracking changes and lazy loading.
        /// </remarks>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static Type GetUnproxiedEntityType(this BaseEntity entity)
        {
            // In EF Core, proxy types are created by Castle.Core or similar
            // The unproxied type is the base type if the current type is a proxy
            var entityType = entity.GetType();
            if (entityType.Namespace == "Castle.Proxies" || entityType.Assembly.IsDynamic)
            {
                return entityType.BaseType;
            }
            return entityType;
        }
    }
}
