using System;
using Microsoft.EntityFrameworkCore;

namespace Nop.Data.Initializers
{
    /// <summary>
    /// SQL Server Compact Edition is not supported in .NET Core/.NET 5+.
    /// This class remains as a stub for backwards compatibility.
    /// </summary>
    /// <typeparam name="TContext">The type of the context.</typeparam>
    public class CreateCeDatabaseIfNotExists<TContext> : SqlCeInitializer<TContext> where TContext : DbContext
    {
        public override void InitializeDatabase(TContext context)
        {
            throw new NotSupportedException("SQL Server Compact Edition (SQL CE) is not supported in .NET Core/.NET 5+. Please use SQL Server instead.");
        }
    }
}
