using System.Linq;
using FluentMigrator;
using Nop.Data;
using Nop.Data.Migrations;
using Nop.Data.Mapping;
using Nop.Data.Extensions;

using Nop.Plugin.Apollo.Integrator.Domain;
using Nop.Plugin.Apollo.Manager.Domain.Accounts;
using Nop.Plugin.Apollo.Manager.Domain.Customers;
using Nop.Plugin.Apollo.Manager.Domain.Company;

namespace Nop.Plugin.Apollo.Manager.Data.Migrations.UpdateTo4504
{
    [NopMigration("2022/10/24 00:00:00:0000000", "Apollo.Manager v4504 update", UpdateMigrationType.Data)]
    public class UpdateTo4504 : FluentMigrator.Migration
    {

        protected IMigrationManager _migrationManager;

        public UpdateTo4504(IMigrationManager migrationManager)
        {
            _migrationManager = migrationManager;
        }

        /// <summary>
        /// Collect the UP migration expressions
        /// </summary>
        public override void Up()
        {

            var transactionTableName = NameCompatibilityManager.GetTableName(typeof(Transaction));

            // Try to create database tables
            if (Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(Transaction))).Exists())
            {
                //add column
                var reconciledColumnName = "Reconciled";

                if (!Schema.Table(transactionTableName).Column(reconciledColumnName).Exists())
                {
                    Alter.Table(transactionTableName).AddColumn(reconciledColumnName).AsBoolean().NotNullable().SetExistingRowsTo(false);
                }

                //add column
                var deletedColumnName = "Deleted";

                if (!Schema.Table(transactionTableName).Column(deletedColumnName).Exists())
                {
                    Alter.Table(transactionTableName).AddColumn(deletedColumnName).AsBoolean().NotNullable().SetExistingRowsTo(false);
                }
            }

            // Try to create database tables
            if (!Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(CompanyAttribute))).Exists())
                Create.TableFor<CompanyAttribute>();

            if (!Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(CompanyAttributeValue))).Exists())
                Create.TableFor<CompanyAttributeValue>();

            if (!Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(PaymentTerms))).Exists())
                Create.TableFor<PaymentTerms>();
        }

        /// <summary>
        /// Collect the Down migration expressions
        /// </summary>
        public override void Down()
        {
        }

    }
}
