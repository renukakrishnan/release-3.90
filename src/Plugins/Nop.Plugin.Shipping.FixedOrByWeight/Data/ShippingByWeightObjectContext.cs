using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Nop.Core;
using Nop.Data;
using Nop.Plugin.Shipping.FixedOrByWeight.Domain;

namespace Nop.Plugin.Shipping.FixedOrByWeight.Data
{
    /// <summary>
    /// Object context
    /// </summary>
    public class ShippingByWeightObjectContext : IDbContext
    {
        #region Methods

        /// <summary>
        /// Install
        /// </summary>
        public void Install()
        {
            //create the table via raw SQL
            var sql = @"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ShippingByWeight]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[ShippingByWeight] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [StoreId] INT NOT NULL,
        [WarehouseId] INT NOT NULL,
        [CountryId] INT NOT NULL,
        [StateProvinceId] INT NOT NULL,
        [Zip] NVARCHAR(400) NULL,
        [ShippingMethodId] INT NOT NULL,
        [From] DECIMAL(18, 4) NOT NULL,
        [To] DECIMAL(18, 4) NOT NULL,
        [AdditionalFixedCost] DECIMAL(18, 4) NOT NULL,
        [PercentageRateOfSubtotal] DECIMAL(18, 4) NOT NULL,
        [RatePerWeightUnit] DECIMAL(18, 4) NOT NULL,
        [LowerWeightLimit] DECIMAL(18, 4) NOT NULL,
        PRIMARY KEY CLUSTERED ([Id] ASC)
    )
END";
            this.ExecuteSqlCommand(sql);
        }

        /// <summary>
        /// Uninstall
        /// </summary>
        public void Uninstall()
        {
            //drop the table
            var dropSql = @"IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ShippingByWeight')
BEGIN
    DROP TABLE [ShippingByWeight]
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
