using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Infrastructure;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Services.Configuration;
using Nop.Services.Stores;

using Nop.Plugin.Apollo.Integrator.Domain;
using Nop.Plugin.Apollo.Manager.Domain.Accounts;
using Nop.Plugin.Apollo.Manager.Domain.Customers;
using Nop.Plugin.Apollo.Manager.Domain.Company;

using Nop.Plugin.Apollo.Manager.Settings;

using FluentMigrator.Infrastructure;
using Nop.Data.Extensions;

namespace Nop.Plugin.Apollo.Manager.Data
{
    [NopMigration("2022/09/20 09:40:55:1687541", "Apollo.Manager base schema", MigrationProcessType.Installation)]
    public class SchemaMigration : FluentMigrator.Migration
    {
        protected IMigrationManager _migrationManager;
        protected ISettingService _settingService;
        protected IStoreService _storeService;
        protected IStoreContext _storeContext;
        protected IMigrationContext _context;
        protected ApolloManagerSettings _apolloManagerSettings;

        public SchemaMigration(IMigrationManager migrationManager,
            ISettingService settingService,
            IStoreService storeService,
            IStoreContext storeContext,
            IMigrationContext context,
            ApolloManagerSettings apolloManagerSettings)
        {
            _migrationManager = migrationManager;
            _settingService = settingService;
            _storeService = storeService;
            _storeContext = storeContext;
            _context = context;
            _apolloManagerSettings = apolloManagerSettings;
        }

        public override void Up()
        {
            // Try to create database tables

            if (!Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(Position))).Exists())
                Create.TableFor<Position>();

            if (!Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(Department))).Exists())
                Create.TableFor<Department>();

            if (!Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(EntityGroup))).Exists())
                Create.TableFor<EntityGroup>();

            if (!Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(Account))).Exists())
                Create.TableFor<Account>();

            if (!Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(Transaction))).Exists())
                Create.TableFor<Transaction>();

            if (!Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(CompanyAttribute))).Exists())
                Create.TableFor<CompanyAttribute>();

            if (!Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(CompanyAttributeValue))).Exists())
                Create.TableFor<CompanyAttributeValue>();

        }

        public override void Down()
        {
            if (_apolloManagerSettings.DeleteTablesonUninstall)
            {
                if (Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(Transaction))).Exists())
                    Delete.Table(NameCompatibilityManager.GetTableName(typeof(Transaction)));

                if (Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(Department))).Exists())
                    Delete.Table(NameCompatibilityManager.GetTableName(typeof(Department)));

                if (Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(Position))).Exists())
                    Delete.Table(NameCompatibilityManager.GetTableName(typeof(Position)));

                if (Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(Account))).Exists())
                    Delete.Table(NameCompatibilityManager.GetTableName(typeof(Account)));

                if (Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(EntityGroup))).Exists())
                    Delete.Table(NameCompatibilityManager.GetTableName(typeof(EntityGroup)));

                if (Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(CompanyAttribute))).Exists())
                    Delete.Table(NameCompatibilityManager.GetTableName(typeof(CompanyAttribute)));

                if (Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(CompanyAttributeValue))).Exists())
                    Delete.Table(NameCompatibilityManager.GetTableName(typeof(CompanyAttributeValue)));
            }

            if (_apolloManagerSettings.DeleteConfigurationDataonUninstall)
            {
                _settingService.DeleteSettingAsync<ApolloManagerSettings>();
            }
            else
            {
                _apolloManagerSettings.DeleteTablesonUninstall = false;
                _settingService.SaveSettingAsync(_apolloManagerSettings);
            }

        }
    }
}