using Nop.Tests;
using NUnit.Framework;
using NUnit.Framework.Legacy;


namespace Nop.Data.Tests.Messages
{
    [TestFixture]
    public class EmailAccountPersistenceTests : PersistenceTest
    {
        [Test]
        public void Can_save_and_load_emailAccount()
        {
            var emailAccount = this.GetTestEmailAccount();

            var fromDb = SaveAndLoadEntity(this.GetTestEmailAccount());
            fromDb.ShouldNotBeNull();
            fromDb.PropertiesShouldEqual(emailAccount);
        }
    }
}
