using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Nop.Data.Mapping
{
    /// <summary>
    /// Base entity type configuration for EF Core.
    /// Derived classes implement Configure(EntityTypeBuilder) to define entity mappings.
    /// </summary>
    public abstract class NopEntityTypeConfiguration<T> : IEntityTypeConfiguration<T> where T : class
    {
        /// <summary>
        /// Configure entity mapping
        /// </summary>
        /// <param name="builder">Entity type builder</param>
        public abstract void Configure(EntityTypeBuilder<T> builder);

        /// <summary>
        /// Developers can override this method in custom partial classes
        /// in order to add some custom initialization code to constructors
        /// </summary>
        protected virtual void PostInitialize()
        {
            
        }
    }
}
