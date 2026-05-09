using Nop.Tests;
using NUnit.Framework;
using NUnit.Framework.Legacy;


namespace Nop.Data.Tests.Shipping
{
    [TestFixture]
    public class WarehousePersistenceTests : PersistenceTest
    {
        [Test]
        public void Can_save_and_load_warehouse()
        {
            var warehouse = this.GetTestWarehouse();

            var fromDb = SaveAndLoadEntity(this.GetTestWarehouse());
            fromDb.ShouldNotBeNull();
            fromDb.PropertiesShouldEqual(warehouse);
        }
    }
}