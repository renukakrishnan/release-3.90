using System;
using Microsoft.EntityFrameworkCore;
using Nop.Tests;
using NUnit.Framework;
using NUnit.Framework.Legacy;


namespace Nop.Data.Tests
{
    [TestFixture]
    public class SchemaTests
    {
        [Test]
        public void Can_generate_schema()
        {
            var options = new DbContextOptionsBuilder<NopObjectContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            var ctx = new NopObjectContext(options);
            string result = ctx.CreateDatabaseScript();
            result.ShouldNotBeNull();
        }
    }
}
