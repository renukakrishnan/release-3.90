using System;
using Microsoft.EntityFrameworkCore;

namespace Nop.Data.Initializers
{
    /// <summary>
    /// SQL Server Compact Edition is not supported in .NET Core/.NET 5+.
    /// This class remains as a stub for backwards compatibility.
    /// </summary>
    public abstract class SqlCeInitializer<T> where T : DbContext
    {
        public abstract void InitializeDatabase(T context);
    }
}
