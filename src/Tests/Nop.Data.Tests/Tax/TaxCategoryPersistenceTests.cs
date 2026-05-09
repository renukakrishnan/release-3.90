using Nop.Tests;
using NUnit.Framework;
using NUnit.Framework.Legacy;


namespace Nop.Data.Tests.Tax
{
    [TestFixture]
    public class TaxCategoryPersistenceTests : PersistenceTest
    {
        [Test]
        public void Can_save_and_load_taxCategory()
        {
            var taxCategory = this.GetTestTaxCategory();

            var fromDb = SaveAndLoadEntity(this.GetTestTaxCategory());
            fromDb.ShouldNotBeNull();
            fromDb.PropertiesShouldEqual(taxCategory);
        }
    }
}