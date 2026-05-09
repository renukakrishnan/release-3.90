using Nop.Tests;
using NUnit.Framework;
using NUnit.Framework.Legacy;


namespace Nop.Data.Tests.Catalog
{
    [TestFixture]
    public class ProductTemplatePersistenceTests : PersistenceTest
    {
        [Test]
        public void Can_save_and_load_productTemplate()
        {
            var productTemplate = this.GetTestProductTemplate();

            var fromDb = SaveAndLoadEntity(this.GetTestProductTemplate());
            fromDb.ShouldNotBeNull();
            fromDb.PropertiesShouldEqual(productTemplate);
        }
    }
}
