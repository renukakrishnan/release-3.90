using NUnit.Framework;
using NUnit.Framework.Legacy;


namespace Nop.Web.MVC.Tests.Public.Infrastructure
{
    [TestFixture]
    public abstract class RoutesTestsBase
    {
        //TODO: Route testing in ASP.NET Core uses different patterns.
        //The old RouteTable.Routes approach from ASP.NET MVC 5 doesn't exist.
        //ASP.NET Core uses endpoint routing which requires a different testing approach
        //(e.g., using WebApplicationFactory or testing route patterns directly).

        [SetUp]
        public void Setup()
        {
            //Route registration in ASP.NET Core is done via endpoint routing middleware
            //and cannot be tested the same way as MVC 5 RouteTable.Routes
        }

        [TearDown]
        public void TearDown()
        {
        }
    }
}
