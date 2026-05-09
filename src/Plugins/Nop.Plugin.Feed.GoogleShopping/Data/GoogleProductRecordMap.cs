using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nop.Plugin.Feed.GoogleShopping.Domain;

namespace Nop.Plugin.Feed.GoogleShopping.Data
{
    public partial class GoogleProductRecordMap : IEntityTypeConfiguration<GoogleProductRecord>
    {
        public void Configure(EntityTypeBuilder<GoogleProductRecord> builder)
        {
            builder.ToTable("GoogleProduct");
            builder.HasKey(x => x.Id);
        }
    }
}
