using Nop.Tests;
using NUnit.Framework;
using NUnit.Framework.Legacy;


namespace Nop.Data.Tests.Messages
{
    [TestFixture]
    public class QueuedEmailPersistenceTests : PersistenceTest
    {
        [Test]
        public void Can_save_and_load_queuedEmail()
        {
            var qe = this.GettestQueuedEmail();
            qe.EmailAccount = this.GetTestEmailAccount();

            var fromDb = SaveAndLoadEntity(qe);
            fromDb.ShouldNotBeNull();
            fromDb.PropertiesShouldEqual(this.GettestQueuedEmail());
            fromDb.EmailAccount.ShouldNotBeNull();
            fromDb.EmailAccount.PropertiesShouldEqual(this.GetTestEmailAccount());
        }
    }
}