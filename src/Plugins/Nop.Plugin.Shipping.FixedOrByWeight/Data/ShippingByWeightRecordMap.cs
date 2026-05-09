using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nop.Plugin.Shipping.FixedOrByWeight.Domain;

namespace Nop.Plugin.Shipping.FixedOrByWeight.Data
{
    public partial class ShippingByWeightRecordMap : IEntityTypeConfiguration<ShippingByWeightRecord>
    {
        public void Configure(EntityTypeBuilder<ShippingByWeightRecord> builder)
        {
            builder.ToTable("ShippingByWeight");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Zip).HasMaxLength(400);
        }
    }
}
