using Nop.Tests;
using NUnit.Framework;
using NUnit.Framework.Legacy;


namespace Nop.Data.Tests.Orders
{
    [TestFixture]
    public class ReturnRequestActionPersistenceTests : PersistenceTest
    {
        [Test]
        public void Can_save_and_load_returnRequestAction()
        {
            var returnRequestAction = this.GetTestReturnRequestAction();

            var fromDb = SaveAndLoadEntity(this.GetTestReturnRequestAction());
            fromDb.ShouldNotBeNull();
            fromDb.PropertiesShouldEqual(returnRequestAction);
        }
    }
}
