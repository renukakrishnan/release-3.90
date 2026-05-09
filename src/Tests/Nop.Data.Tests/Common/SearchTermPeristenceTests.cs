using Nop.Tests;
using NUnit.Framework;
using NUnit.Framework.Legacy;


namespace Nop.Data.Tests.Common
{
    [TestFixture]
    public class SearchTermPeristenceTests : PersistenceTest
    {
        [Test]
        public void Can_save_and_load_searchTerm()
        {
            var searchTerm = this.GetTestSearchTerm();

            var fromDb = SaveAndLoadEntity(this.GetTestSearchTerm());
            fromDb.ShouldNotBeNull();

            fromDb.PropertiesShouldEqual(searchTerm);
        }
    }
}
