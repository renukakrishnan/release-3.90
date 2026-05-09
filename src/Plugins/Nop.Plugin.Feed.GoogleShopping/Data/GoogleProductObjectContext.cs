using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Nop.Core;
using Nop.Data;
using Nop.Plugin.Feed.GoogleShopping.Domain;

namespace Nop.Plugin.Feed.GoogleShopping.Data
{
    /// <summary>
    /// Object context
    /// </summary>
    public class GoogleProductObjectContext : IDbContext
    {
        #region Ctor

        public GoogleProductObjectContext()
        {
        }

        #endregion

        #region Methods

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
        /// Install
        /// </summary>
        public void Install()
        {
            //create the table
            this.ExecuteSqlCommand("CREATE TABLE [GoogleProduct] ([Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY, [ProductId] INT NOT NULL, [Taxonomy] NVARCHAR(MAX) NULL, [CustomGoods] BIT NOT NULL, [Gender] NVARCHAR(MAX) NULL, [AgeGroup] NVARCHAR(MAX) NULL, [Color] NVARCHAR(MAX) NULL, [Size] NVARCHAR(MAX) NULL, [Material] NVARCHAR(MAX) NULL, [Pattern] NVARCHAR(MAX) NULL, [ItemGroupId] NVARCHAR(MAX) NULL)");
        }

        /// <summary>
        /// Uninstall
        /// </summary>
        public void Uninstall()
        {
            //drop the table
            var dropSql = @"IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'GoogleProduct')
BEGIN
    DROP TABLE [GoogleProduct]
END";
            this.ExecuteSqlCommand(dropSql);
        }

        /// <summary>
        /// Execute stores procedure and load a list of entities at the end
        /// </summary>
        /// <typeparam name="TEntity">Entity type</typeparam>
        /// <param name="commandText">Command text</param>
        /// <param name="parameters">Parameters</param>
        /// <returns>Entities</returns>
        public IList<TEntity> ExecuteStoredProcedureList<TEntity>(string commandText, params object[] parameters) where TEntity : BaseEntity, new()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Creates a raw SQL query that will return elements of the given generic type.  The type can be any type that has properties that match the names of the columns returned from the query, or can be a simple primitive type. The type does not have to be an entity type. The results of this query are never tracked by the context even if the type of object returned is an entity type.
        /// </summary>
        /// <typeparam name="TElement">The type of object returned by the query.</typeparam>
        /// <param name="sql">The SQL query string.</param>
        /// <param name="parameters">The parameters to apply to the SQL query string.</param>
        /// <returns>Result</returns>
        public IEnumerable<TElement> SqlQuery<TElement>(string sql, params object[] parameters)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Executes the given DDL/DML command against the database.
        /// </summary>
        /// <param name="sql">The command string</param>
        /// <param name="doNotEnsureTransaction">false - the transaction creation is not ensured; true - the transaction creation is ensured.</param>
        /// <param name="timeout">Timeout value, in seconds. A null value indicates that the default value of the underlying provider will be used</param>
        /// <param name="parameters">The parameters to apply to the command string.</param>
        /// <returns>The result returned by the database after executing the command.</returns>
        public int ExecuteSqlCommand(string sql, bool doNotEnsureTransaction = false, int? timeout = null, params object[] parameters)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Detach an entity
        /// </summary>
        /// <param name="entity">Entity</param>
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
