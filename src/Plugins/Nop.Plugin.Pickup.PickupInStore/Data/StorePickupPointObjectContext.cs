using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Nop.Core;
using Nop.Data;
using Nop.Plugin.Pickup.PickupInStore.Domain;

namespace Nop.Plugin.Pickup.PickupInStore.Data
{
    /// <summary>
    /// Object context for the pickup in store plugin
    /// </summary>
    public class StorePickupPointObjectContext : IDbContext
    {
        #region Methods

        /// <summary>
        /// Install object context
        /// </summary>
        public void Install()
        {
            //create the table via raw SQL
            var sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[StorePickupPoint]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[StorePickupPoint] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [Name] NVARCHAR(MAX) NULL,
        [Description] NVARCHAR(MAX) NULL,
        [AddressId] INT NOT NULL,
        [OpeningHours] NVARCHAR(MAX) NULL,
        [PickupFee] DECIMAL(18, 4) NOT NULL,
        [StoreId] INT NOT NULL,
        PRIMARY KEY CLUSTERED ([Id] ASC)
    )
END";
            this.ExecuteSqlCommand(sql);
        }

        /// <summary>
        /// Uninstall object context
        /// </summary>
        public void Uninstall()
        {
            //drop the table
            var dropSql = @"IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'StorePickupPoint')
BEGIN
    DROP TABLE [StorePickupPoint]
END";
            this.ExecuteSqlCommand(dropSql);
        }

        /// <summary>
        /// Get DbSet
        /// </summary>
        public DbSet<TEntity> Set<TEntity>() where TEntity : BaseEntity
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Save changes
        /// </summary>
        public int SaveChanges()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Execute stored procedure and load a list of entities at the end
        /// </summary>
        public IList<TEntity> ExecuteStoredProcedureList<TEntity>(string commandText, params object[] parameters)
            where TEntity : BaseEntity, new()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Creates a raw SQL query that will return elements of the given generic type.
        /// </summary>
        public IEnumerable<TElement> SqlQuery<TElement>(string sql, params object[] parameters)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Executes the given DDL/DML command against the database.
        /// </summary>
        public int ExecuteSqlCommand(string sql, bool doNotEnsureTransaction = false, int? timeout = null, params object[] parameters)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Detach an entity
        /// </summary>
        public void Detach(object entity)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets or sets a value indicating whether proxy creation setting is enabled (used in EF)
        /// </summary>
        public bool ProxyCreationEnabled { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether auto detect changes setting is enabled (used in EF)
        /// </summary>
        public bool AutoDetectChangesEnabled { get; set; }

        #endregion
    }
}
