using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Routing;

using Nop.Core;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Plugins;
using Nop.Services.Security;
using Nop.Web.Framework.Infrastructure;
using Nop.Web.Framework.Menu;

using Nop.Plugin.Apollo.Manager.Settings;
using Nop.Plugin.Apollo.Manager.Services;
using Nop.Plugin.Apollo.Manager.Components;

namespace Nop.Plugin.Apollo.Manager
{
    /// <summary>
    /// Apollo.Manager Plugin
    /// </summary>
    public class ApolloManagerPlugin : BasePlugin, IWidgetPlugin, IAdminMenuPlugin
    {

        #region Fields

        private readonly IWorkContext _workContext;
        private readonly ILocalizationService _localizationService;
        private readonly IWebHelper _webHelper;
        private readonly ISettingService _settingService;
        private readonly IStoreContext _storeContext;
        private readonly ILogger _logger;
        private readonly IEncryptionService _encryptionService;
        private readonly IApolloManagerService _apolloManagerService;
        private readonly ApolloManagerSettings _apolloManagerSettings;

        SystemHelper _systemHelper = new SystemHelper();

        #endregion

        #region Ctor

        public ApolloManagerPlugin(IWorkContext workContext,
            ILocalizationService localizationService,
            IWebHelper webHelper,
            ISettingService settingService,
            IStoreContext storeContext,
            ILogger logger,
            IEncryptionService encryptionService,
            IApolloManagerService apolloManagerService,
            ApolloManagerSettings apolloManagerSettings)
        {
            _workContext = workContext;
            _localizationService = localizationService;
            _webHelper = webHelper;
            _settingService = settingService;
            _storeContext = storeContext;
            _logger = logger;
            _encryptionService = encryptionService;
            _apolloManagerService = apolloManagerService;
            _apolloManagerSettings = apolloManagerSettings;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets a configuration page URL
        /// </summary>
        public override string GetConfigurationPageUrl()
        {
            return $"{_webHelper.GetStoreLocation()}Admin/ApolloManager/Configure";
        }

        /// <summary>
        /// Install the plugin
        /// </summary>
        /// <returns>A task that represents the asynchronous operation</returns>
        public override async Task InstallAsync()
        {
            var store = await _storeContext.GetCurrentStoreAsync();

            string publicKeyInstall = "Not Required";
            string urlInstall = _systemHelper.GetDomainNameFromHost(store.Url);
            string privateKeyInstall = "Not Required";

            string message = string.Format("Installing plugin {0} for Store {1} with PublicKey {2} and PrivateKey {3}",
                "SSI.Apollo.Manager.", urlInstall, publicKeyInstall, privateKeyInstall);

            await _logger.InformationAsync(message);

            var settings = new ApolloManagerSettings
            {
                PublicKey = publicKeyInstall,
                PrivateKey = privateKeyInstall,
                TestMode = false,
                DeleteConfigurationDataonUninstall = false,
                DeleteTablesonUninstall = false,
                SystemEmail = "system@yourcompany.com",
                CompanyName = "Your Company Name",
                CreateCompanyOrders = true,
                AllowQuoteOrders = true,
                AllowCreditOrders = true,
                DefaultCreditAccountNumber = "1-1000",
                TradeDebtorsAccountNumber = "1-2000",
                TradeCreditorsAccountNumber = "2-1000",
                DefaultSalesAccountNumber = "4-1000",
                DefaultExpencesAccountNumber = "6-1000",
                ReportType = "1",
                FontFileName = "Calibri Regular.ttf"
            };
            
            await _settingService.SaveSettingAsync(settings);

            await _localizationService.AddOrUpdateLocaleResourceAsync(new Dictionary<string, string>
            {
                ["Plugins.Apollo.Manager.Note.Restart"] = "Please restart the application once the configuration has been modified.",

                ["Plugins.Apollo.Manager.Enabled"] = "Enabled",
                ["Plugins.Apollo.Manager.Enabled.Hint"] = "Please click to enable the plugin",

                ["Plugins.Apollo.Manager.PublicKey"] = "Public Key",
                ["Plugins.Apollo.Manager.PublicKey.Hint"] = "Please enter the Public Key provided",

                ["Plugins.Apollo.Manager.PrivateKey"] = "Private Key",
                ["Plugins.Apollo.Manager.PrivateKey.Hint"] = "Please enter the Private Key provided",

                ["Plugins.Apollo.Manager.TestMode"] = "Test Mode",
                ["Plugins.Apollo.Manager.TestMode.Hint"] = "Check to enable Testing Mode and Logging of Messages",

                ["Plugins.Apollo.Manager.DeleteCustomerOnMerge"] = "Delete Customer On Merge",
                ["Plugins.Apollo.Manager.DeleteCustomerOnMerge.Hint"] = "Check to delete customers when they have been merged",

                ["Plugins.Apollo.Manager.CreateCompanyOrders"] = "Create Company Orders",
                ["Plugins.Apollo.Manager.CreateCompanyOrders.Hint"] = "Check to create Company orders rather than Employee orders",

                ["Plugins.Apollo.Manager.AllowQuoteOrders"] = "Allow Quote Orders",
                ["Plugins.Apollo.Manager.AllowQuoteOrders.Hint"] = "Check to enable customers to create Order Quotes",

                ["Plugins.Apollo.Manager.AllowCreditOrders"] = "Allow Credit Orders",
                ["Plugins.Apollo.Manager.AllowCreditOrders.Hint"] = "Check to enable customers to create Orders on Credit",

                ["Plugins.Apollo.Manager.SystemEmail"] = "System Email", 
                ["Plugins.Apollo.Manager.SystemEmail.Hint"] = "Enter the System Email address",

                ["Plugins.Apollo.Manager.CompanyName"] = "Company Name",
                ["Plugins.Apollo.Manager.CompanyName.Hint"] = "Enter the System Company Name",

                ["Plugins.Apollo.Manager.SystemManager.Error"] = "Cannot create System Manager for Store",

                ["Plugins.Apollo.Manager.DeleteTablesonUninstall"] = "Delete Tables on Uninstall",
                ["Plugins.Apollo.Manager.DeleteTablesonUninstall.Hint"] = "Select to Delete Tables when Plugin Uninstalled",

                ["Plugins.Apollo.Manager.DeleteConfigurationDataonUninstall"] = "Delete Configuration Data on Uninstall",
                ["Plugins.Apollo.Manager.DeleteConfigurationDataonUninstall.Hint"] = "Select to Delete Configuration Data and Templates when Plugin Uninstalled",

                ["Plugins.Apollo.Manager.DefaultCreditAccountNumber"] = "Default Credit Account Number",
                ["Plugins.Apollo.Manager.DefaultCreditAccountNumber.Hint"] = "Pleae enter the Default Credit Account Number (e.g. 1-1000) ",

                ["Plugins.Apollo.Manager.TradeDebtorsAccountNumber"] = "Trade Debtors Account Number",
                ["Plugins.Apollo.Manager.TradeDebtorsAccountNumber.Hint"] = "Pleae enter the Trade Debtors Account Number (e.g. 1-2000) ",

                ["Plugins.Apollo.Manager.TradeCreditorsAccountNumber"] = "Trade Creditors Account Number",
                ["Plugins.Apollo.Manager.TradeCreditorsAccountNumber.Hint"] = "Pleae enter the Trade Creditors Account Number (e.g. 2-1000) ",

                ["Plugins.Apollo.Manager.DefaultSalesAccountNumber"] = "Default Sales Account Number",
                ["Plugins.Apollo.Manager.DefaultSalesAccountNumber.Hint"] = "Pleae enter the Default Sales Account Number (e.g. 4-1000) ",

                ["Plugins.Apollo.Manager.DefaultExpencesAccountNumber"] = "Default Expences Account Number",
                ["Plugins.Apollo.Manager.DefaultExpencesAccountNumber.Hint"] = "Pleae enter the Default Expences Account Number (e.g. 6-1000) ",

                ["Plugins.Apollo.Manager.Menu"] = "Apollo Manager",
                ["Plugins.Apollo.Manager.Configure"] = "Configure",
                ["Plugins.Apollo.Manager.Organisation"] = "Organisation",
                ["Plugins.Apollo.Manager.Company"] = "Companies",
                ["Plugins.Apollo.Manager.Department"] = "Departments",
                ["Plugins.Apollo.Manager.Position"] = "Positions",
                ["Plugins.Apollo.Manager.Orders"] = "Orders",
                ["Plugins.Apollo.Manager.Accounting"] = "Accounting",
                ["Plugins.Apollo.Manager.Account"] = "Accounts",
                ["Plugins.Apollo.Manager.Payment"] = "Payments",
                ["Plugins.Apollo.Manager.Receipt"] = "Receipts",
                ["Plugins.Apollo.Manager.Transaction"] = "Transactions",
                ["Plugins.Apollo.Manager.PaymentTerms"] = "Payment Terms",
                ["Plugins.Apollo.Manager.CompanyAttributes"] = "Company Attributes",

                ["Plugins.Apollo.Manager.Operations.Settings"] = "Operation Settings",
                ["Plugins.Apollo.Manager.Operations.Note"] = "Configuration Data and Demonstration Products will be installed when a system (Accommodation, Bookings, Appointments or Rentals) is enabled for All Stores. To display the Demonstration Products in other stores manually adjust the Product and Category Records. Ensure the End Date Attribute Display Order is Higher than Start Date in Product Attributes",

                ["Plugins.Apollo.Manager.Configure.Settings"] = "Configuration Settings",
                ["Plugins.Apollo.Manager.Settings.Note"] = "Enter the settings and click save. When upgrading and you wish to keep existing data then do not select the delete options below",

                ["Plugins.Apollo.Manager.Generate.LanguagePack"] = "Export Local Resources",

            });

            await base.InstallAsync();
        }

        /// <summary>
        /// Uninstall the plugin
        /// </summary>
        /// <returns>A task that represents the asynchronous operation</returns>
        public override async Task UninstallAsync()
        {
            //settings

            //locales
            await _localizationService.DeleteLocaleResourcesAsync("Plugins.Apollo.Manager.");

            await base.UninstallAsync();
        }

        #endregion

        #region Widgets

        /// <summary>
        /// Gets widget zones where this widget should be rendered
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the widget zones
        /// </returns>
        public Task<IList<string>> GetWidgetZonesAsync()
        {
            return Task.FromResult<IList<string>>(new List<string>
            {
                PublicWidgetZones.CheckoutPaymentMethodTop,
                PublicWidgetZones.OpCheckoutPaymentMethodTop,
                AdminWidgetZones.CustomerDetailsButtons
            });
        }

        /// <summary>
        /// Gets a name of a view component for displaying widget
        /// </summary>
        /// <param name="widgetZone">Name of the widget zone</param>
        /// <returns>View component name</returns>
        public Type GetWidgetViewComponent(string widgetZone)
        {
            if (widgetZone == null)
                throw new ArgumentNullException(nameof(widgetZone));

            if (widgetZone.Equals(PublicWidgetZones.CheckoutPaymentMethodTop) || widgetZone.Equals(PublicWidgetZones.OpCheckoutPaymentMethodTop))
                return typeof(ButtonsViewComponent);

            if (widgetZone.Equals(AdminWidgetZones.CustomerDetailsButtons))
                return typeof(CustomerMergeButtonViewComponent);

            return null;
        }

        /// <summary>
        /// Gets a value indicating whether to hide this plugin on the widget list page in the admin area
        /// </summary>
        public bool HideInWidgetList => false;

        #endregion

        public async System.Threading.Tasks.Task ManageSiteMapAsync(SiteMapNode rootNode)
        {
            //load settings for a chosen store scope

            SiteMapNode mainMenuItem = new SiteMapNode();
            SiteMapNode entityGroupMenuItem = new SiteMapNode();
            SiteMapNode manageOrders = new SiteMapNode();
            SiteMapNode manageOrganisation = new SiteMapNode();
            SiteMapNode manageCompanies = new SiteMapNode();
            SiteMapNode manageDepartments = new SiteMapNode();
            SiteMapNode managePositions = new SiteMapNode();
            SiteMapNode manageAccounting = new SiteMapNode();
            SiteMapNode manageAccounts = new SiteMapNode();
            SiteMapNode manageTransactions = new SiteMapNode();
            SiteMapNode managePayments = new SiteMapNode();
            SiteMapNode managePaymentTerms = new SiteMapNode();
            SiteMapNode manageCompanyAttributes = new SiteMapNode();
            SiteMapNode manageCategoryCustomerRoles = new SiteMapNode();
            SiteMapNode configureSystem = new SiteMapNode();

            var vendor = await _workContext.GetCurrentVendorAsync();

            var canOperate = await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Operate);
            var canManage = await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage);
            var canConfigure = await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Configure);


            if (_apolloManagerSettings.Enabled && canOperate)
            {
                var lrs = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Menu");
                if (lrs != null)
                {
                    mainMenuItem = new SiteMapNode()
                    {
                        SystemName = "Nop.Plugin.Apollo.Manager.Menu",
                        Title = lrs,
                        IconClass = "fa fa-users",
                        Visible = true
                    };
                }

                lrs = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Organisation");
                if (lrs != null)
                {
                    manageOrganisation = new SiteMapNode()
                    {
                        SystemName = "Nop.Plugin.Apollo.Manager.Organisation",
                        Title = lrs,
                        Visible = true,
                        IconClass = "fa fa-industry",
                        RouteValues = new RouteValueDictionary() { { "area", "Admin" } },
                    };
                }

                lrs = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Company");
                if (lrs != null)
                {
                    manageCompanies = new SiteMapNode()
                    {
                        SystemName = "Nop.Plugin.Apollo.Manager.Company",
                        Title = lrs,
                        ControllerName = "Company",
                        ActionName = "CompanyList",
                        Visible = true,
                        IconClass = "fa fa-building",
                        RouteValues = new RouteValueDictionary() { { "area", "Admin" } },
                    };
                }

                lrs = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Department");
                if (lrs != null)
                {
                    manageDepartments = new SiteMapNode()
                    {
                        SystemName = "Nop.Plugin.Apollo.Manager.Department",
                        Title = lrs,
                        ControllerName = "Department",
                        ActionName = "DepartmentList",
                        Visible = true,
                        IconClass = "fa fa-sitemap",
                        RouteValues = new RouteValueDictionary() { { "area", "Admin" } },
                    };
                }

                lrs = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Position");
                if (lrs != null)
                {
                    managePositions = new SiteMapNode()
                    {
                        SystemName = "Nop.Plugin.Apollo.Manager.Position",
                        Title = lrs,
                        ControllerName = "Position",
                        ActionName = "PositionList",
                        Visible = true,
                        IconClass = "fa fa-university",
                        RouteValues = new RouteValueDictionary() { { "area", "Admin" } },
                    };
                }

                lrs = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Orders");
                if (lrs != null)
                {
                    manageOrders = new SiteMapNode()
                    {
                        SystemName = "Nop.Plugin.Apollo.Manager.Order",
                        Title = lrs,
                        ControllerName = "Order",
                        ActionName = "List",
                        Visible = true,
                        IconClass = "fas fa-shopping-cart",
                        RouteValues = new RouteValueDictionary() { { "area", "Admin" } },
                    };
                }

                lrs = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Accounting");
                if (lrs != null)
                {
                    manageAccounting = new SiteMapNode()
                    {
                        SystemName = "Nop.Plugin.Apollo.Manager.Accounting",
                        Title = lrs,
                        Visible = true,
                        IconClass = "fas fa-balance-scale",
                        RouteValues = new RouteValueDictionary() { { "area", "Admin" } },
                    };
                }

                lrs = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Account");
                if (lrs != null)
                {
                    manageAccounts = new SiteMapNode()
                    {
                        SystemName = "Nop.Plugin.Apollo.Manager.Account",
                        Title = lrs,
                        ControllerName = "Account",
                        ActionName = "AccountList",
                        Visible = true,
                        IconClass = "fas fa-donate",
                        RouteValues = new RouteValueDictionary() { { "area", "Admin" } },
                    };
                }

                lrs = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Transaction");
                if (lrs != null)
                {
                    manageTransactions = new SiteMapNode()
                    {
                        SystemName = "Nop.Plugin.Apollo.Manager.Transaction",
                        Title = lrs,
                        ControllerName = "Account",
                        ActionName = "TransactionList",
                        Visible = true,
                        IconClass = "fas fa-dollar-sign",
                        RouteValues = new RouteValueDictionary() { { "area", "Admin" } },
                    };
                }

                lrs = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Payment");
                if (lrs != null)
                {
                    managePayments = new SiteMapNode()
                    {
                        SystemName = "Nop.Plugin.Apollo.Manager.Payment",
                        Title = lrs,
                        ControllerName = "Payment",
                        ActionName = "PaymentList",
                        Visible = true,
                        IconClass = "fa fa-credit-card",
                        RouteValues = new RouteValueDictionary() { { "area", "Admin" } },
                    };
                }

                lrs = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.PaymentTerms");
                if (lrs != null)
                {
                    managePaymentTerms = new SiteMapNode()
                    {
                        SystemName = "Nop.Plugin.Apollo.Manager.PaymentTerms",
                        Title = lrs,
                        ControllerName = "PaymentTerms",
                        ActionName = "PaymentTermsList",
                        Visible = true,
                        IconClass = "fas fa-money-bill",
                        RouteValues = new RouteValueDictionary() { { "area", "Admin" } },
                    };
                }

                if (await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Configure))
                {
                    lrs = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Configure");
                    if (lrs != null)
                    {
                        configureSystem = new SiteMapNode()
                        {
                            SystemName = "Nop.Plugin.Apollo.Manager.Configure",
                            Title = lrs,
                            ControllerName = "ApolloManager",
                            ActionName = "Configure",
                            Visible = true,
                            IconClass = "fa fa-dot-circle",
                            RouteValues = new RouteValueDictionary() { { "area", "Admin" } },
                        };
                    }

                    lrs = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.EntityGroup");
                    if (lrs != null)
                    {
                        entityGroupMenuItem = new SiteMapNode()
                        {
                            SystemName = "Nop.Plugin.Apollo.Manager.EntityGroup",
                            Title = lrs,
                            ControllerName = "EntityGroup",
                            ActionName = "EntityGroup",
                            Visible = true,
                            IconClass = "fas fa-users",
                            RouteValues = new RouteValueDictionary() { { "area", "Admin" } },
                        };
                    }

                    lrs = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.CompanyAttributes");
                    if (lrs != null)
                    {
                        manageCompanyAttributes = new SiteMapNode()
                        {
                            SystemName = "Nop.Plugin.Apollo.Manager.CompanyAttributes",
                            Title = lrs,
                            ControllerName = "ApolloManager",
                            ActionName = "CompanyAttributes",
                            Visible = true,
                            IconClass = "fa fa-cogs",
                            RouteValues = new RouteValueDictionary() { { "area", "Admin" } },
                        };
                    }

                    //lrs = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.CategoryCustomerRoles");
                    //if (lrs != null)
                    //{
                    //    manageCategoryCustomerRoles = new SiteMapNode()
                    //    {
                    //        SystemName = "Nop.Plugins.Apollo.Manager.CategoryCustomerRoles",
                    //        Title = lrs,
                    //        ControllerName = "CategoryCustomerRole",
                    //        ActionName = "List",
                    //        Visible = true,
                    //        IconClass = "fas fa-users",
                    //        RouteValues = new RouteValueDictionary() { { "area", "Admin" } },
                    //    };
                    //}
                }

                if (manageOrganisation != null)
                {
                    if (manageCompanies != null)
                        manageOrganisation.ChildNodes.Add(manageCompanies);

                    if (manageDepartments != null && canManage)
                        manageOrganisation.ChildNodes.Add(manageDepartments);

                    if (managePositions != null && canManage)
                        manageOrganisation.ChildNodes.Add(managePositions);

                    mainMenuItem.ChildNodes.Add(manageOrganisation);
                }

                if (manageOrders != null)
                    mainMenuItem.ChildNodes.Add(manageOrders);

                if (manageAccounting != null)
                {
                    if (manageAccounts != null)
                        manageAccounting.ChildNodes.Add(manageAccounts);

                    if (manageTransactions != null)
                        manageAccounting.ChildNodes.Add(manageTransactions);

                    if (managePayments != null)
                        manageAccounting.ChildNodes.Add(managePayments);

                    if (managePaymentTerms != null && canManage)
                        manageAccounting.ChildNodes.Add(managePaymentTerms);

                    mainMenuItem.ChildNodes.Add(manageAccounting);
                }

                if (canConfigure)
                {
                    //if (manageCategoryCustomerRoles != null)
                    //    mainMenuItem.ChildNodes.Add(manageCategoryCustomerRoles);

                    if (manageCompanyAttributes != null)
                        mainMenuItem.ChildNodes.Add(manageCompanyAttributes);

                    if (entityGroupMenuItem != null && vendor == null)
                        mainMenuItem.ChildNodes.Add(entityGroupMenuItem);

                    if (configureSystem != null && vendor == null)
                        mainMenuItem.ChildNodes.Add(configureSystem);
                }

                if (mainMenuItem != null)
                    rootNode.ChildNodes.Add(mainMenuItem);

            }
        }
    }
}