using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nop.Plugin.Pickup.PickupInStore.Domain;

namespace Nop.Plugin.Pickup.PickupInStore.Data
{
    public partial class StorePickupPointMap : IEntityTypeConfiguration<StorePickupPoint>
    {
        public void Configure(EntityTypeBuilder<StorePickupPoint> builder)
        {
            builder.ToTable("StorePickupPoint");
            builder.HasKey(point => point.Id);
            builder.Property(point => point.PickupFee).HasPrecision(18, 4);
        }
    }
}
