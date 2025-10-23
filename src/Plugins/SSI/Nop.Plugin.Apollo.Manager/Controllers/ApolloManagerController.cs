using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Logging;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Core.Domain.Security;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Services.Security;
using Nop.Web.Factories;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

using Nop.Plugin.Apollo.Manager.Models;
using Nop.Plugin.Apollo.Manager.Models.Customers;
using Nop.Plugin.Apollo.Manager.Settings;
using Nop.Plugin.Apollo.Manager.Services;
using Nop.Plugin.Apollo.Manager.Domain.Orders;
using Nop.Plugin.Apollo.Manager.Factories;
using System.Linq;

using Nop.Plugin.Apollo.Manager.Models.Company;

namespace Nop.Plugin.Apollo.Manager.Controllers
{

    public class ApolloManagerController : BasePluginController
    {

        #region Fields

        private readonly IWorkContext _workContext;
        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly ISettingService _settingService;
        private readonly IStoreContext _storeContext;
        private readonly ILogger _logger;
        private readonly IPermissionService _permissionService;
        private readonly ICustomerService _customerService;
        private readonly IOrderService _orderService;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly ICheckoutModelFactory _checkoutModelFactory;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IOrderProcessingService _orderProcessingService;
        private readonly IPaymentService _paymentService;
        private readonly OrderSettings _orderSettings;
        private readonly IApolloManagerService _apolloManagerService;
        private readonly IApolloManagerInstallService _apolloManagerInstallService;
        private readonly ApolloManagerSettings _apolloManagerSettings;
        private readonly ICompanyModelFactory _companyModelFactory;
        private readonly IApolloManagerModelFactory _apolloManagerModelFactory;
        private readonly ICompanyAttributeModelFactory _companyAttributeModelFactory;
        private readonly IEntityGroupService _entityGroupService;

        SystemHelper _systemHelper = new SystemHelper();

        #endregion

        #region Ctor

        public ApolloManagerController(IWorkContext workContext,
            ILocalizationService localizationService,
            INotificationService notificationService,
            ISettingService settingService,
            IStoreContext storeContext,
            ILogger logger,
            IPermissionService permissionService,
            ICustomerService customerService,
            IOrderService orderService,
            IShoppingCartService shoppingCartService,
            ICheckoutModelFactory checkoutModelFactory,
            IGenericAttributeService genericAttributeService,
            IOrderProcessingService orderProcessingService,
            IPaymentService paymentService,
            OrderSettings orderSettings,
            IApolloManagerService apolloManagerService,
            ApolloManagerSettings apolloManagerSettings,
            IApolloManagerInstallService apolloManagerInstallService,
            ICompanyModelFactory companyModelFactory, 
            IApolloManagerModelFactory apolloManagerModelFactory,
            ICompanyAttributeModelFactory companyAttributeModelFactory,
            IEntityGroupService entityGroupService)

        {
            _workContext = workContext;
            _localizationService = localizationService;
            _notificationService = notificationService;
            _settingService = settingService;
            _storeContext = storeContext;
            _logger = logger;
            _permissionService = permissionService;
            _customerService = customerService;
            _orderService = orderService;
            _shoppingCartService = shoppingCartService;
            _checkoutModelFactory = checkoutModelFactory;
            _genericAttributeService = genericAttributeService;
            _orderProcessingService = orderProcessingService;
            _paymentService = paymentService;
            _orderSettings = orderSettings;
            _apolloManagerService = apolloManagerService;
            _apolloManagerSettings = apolloManagerSettings;
            _apolloManagerInstallService = apolloManagerInstallService;
            _companyModelFactory = companyModelFactory;
            _apolloManagerModelFactory = apolloManagerModelFactory;
            _companyAttributeModelFactory = companyAttributeModelFactory;
            _entityGroupService = entityGroupService;
        }

        #endregion

        #region Configure Methods

        [AuthorizeAdmin]
        [Area(AreaNames.Admin)]
        public async Task<IActionResult> Configure()
        {
            //load settings for a chosen store scope
            var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
            var apolloManagerSettings = await _settingService.LoadSettingAsync<ApolloManagerSettings>(storeScope);

            bool access = await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Configure, apolloManagerSettings.PublicKey, apolloManagerSettings.PrivateKey);

            var model = new ConfigurationModel
            {
                ActiveStoreScopeConfiguration = storeScope,
                Enabled = apolloManagerSettings.Enabled,
                PublicKey = apolloManagerSettings.PublicKey,
                PrivateKey = apolloManagerSettings.PrivateKey,
                DeleteCustomerOnMerge = apolloManagerSettings.DeleteCustomerOnMerge,
                CreateCompanyOrders = apolloManagerSettings.CreateCompanyOrders,
                AllowCreditOrders = apolloManagerSettings.AllowCreditOrders,
                AllowQuoteOrders = apolloManagerSettings.AllowQuoteOrders,
                SystemEmail = apolloManagerSettings.SystemEmail,
                CompanyName = apolloManagerSettings.CompanyName,
                TestMode = apolloManagerSettings.TestMode,
                DeleteTablesonUninstall = apolloManagerSettings.DeleteTablesonUninstall,
                DeleteConfigurationDataonUninstall = apolloManagerSettings.DeleteConfigurationDataonUninstall,

                DefaultCreditAccountNumber = apolloManagerSettings.DefaultCreditAccountNumber,
                TradeDebtorsAccountNumber = apolloManagerSettings.TradeDebtorsAccountNumber,
                TradeCreditorsAccountNumber = apolloManagerSettings.TradeCreditorsAccountNumber,
                DefaultSalesAccountNumber = apolloManagerSettings.DefaultSalesAccountNumber,
                DefaultExpencesAccountNumber = apolloManagerSettings.DefaultExpencesAccountNumber,
            };

            if (model.Enabled)
            {
                if (!access)
                    model.Enabled = false;
            }

            if (storeScope > 0)
            {
                model.Enabled_OverrideForStore = await _settingService.SettingExistsAsync(apolloManagerSettings, x => x.Enabled, storeScope);
                model.DeleteCustomerOnMerge_OverrideForStore = await _settingService.SettingExistsAsync(apolloManagerSettings, x => x.DeleteCustomerOnMerge, storeScope);
                model.CreateCompanyOrders_OverrideForStore = await _settingService.SettingExistsAsync(apolloManagerSettings, x => x.CreateCompanyOrders, storeScope);
                model.AllowCreditOrders_OverrideForStore = await _settingService.SettingExistsAsync(apolloManagerSettings, x => x.AllowCreditOrders, storeScope);
                model.AllowQuoteOrders_OverrideForStore = await _settingService.SettingExistsAsync(apolloManagerSettings, x => x.AllowQuoteOrders, storeScope);
                model.SystemEmail_OverrideForStore = await _settingService.SettingExistsAsync(apolloManagerSettings, x => x.SystemEmail, storeScope);
                model.CompanyName_OverrideForStore = await _settingService.SettingExistsAsync(apolloManagerSettings, x => x.CompanyName, storeScope);

                model.DefaultCreditAccountNumber_OverrideForStore = await _settingService.SettingExistsAsync(apolloManagerSettings, x => x.DefaultCreditAccountNumber, storeScope);
                model.TradeDebtorsAccountNumber_OverrideForStore = await _settingService.SettingExistsAsync(apolloManagerSettings, x => x.TradeDebtorsAccountNumber, storeScope);
                model.TradeCreditorsAccountNumber_OverrideForStore = await _settingService.SettingExistsAsync(apolloManagerSettings, x => x.TradeCreditorsAccountNumber, storeScope);
                model.DefaultSalesAccountNumber_OverrideForStore = await _settingService.SettingExistsAsync(apolloManagerSettings, x => x.DefaultSalesAccountNumber, storeScope);
                model.DefaultExpencesAccountNumber_OverrideForStore = await _settingService.SettingExistsAsync(apolloManagerSettings, x => x.DefaultExpencesAccountNumber, storeScope);
            }

            if (!access)
                _notificationService.ErrorNotification("Demo Version has Expired - Please enter the Public and Private Keys");

            return View("~/Plugins/SSI.Apollo.Manager/Views/Configure.cshtml", model);
        }

        [HttpPost]
        [AuthorizeAdmin]
        [Area(AreaNames.Admin)]
        [AutoValidateAntiforgeryToken]
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task<IActionResult> Configure(ConfigurationModel model)
        {
            if (!ModelState.IsValid)
                return await Configure();

            //load settings for a chosen store scope
            var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
            var apolloManagerSettings = await _settingService.LoadSettingAsync<ApolloManagerSettings>(storeScope);

            bool modelEnabled = apolloManagerSettings.Enabled;

            apolloManagerSettings.Enabled = model.Enabled;
            apolloManagerSettings.PublicKey = model.PublicKey;
            apolloManagerSettings.PrivateKey = model.PrivateKey;
            apolloManagerSettings.TestMode = model.TestMode;
            apolloManagerSettings.DeleteCustomerOnMerge = model.DeleteCustomerOnMerge;
            apolloManagerSettings.CreateCompanyOrders = model.CreateCompanyOrders;
            apolloManagerSettings.AllowQuoteOrders = model.AllowQuoteOrders;
            apolloManagerSettings.AllowCreditOrders = model.AllowCreditOrders;
            apolloManagerSettings.SystemEmail = model.SystemEmail;
            apolloManagerSettings.CompanyName = model.CompanyName;
            apolloManagerSettings.DeleteTablesonUninstall = model.DeleteTablesonUninstall;
            apolloManagerSettings.DeleteConfigurationDataonUninstall = model.DeleteConfigurationDataonUninstall;

            apolloManagerSettings.DefaultCreditAccountNumber = model.DefaultCreditAccountNumber;
            apolloManagerSettings.TradeDebtorsAccountNumber = model.TradeDebtorsAccountNumber;
            apolloManagerSettings.TradeCreditorsAccountNumber = model.TradeCreditorsAccountNumber;
            apolloManagerSettings.DefaultSalesAccountNumber = model.DefaultSalesAccountNumber;
            apolloManagerSettings.DefaultExpencesAccountNumber = model.DefaultExpencesAccountNumber;

            if (model.Enabled)
            {
                bool access = await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Configure, model.PublicKey, model.PrivateKey);
                if (!access)
                    model.Enabled = false;
            }

            await _settingService.SaveSettingAsync(apolloManagerSettings, x => x.PublicKey, 0, false);
            await _settingService.SaveSettingAsync(apolloManagerSettings, x => x.PrivateKey, 0, false);
            await _settingService.SaveSettingAsync(apolloManagerSettings, x => x.DeleteTablesonUninstall);
            await _settingService.SaveSettingAsync(apolloManagerSettings, x => x.DeleteConfigurationDataonUninstall);
            await _settingService.SaveSettingAsync(apolloManagerSettings, x => x.TestMode, 0, false);

            await _settingService.SaveSettingOverridablePerStoreAsync(apolloManagerSettings, x => x.Enabled, model.Enabled_OverrideForStore, storeScope, true);
            await _settingService.SaveSettingOverridablePerStoreAsync(apolloManagerSettings, x => x.DeleteCustomerOnMerge, model.DeleteCustomerOnMerge_OverrideForStore, storeScope, true);
            await _settingService.SaveSettingOverridablePerStoreAsync(apolloManagerSettings, x => x.CreateCompanyOrders, model.CreateCompanyOrders_OverrideForStore, storeScope, true);
            await _settingService.SaveSettingOverridablePerStoreAsync(apolloManagerSettings, x => x.AllowQuoteOrders, model.AllowQuoteOrders_OverrideForStore, storeScope, true);
            await _settingService.SaveSettingOverridablePerStoreAsync(apolloManagerSettings, x => x.AllowCreditOrders, model.AllowCreditOrders_OverrideForStore, storeScope, true);
            await _settingService.SaveSettingOverridablePerStoreAsync(apolloManagerSettings, x => x.SystemEmail, model.SystemEmail_OverrideForStore, storeScope, true);
            await _settingService.SaveSettingOverridablePerStoreAsync(apolloManagerSettings, x => x.CompanyName, model.CompanyName_OverrideForStore, storeScope, true);

            await _settingService.SaveSettingOverridablePerStoreAsync(apolloManagerSettings, x => x.DefaultCreditAccountNumber, model.DefaultCreditAccountNumber_OverrideForStore, storeScope, true);
            await _settingService.SaveSettingOverridablePerStoreAsync(apolloManagerSettings, x => x.TradeDebtorsAccountNumber, model.CompanyName_OverrideForStore, storeScope, true);
            await _settingService.SaveSettingOverridablePerStoreAsync(apolloManagerSettings, x => x.TradeCreditorsAccountNumber, model.TradeCreditorsAccountNumber_OverrideForStore, storeScope, true);
            await _settingService.SaveSettingOverridablePerStoreAsync(apolloManagerSettings, x => x.DefaultSalesAccountNumber, model.DefaultSalesAccountNumber_OverrideForStore, storeScope, true);
            await _settingService.SaveSettingOverridablePerStoreAsync(apolloManagerSettings, x => x.DefaultExpencesAccountNumber, model.DefaultExpencesAccountNumber_OverrideForStore, storeScope, true);

            if (storeScope == 0)
            {
                if (modelEnabled && !apolloManagerSettings.Enabled)
                {
                    await _apolloManagerInstallService.InstallLocalisationAsync(false);
                }
                else if (!modelEnabled && apolloManagerSettings.Enabled)
                {
                    await _apolloManagerInstallService.InstallLocalisationAsync(true);
                    await _apolloManagerInstallService.InstallPermissionsAsync(true);
                    await _apolloManagerInstallService.InstallCompanyAttributesAsync(true);

                    var systemUser = await _apolloManagerService.GetOrCreateSystemManagerAsync(apolloManagerSettings.SystemEmail,
                        apolloManagerSettings.CompanyName, storeScope);
                    if (systemUser == null)
                        _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.SystemManager.Error"));
                }
            }

            await _apolloManagerInstallService.InstallCompanyAttributesAsync(true);

            //now clear settings cache
            await _settingService.ClearCacheAsync();

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

            return await Configure();
        }

        #endregion

        #region Company Attributes Methods

        [AuthorizeAdmin]
        [Area(AreaNames.Admin)]
        public async Task<IActionResult> CompanyAttributes()
        {
            //load settings for a chosen store scope
            var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
            var apolloManagerSettings = await _settingService.LoadSettingAsync<ApolloManagerSettings>(storeScope);

            bool access = await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Configure, apolloManagerSettings.PublicKey, apolloManagerSettings.PrivateKey);

            var model = await _companyAttributeModelFactory.PrepareCompanyAttributeSearchModelAsync(new CompanyAttributeSearchModel());

            if (!access)
                _notificationService.ErrorNotification("Demo Version has Expired - Please enter the Public and Private Keys");

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/CompanyAttribute/CompanyAttributes.cshtml", model);
        }

        [HttpPost]
        [AuthorizeAdmin]
        [Area(AreaNames.Admin)]
        [AutoValidateAntiforgeryToken]
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task<IActionResult> CompanyAttributes(ConfigurationModel model)
        {
            if (!ModelState.IsValid)
                return await Configure();

            //load settings for a chosen store scope
            var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
            var apolloManagerSettings = await _settingService.LoadSettingAsync<ApolloManagerSettings>(storeScope);

            bool modelEnabled = apolloManagerSettings.Enabled;

            if (model.Enabled)
            {
                bool access = await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Configure, model.PublicKey, model.PrivateKey);
                if (!access)
                    model.Enabled = false;
            }

            if (storeScope == 0)
            {
                if (modelEnabled && !apolloManagerSettings.Enabled)
                {
                    await _apolloManagerInstallService.InstallLocalisationAsync(false);
                }
                else if (!modelEnabled && apolloManagerSettings.Enabled)
                {
                    await _apolloManagerInstallService.InstallLocalisationAsync(true);
                    await _apolloManagerInstallService.InstallPermissionsAsync(true);
                }
            }


            //now clear settings cache
            await _settingService.ClearCacheAsync();

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

            return await Configure();
        }

        #endregion

        #region Quote Methods

        public async virtual Task<IActionResult> ManagerCreateQuote(int? orderId)
        {
            string message = "";
            Order order = null;

            var customer = await _workContext.GetCurrentCustomerAsync();

            bool isAdmin = false;

            if (customer == null)
                return RedirectToRoute("HomePage");
            else
            {
                if (await _customerService.IsAdminAsync(customer))
                    isAdmin = true;
            }

            if (_apolloManagerSettings.TestMode)
            {
                message = "Apollo Manager Create Quote: " + orderId.ToString() + " for Customer: " + customer.Id.ToString();
                await _logger.InsertLogAsync(LogLevel.Debug, message);
            }

            if (orderId.HasValue)
            {
                //load order by identifier (if provided)
                order = await _orderService.GetOrderByIdAsync(orderId.Value);
            }

            if (order != null && (order.Deleted || order.PaymentStatus != PaymentStatus.Pending))
            {
                if (customer.Id != order.CustomerId && !isAdmin)
                    return RedirectToRoute("HomePage");

                return RedirectToRoute("CheckoutCompleted", new { orderId = order.Id });
            }

            try
            {
                return await ConfirmManagerOrder((int)CustomOrderStatus.Quote);
            }
            catch (Exception exc)
            {
                message = "Apollo Manager Redirect Exception" + exc.Message;
                await _logger.InsertLogAsync(LogLevel.Error, message);
                return RedirectToRoute("HomePage");
            }
        }

        public async virtual Task<IActionResult> ManagerCreateCreditOrder(int? orderId)
        {
            string message = "";
            Order order = null;

            var customer = await _workContext.GetCurrentCustomerAsync();

            bool isAdmin = false;

            if (customer == null)
                return RedirectToRoute("HomePage");
            else
            {
                if (await _customerService.IsAdminAsync(customer))
                    isAdmin = true;
            }

            if (_apolloManagerSettings.TestMode)
            {
                message = "Apollo Manager Create Quote: " + orderId.ToString() + " for Customer: " + customer.Id.ToString();
                await _logger.InsertLogAsync(LogLevel.Debug, message);
            }

            if (orderId.HasValue)
            {
                //load order by identifier (if provided)
                order = await _orderService.GetOrderByIdAsync(orderId.Value);
            }

            if (order != null && (order.Deleted || order.PaymentStatus != PaymentStatus.Pending))
            {
                if (customer.Id != order.CustomerId && !isAdmin)
                    return RedirectToRoute("HomePage");

                return RedirectToRoute("CheckoutCompleted", new { orderId = order.Id });
            }

            try
            {
                return await ConfirmManagerOrder((int)CustomOrderStatus.Pending);
            }
            catch (Exception exc)
            {
                message = "Apollo Manager Redirect Exception" + exc.Message;
                await _logger.InsertLogAsync(LogLevel.Error, message);
                return RedirectToRoute("HomePage");
            }
        }

        public async virtual Task<IActionResult> ManagerCreateOrder(int? orderId)
        {
            string message = "";
            Order order = null;

            var customer = await _workContext.GetCurrentCustomerAsync();

            bool isAdmin = false;

            if (customer == null)
                return RedirectToRoute("HomePage");
            else
            {
                if (await _customerService.IsAdminAsync(customer))
                    isAdmin = true;
            }

            if (_apolloManagerSettings.TestMode)
            {
                message = "Apollo Manager Create Order: " + orderId.ToString() + " for Customer: " + customer.Id.ToString();
                await _logger.InsertLogAsync(LogLevel.Debug, message);
            }

            if (orderId.HasValue)
            {
                //load order by identifier (if provided)
                order = await _orderService.GetOrderByIdAsync(orderId.Value);
            }

            if (order != null && (order.Deleted || order.PaymentStatus != PaymentStatus.Pending))
            {
                if (customer.Id != order.CustomerId && !isAdmin)
                    return RedirectToRoute("HomePage");

                return RedirectToRoute("Manager.Completed", new { orderId = order.Id });
            }

            try
            {
                if (order.OrderStatusId == (int)CustomOrderStatus.Quote)
                {
                    order.OrderStatusId = (int)CustomOrderStatus.Pending;
                    await _orderService.UpdateOrderAsync(order);
                }
            }
            catch (Exception exc)
            {
                message = "Apollo Manager Create Order Exception" + exc.Message;
                await _logger.InsertLogAsync(LogLevel.Error, message);
                return RedirectToRoute("HomePage");
            }

            return RedirectToRoute("OrderDetails", new { orderId = order.Id });
        }

        public virtual async Task<IActionResult> ConfirmManagerOrder(int orderStatus)
        {
            string message = string.Empty;
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();
            var cart = await _shoppingCartService.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, store.Id);

            if (cart.Count == 0)
                return RedirectToRoute("ShoppingCart");

            //model
            var model = await _checkoutModelFactory.PrepareConfirmOrderModelAsync(cart);
            try
            {
                //prepare order GUID
                var processPaymentRequest = new ProcessPaymentRequest();
                _paymentService.GenerateOrderGuid(processPaymentRequest);

                processPaymentRequest.StoreId = store.Id;
                processPaymentRequest.CustomerId = customer.Id;

                if (orderStatus == (int)CustomOrderStatus.Quote)
                    processPaymentRequest.PaymentMethodSystemName = ApolloManagerDefaults.SystemCreditPaymentMethod;
                else if (orderStatus == (int)CustomOrderStatus.Pending)
                    processPaymentRequest.PaymentMethodSystemName = ApolloManagerDefaults.SystemCreditPaymentMethod;

                //await _genericAttributeService.GetAttributeAsync<string>(customer, //ToDo
                //    NopCustomerDefaults.SelectedPaymentMethodAttribute, store.Id);

                var placeOrderResult = await _orderProcessingService.PlaceOrderAsync(processPaymentRequest);
                if (placeOrderResult.Success)
                {
                    var postProcessPaymentRequest = new PostProcessPaymentRequest
                    {
                        Order = placeOrderResult.PlacedOrder
                    };

                    postProcessPaymentRequest.Order.OrderStatusId = orderStatus;

                    await _orderService.UpdateOrderAsync(postProcessPaymentRequest.Order);

                    if (_apolloManagerSettings.TestMode)
                    {
                        message = "Apoll Manager Confirm Completed - Order : " + processPaymentRequest.OrderGuid.ToString();
                        await _logger.InsertLogAsync(LogLevel.Information, message);
                    }

                    return RedirectToRoute("Manager.Completed", new { orderId = placeOrderResult.PlacedOrder.Id });
                }

                string fullMessage = "Errors: ";
                foreach (var error in placeOrderResult.Errors)
                {
                    model.Warnings.Add(error);
                    fullMessage += error + " ";
                }

                message = "Apollo Manager Confirm Error - Order : " + processPaymentRequest.OrderGuid.ToString();
                await _logger.InsertLogAsync(LogLevel.Debug, message, fullMessage);

            }
            catch (Exception exc)
            {
                await _logger.ErrorAsync(exc.Message, exc);
                model.Warnings.Add(exc.Message);
            }

            //If we got this far, something failed, redisplay form
            return RedirectToRoute("ShoppingCart");
        }

        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> CheckoutCompleted(string orderId)
        {
            Order order = null;

            var store = await _storeContext.GetCurrentStoreAsync();
            var customer = await _workContext.GetCurrentCustomerAsync();

            if (_apolloManagerSettings.TestMode)
            {
                string message = "Apollo Manager Complete Quote for Id: " + orderId;
                await _logger.InsertLogAsync(LogLevel.Debug, message);
            }

            if (orderId != null)
            {
                //Load order by identifier (if provided)
                int orderNumber;
                bool status = Int32.TryParse(orderId, out orderNumber);
                if (status && orderNumber != 0)
                    order = await _orderService.GetOrderByIdAsync(orderNumber);
            }

            if (_apolloManagerSettings.CreateCompanyOrders)
            {
                var companyId = await _entityGroupService.GetActiveCompanyScopeAsync(customer.Id);
                if (order == null || order.Deleted || companyId != order.CustomerId)
                {
                    return RedirectToRoute("HomePage");
                }
            }
            else if (order == null || order.Deleted || customer.Id != order.CustomerId)
            {
                return RedirectToRoute("HomePage");
            }

            if (order.PaymentStatus == PaymentStatus.Paid || order.PaymentStatus == PaymentStatus.Authorized)
            {
                return RedirectToRoute("CheckoutCompleted", new { orderId = order.Id });
            }
            else if (order.PaymentStatus == PaymentStatus.Pending && order.OrderStatusId == (int)CustomOrderStatus.Quote)
            {
                //model
                var model = PrepareManagerCheckoutCompletedModel(order);
                return View("~/Plugins/SSI.Apollo.Manager/Views/FrontView/Completed.cshtml", model);
            }
            else if (order.PaymentStatus == PaymentStatus.Pending && order.OrderStatusId == (int)CustomOrderStatus.Pending)
            {
                //model
                var model = PrepareManagerCheckoutCompletedModel(order);
                return View("~/Plugins/SSI.Apollo.Manager/Views/FrontView/Completed.cshtml", model);
            }

            return RedirectToRoute("HomePage");
        }

        /// <summary>
        /// Prepare checkout completed model
        /// </summary>
        /// <param name="order">Order</param>
        /// <returns>Checkout completed model</returns>
        public virtual ApolloManagerCheckoutCompletedModel PrepareManagerCheckoutCompletedModel(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            bool isQuote = false;
            if (order.OrderStatusId == (int)CustomOrderStatus.Quote)
                isQuote = true;

            var model = new ApolloManagerCheckoutCompletedModel
            {
                OrderId = order.Id,
                OnePageCheckoutEnabled = _orderSettings.OnePageCheckoutEnabled,
                CustomOrderNumber = order.CustomOrderNumber,
                IsQuote = isQuote
            };

            return model;
        }

        #endregion

        #region Merge Customer Methods

        public async Task<IActionResult> MergeSearchCustomer(int id, string btnId)
        {
            int vendorId = 0;
            var vendor = await _workContext.GetCurrentVendorAsync();
            if (vendor != null)
                vendorId = vendor.Id;

            var searchModel = await _apolloManagerModelFactory.PrepareCustomerSearchModelAsync(new CustomerMergeSearchModel());

            if (id != 0)
                searchModel.Id = id;
            else
            {
                ViewBag.RefreshPage = true;
                ViewBag.btnId = "btnRefreshOrders";
            }

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Customer/SearchList.cshtml", searchModel);
        }

        [HttpPost]
        public virtual async Task<IActionResult> SearchCustomerList(CustomerMergeSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomers))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _apolloManagerModelFactory.PrepareCustomerListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> MergeSelectedCustomers(string selectedIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomers))
                return AccessDeniedView();

            Customer mainCustomer = null;

            if (selectedIds != null)
            {
                try
                {
                    var ids = selectedIds
                        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => Convert.ToInt32(x))
                        .ToArray();

                    for (int i = 0; i < ids.Count(); i++)
                    {
                        var customer = await _customerService.GetCustomerByIdAsync(ids[i]);
                        if (customer != null)
                        {
                            if (i == 0)
                            {
                                mainCustomer = customer;
                            }
                            else
                            {
                                //get customer orders
                                var orders = await _orderService.SearchOrdersAsync(customerId: ids[i]);
                                foreach(var o in orders)
                                {
                                    var order = await _orderService.GetOrderByIdAsync(o.Id);
                                    if (order != null)
                                    {
                                        order.CustomerId = mainCustomer.Id;
                                        await _orderService.UpdateOrderAsync(order);
                                    }
                                }

                                if (_apolloManagerSettings.DeleteCustomerOnMerge)
                                {
                                    await _customerService.DeleteCustomerAsync(customer);
                                }
                            }
                        }
                    }
                }
                catch (Exception exc)
                {
                    //prepare model
                    await _notificationService.ErrorNotificationAsync(exc, false);
                    return RedirectToAction("MergeSearchCustomer");
                }
            }

            return RedirectToAction("MergeSearchCustomer");
        }
        #endregion

    }
}
