using System;
using System.Data.Common;
using Nop.Core.Data;
using Microsoft.Data.SqlClient;


namespace Nop.Data
{
    /// <summary>
    /// SQL Server Compact Edition is not supported in .NET Core/.NET 5+.
    /// This class remains as a stub for backwards compatibility but throws NotSupportedException.
    /// </summary>
    public class SqlCeDataProvider : IDataProvider
    {
        /// <summary>
        /// Initialize connection factory
        /// </summary>
        public virtual void InitConnectionFactory()
        {
            throw new NotSupportedException("SQL Server Compact Edition (SQL CE) is not supported in .NET Core/.NET 5+. Please use SQL Server instead.");
        }

        /// <summary>
        /// Initialize database
        /// </summary>
        public virtual void InitDatabase()
        {
            throw new NotSupportedException("SQL Server Compact Edition (SQL CE) is not supported in .NET Core/.NET 5+. Please use SQL Server instead.");
        }

        /// <summary>
        /// Set database initializer
        /// </summary>
        public virtual void SetDatabaseInitializer()
        {
            throw new NotSupportedException("SQL Server Compact Edition (SQL CE) is not supported in .NET Core/.NET 5+. Please use SQL Server instead.");
        }

        /// <summary>
        /// A value indicating whether this data provider supports stored procedures
        /// </summary>
        public virtual bool StoredProceduredSupported
        {
            get { return false; }
        }

        /// <summary>
        /// A value indicating whether this data provider supports backup
        /// </summary>
        public bool BackupSupported
        {
            get { return false; }
        }

        /// <summary>
        /// Gets a support database parameter object (used by stored procedures)
        /// </summary>
        /// <returns>Parameter</returns>
        public virtual DbParameter GetParameter()
        {
            return new SqlParameter();
        }

        /// <summary>
        /// Maximum length of the data for HASHBYTES functions
        /// returns 0 if HASHBYTES function is not supported
        /// </summary>
        /// <returns>Length of the data for HASHBYTES functions</returns>
        public int SupportedLengthOfBinaryHash()
        {
            return 0;
        }
    }
}
