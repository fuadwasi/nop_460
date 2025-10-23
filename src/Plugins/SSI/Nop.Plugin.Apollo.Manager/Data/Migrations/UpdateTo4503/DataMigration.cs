using System.Linq;
using FluentMigrator;
using Nop.Data;
using Nop.Data.Migrations;
using Nop.Data.Mapping;
using Nop.Data.Extensions;

using Nop.Plugin.Apollo.Integrator.Domain;
using Nop.Plugin.Apollo.Manager.Domain.Accounts;
using Nop.Plugin.Apollo.Manager.Domain.Customers;


namespace Nop.Plugin.Apollo.Manager.Data.Migrations.UpdateTo4503
{
    [NopMigration("2022/10/22 00:00:00:0000000", "Apollo.Manager database update", UpdateMigrationType.Data)]
    public class UpdateTo4503 : FluentMigrator.Migration
    {

        protected IMigrationManager _migrationManager;

        public UpdateTo4503(IMigrationManager migrationManager)
        {
            _migrationManager = migrationManager;
        }

        /// <summary>
        /// Collect the UP migration expressions
        /// </summary>
        public override void Up()
        {

            // Try to create database tables
            if (!Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(Department))).Exists())
                Create.TableFor<Department>();

            if (!Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(EntityGroup))).Exists())
                Create.TableFor<EntityGroup>();

            // Try to create database tables
            if (!Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(Position))).Exists())
                Create.TableFor<Position>();

            // Try to create database tables
            if (!Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(Account))).Exists())
                Create.TableFor<Account>();

            // Try to create database tables
            if (!Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(Transaction))).Exists())
                Create.TableFor<Transaction>();

        }

        /// <summary>
        /// Collect the Down migration expressions
        /// </summary>
        public override void Down()
        {
        }

    }
}
