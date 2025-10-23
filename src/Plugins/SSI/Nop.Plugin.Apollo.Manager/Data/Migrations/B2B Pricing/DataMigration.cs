using System.Collections.Generic;
using System.Globalization;
using System.Linq;

using Nop.Data;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Localization;

using FluentMigrator;

using Nop.Plugin.Apollo.Integrator.Domain;

namespace Nop.Plugin.Apollo.Manager.Data.Migrations.B2BPricing
{
    [NopMigration("2024/01/15 00:00:00", "Apollo.Manager ERP Pricing Update")]
    public class ShippingManagerMigration : MigrationBase
    {
        #region Fields

        private readonly IMigrationManager _migrationManager;
        private readonly ILanguageService _languageService;
        private readonly ILocalizationService _localizationService;
        private readonly ISettingService _settingService;

        #endregion

        #region Ctor

        public ShippingManagerMigration(IMigrationManager migrationManager,
            ILanguageService languageService,
            ILocalizationService localizationService,
            ISettingService settingService)
        {
            _migrationManager = migrationManager;
            _languageService = languageService;
            _localizationService = localizationService;
            _settingService = settingService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Collect the UP migration expressions
        /// </summary>
        public override void Up()
        {
            if (!DataSettingsManager.IsDatabaseInstalled())
                return;

            //locales
            var languages = _languageService.GetAllLanguagesAsync(true).Result;
            var languageId = languages
                .FirstOrDefault(lang => lang.UniqueSeoCode == new CultureInfo(NopCommonDefaults.DefaultLanguageCulture).TwoLetterISOLanguageName)
                ?.Id;

            //_localizationService.AddOrUpdateLocaleResourceAsync(new Dictionary<string, string>
            //{

            //};

            // Try to create database tables
            if (!Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(CategoryCustomerRole))).Exists())
                Create.TableFor<CategoryCustomerRole>();
            else
            {
            }

            if (!Schema.Schema("dbo").Table(NameCompatibilityManager.GetTableName(typeof(ProductSKUExtension))).Exists())
                Create.TableFor<ProductSKUExtension>();
            else
            {
            }

        }

        /// <summary>
        /// Collects the DOWN migration expressions
        /// </summary>
        public override void Down()
        {
            // Nothing
        }

        #endregion
    }
}