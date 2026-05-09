using Nop.Tests;
using NUnit.Framework;
using NUnit.Framework.Legacy;


namespace Nop.Data.Tests.Shipping
{
    [TestFixture]
    public class ProductAvailabilityRangePersistenceTests : PersistenceTest
    {
        [Test]
        public void Can_save_and_load_productAvailabilityRange()
        {
            var productAvailabilityRange = this.GetTestProductAvailabilityRange();

            var fromDb = SaveAndLoadEntity(this.GetTestProductAvailabilityRange());
            fromDb.ShouldNotBeNull();
            fromDb.PropertiesShouldEqual(productAvailabilityRange);
        }
    }
}