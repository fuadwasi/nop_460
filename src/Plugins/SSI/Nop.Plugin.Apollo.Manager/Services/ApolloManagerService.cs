using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

using Nop.Core;
using Nop.Core.Events;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Discounts;
using Nop.Core.Domain.Localization;
using Nop.Core.Domain.Logging;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Core.Domain.Security;
using Nop.Core.Domain.Shipping;
using Nop.Core.Domain.Vendors;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Services.Stores;
using Nop.Services.Tax;
using Nop.Services.Vendors;

using Nop.Plugin.Apollo.Manager.Domain.Orders;
using Nop.Plugin.Apollo.Manager.Models;
using Nop.Plugin.Apollo.Manager.Settings;
using DocumentFormat.OpenXml.EMMA;

namespace Nop.Plugin.Apollo.Manager.Services
{
    public partial class ApolloManagerService : IApolloManagerService
    {

        #region Fields

        private readonly IEventPublisher _eventPublisher;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderItem> _orderItemRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly ApolloManagerSettings _apolloManagerSettings;
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        private readonly IProductAttributeService _productAttributeService;
        private readonly IProductTemplateService _productTemplateService;
        private readonly IStoreContext _storeContext;
        private readonly IPermissionService _permissionService;
        private readonly ILocalizationService _localizationService;
        private readonly ILogger _logger;
        private readonly IWorkContext _workContext;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IAddressService _addressService;
        private readonly ISettingService _settingService;
        private readonly ITaxService _taxService;
        private readonly ICurrencyService _currencyService;
        private readonly IPriceFormatter _priceFormatter;
        private readonly IStoreMappingService _storeMappingService;
        private readonly IAclService _aclService;
        private readonly IVendorService _vendorService;
        private readonly ICustomerService _customerService;
        private readonly IOrderProcessingService _orderProcessingService;
        private readonly IEncryptionService _encryptionService;

        SystemHelper _systemHelper = new SystemHelper();

        #endregion

        #region Ctor

        public ApolloManagerService(IEventPublisher eventPublisher,
            IRepository<Order> orderRepository,
            IRepository<OrderItem> orderItemRepository,
            IRepository<Product> productRepository,
            ApolloManagerSettings apolloManagerSettings,
            IOrderService orderService,
            IProductService productService,
            IProductAttributeService productAttributeService,
            IProductTemplateService productTemplateService,
            IStoreContext storeContext,
            IPermissionService permissionService,
            ILocalizationService localizationService,
            ILogger logger,
            IWorkContext workContext,
            IDateTimeHelper dateTimeHelper,
            IGenericAttributeService genericAttributeService,
            IAddressService addressService,
            ISettingService settingService,
            ITaxService taxService,
            ICurrencyService currencyService,
            IPriceFormatter priceFormatter,
            IStoreMappingService storeMappingService,
            IAclService aclService,
            IVendorService vendorService,
            ICustomerService customerService,
            IOrderProcessingService orderProcessingService,
            IEncryptionService encryptionService)
        {
            _eventPublisher = eventPublisher;
            _orderRepository = orderRepository;
            _orderItemRepository = orderItemRepository;
            _productRepository = productRepository;
            _apolloManagerSettings = apolloManagerSettings;
            _orderService = orderService;
            _productService = productService;
            _productAttributeService = productAttributeService;
            _productTemplateService = productTemplateService;
            _storeContext = storeContext;
            _permissionService = permissionService;
            _localizationService = localizationService;
            _logger = logger;
            _workContext = workContext;
            _dateTimeHelper = dateTimeHelper;
            _genericAttributeService = genericAttributeService;
            _addressService = addressService;
            _settingService = settingService;
            _taxService = taxService;
            _currencyService = currencyService;
            _priceFormatter = priceFormatter;
            _storeMappingService = storeMappingService;
            _aclService = aclService;
            _vendorService = vendorService;
            _customerService = customerService;
            _orderProcessingService = orderProcessingService;
            _encryptionService = encryptionService;
        }

        #endregion

        #region Custom properties

        #endregion

        #region Utility

        /// <summary>
        /// Gets a value indicating whether customer has a role
        /// </summary>
        /// <param name="customer">Customer</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the result
        /// </returns>
        /// 
        public virtual async Task<bool> IsOperatorAsync()
        {
            PermissionRecord acesss = _systemHelper.GetAccessPermission(SystemHelper.AccessMode.Operate);
            return await _permissionService.AuthorizeAsync(acesss);
        }

        public virtual async Task<bool> IsManagerAsync()
        {
            PermissionRecord acesss = _systemHelper.GetAccessPermission(SystemHelper.AccessMode.Manage);
            return await _permissionService.AuthorizeAsync(acesss);
        }

        public virtual async Task<bool> IsSupervisorAsync()
        {
            PermissionRecord acesss = _systemHelper.GetAccessPermission(SystemHelper.AccessMode.Supervisor);
            return await _permissionService.AuthorizeAsync(acesss);
        }

        public async Task<bool> IsStoreTheme(string theme, string defaultValue = "DefaultClean")
        {
            var storeTheme = await GetStoreTheme(defaultValue);
            return storeTheme == theme;
        }

        public async Task<string> GetStoreTheme(string defaultValue = "DefaultClean")
        {
            return await _settingService.GetSettingByKeyAsync("storeinformationsettings.defaultstoretheme",
                defaultValue, _storeContext.GetCurrentStore().Id, true);
        }

        public async Task<string> GetSupportedStoreTheme(string defaultValue = "DefaultClean")
        {
            var storeTheme = await GetStoreTheme();

            if (!_apolloManagerSettings.SupportedStoreThemes.Contains(storeTheme))
                return defaultValue;

            return storeTheme;
        }

        /// <summary>
        /// Get full name
        /// </summary>
        /// <param name="order">Order</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the customer full name
        /// </returns>
        public virtual async Task<string> GetOrderCustomerFullNameAsync(Order order, int orderId = 0, bool addEmail = false)
        {
            string fullName = string.Empty;
            string firstName = string.Empty;
            string lastName = string.Empty;
            string email = string.Empty;

            if (order == null)
                order = await _orderService.GetOrderByIdAsync(orderId);

            if (order == null)
                    throw new ArgumentNullException(nameof(order));

            var address = await _addressService.GetAddressByIdAsync(order.BillingAddressId);
            if (address != null)
            {
                firstName = address.FirstName;
                lastName = address.LastName;
                email = address.Email;
            }
            else
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (customer != null)
                {
                    firstName = customer.FirstName;
                    lastName = customer.LastName;
                    email = customer.Email;
                }
            }

            if (!string.IsNullOrWhiteSpace(firstName) && !string.IsNullOrWhiteSpace(lastName))
                fullName = $"{firstName} {lastName}";
            else
            {
                if (!string.IsNullOrWhiteSpace(firstName))
                    fullName = firstName;

                if (!string.IsNullOrWhiteSpace(lastName))
                    fullName = lastName;
            }

            if (addEmail)
                fullName += " (" + email + ")";

            return fullName;
        }

        /// <summary>
        /// Prepare default item
        /// </summary>
        /// <param name="items">Available items</param>
        /// <param name="withSpecialDefaultItem">Whether to insert the first special item for the default value</param>
        /// <param name="defaultItemText">Default item text; pass null to use "All" text</param>
        /// <returns>A task that represents the asynchronous operation</returns> 
        public virtual async Task PrepareDefaultItemAsync(IList<SelectListItem> items, bool withSpecialDefaultItem, string defaultItemText = null)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            //whether to insert the first special item for the default value
            if (!withSpecialDefaultItem)
                return;

            //at now we use "0" as the default value
            const string value = "0";

            string text = await _localizationService.GetResourceAsync("Admin.Common.All");

            //prepare item text
            text = defaultItemText != null ? await _localizationService.GetResourceAsync(defaultItemText) : text;

            //insert this default item at first
            items.Insert(0, new SelectListItem { Text = text, Value = value });

        }

        public async Task<string> GetLocalisedDisplayTimeFormatAsync()
        {
            var language = await _workContext.GetWorkingLanguageAsync();

            string shortTimePattern = CultureInfo.GetCultureInfo(language.LanguageCulture).DateTimeFormat.ShortTimePattern;

            string toDisplayFormat = ""; // Default

            if (shortTimePattern.Equals("HH:mm"))
                toDisplayFormat += " " + shortTimePattern;
            else if (shortTimePattern.Contains("h:"))
                toDisplayFormat = "h:mm tt";
            else if (shortTimePattern.Contains("H:"))
                toDisplayFormat = "H:mm tt";
            else
                toDisplayFormat = "HH:mm tt";

            return (toDisplayFormat);
        }

        public async Task<string> GetLocalisedDisplayShortDateFormatAsync()
        {
            var language = await _workContext.GetWorkingLanguageAsync();

            string shortDatePattern = CultureInfo.GetCultureInfo(language.LanguageCulture).DateTimeFormat.ShortDatePattern;

            string toShortFormat = "dd/MM/yyyy"; // Default pattern
            if (shortDatePattern.Contains("."))
                toShortFormat = "dd.MM.yyyy"; // Default pattern

            if (shortDatePattern.Contains("M/d/") || shortDatePattern.Contains("MM/dd/"))
                toShortFormat = "MM/dd/yyyy";
            else if (shortDatePattern.Contains("M.d.") || shortDatePattern.Contains("MM.dd."))
                toShortFormat = "MM.dd.yyyy";

            return (toShortFormat);
        }

        public async Task<string> GetLocalisedDisplayLongDateFormatAsync()
        {
            var language = await _workContext.GetWorkingLanguageAsync();

            string shortDatePattern = CultureInfo.GetCultureInfo(language.LanguageCulture).DateTimeFormat.ShortDatePattern;
            string shortTimePattern = CultureInfo.GetCultureInfo(language.LanguageCulture).DateTimeFormat.ShortTimePattern;

            string toDisplayFormat = await GetLocalisedDisplayShortDateFormatAsync();

            if (shortTimePattern.Equals("HH:mm"))
                toDisplayFormat += " " + shortTimePattern;
            else if (shortTimePattern.Contains("h:"))
                toDisplayFormat += " " + "h:mm tt";
            else if (shortTimePattern.Contains("H:"))
                toDisplayFormat += " " + "H:mm tt";
            else
                toDisplayFormat += " " + "HH:mm tt";

            return (toDisplayFormat);
        }

        public async Task<string> GetLocalisedDateTimeAsync(DateTime datetime, Language lang = null, bool full = false)
        {
            if (lang == null)
                lang = await _workContext.GetWorkingLanguageAsync();

            string formatedDateTime = string.Empty;
            string dateTimeFormat = await GetLocalisedDisplayLongDateFormatAsync();

            formatedDateTime = (await _dateTimeHelper.ConvertToUserTimeAsync(datetime, DateTimeKind.Utc)).ToString(dateTimeFormat, new CultureInfo(lang.LanguageCulture));

            return formatedDateTime;
        }

        #endregion

        #region Methods

        public async Task<bool> AuthorizeAsync(SystemHelper.AccessMode requestedAccess, string publicKey = "", string privateKey = "")
        {
            var store = await _storeContext.GetCurrentStoreAsync();

            bool hasKey = true;

            if (hasKey)
            {
                PermissionRecord acesss = _systemHelper.GetAccessPermission(requestedAccess);
                return await _permissionService.AuthorizeAsync(acesss);
            }

            return false;
        }

        /// <summary>
        /// Get custom order status
        /// </summary>
        /// <param name="order">Order</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task<string> GetCustomOrderStatusAsync(int status)
        {
            string statusText = string.Empty;

            switch (status)
            {
                case (int)CustomOrderStatus.Pending:
                    statusText = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.Pending);
                    break;
                case (int)CustomOrderStatus.Processing:
                    statusText = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.Processing);
                    break;
                case (int)CustomOrderStatus.Complete:
                    statusText = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.Complete);
                    break;
                case (int)CustomOrderStatus.Cancelled:
                    statusText = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.Cancelled);
                    break;
                case (int)CustomOrderStatus.Quote:
                    statusText = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.Quote);
                    break;
                case (int)CustomOrderStatus.Pick:
                    statusText = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.Pick);
                    break;
                case (int)CustomOrderStatus.Pack:
                    statusText = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.Pack);
                    break;
                case (int)CustomOrderStatus.Dispatch:
                    statusText = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.Dispatch);
                    break;
                case (int)CustomOrderStatus.PendingPickup:
                    statusText = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.PendingPickup);
                    break;
                case (int)CustomOrderStatus.PendingDispatch:
                    statusText = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.PendingDispatch);
                    break;
                case (int)CustomOrderStatus.OnHold:
                    statusText = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.OnHold);
                    break;
                case (int)CustomOrderStatus.NewBackorder:
                    statusText = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.NewBackorder);
                    break;
                case (int)CustomOrderStatus.Backorder:
                    statusText = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.Backorder);
                    break;
            }

            return statusText;
        }

        /// <summary>
        /// Checks order status
        /// </summary>
        /// <param name="order">Order</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task CheckOrderStatusAsync(Order order, bool direction)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            switch (order.OrderStatusId)
            {
                case (int)CustomOrderStatus.Quote:
                    if (direction)
                        await SetOrderStatusAsync(order, CustomOrderStatus.Pending, false);
                    break;

                case (int)CustomOrderStatus.Pending:
                    if (!direction)
                        await SetOrderStatusAsync(order, CustomOrderStatus.Quote, false);
                    else
                        await SetOrderStatusAsync(order, CustomOrderStatus.Pick, false);
                    break;

                case (int)CustomOrderStatus.Pick:
                case (int)CustomOrderStatus.Pack:
                case (int)CustomOrderStatus.Dispatch:
                case (int)CustomOrderStatus.PendingPickup:
                case (int)CustomOrderStatus.PendingDispatch:

                    if (order.ShippingStatus != ShippingStatus.ShippingNotRequired)
                    {
                        switch (order.OrderStatusId)
                        {
                            case (int)CustomOrderStatus.Pick:
                                if (!direction)
                                    await SetOrderStatusAsync(order, CustomOrderStatus.Pending, false);
                                else
                                    await SetOrderStatusAsync(order, CustomOrderStatus.Pack, false);
                                break;

                            case (int)CustomOrderStatus.Pack:
                                if (!direction)
                                    await SetOrderStatusAsync(order, CustomOrderStatus.Pick, false);
                                else
                                {
                                    if (order.ShippingRateComputationMethodSystemName.Contains("Pickup"))
                                        await SetOrderStatusAsync(order, CustomOrderStatus.PendingPickup, false);
                                    else
                                        await SetOrderStatusAsync(order, CustomOrderStatus.Dispatch, false);
                                }
                                break;

                            case (int)CustomOrderStatus.Dispatch:
                                if (!direction)
                                    await SetOrderStatusAsync(order, CustomOrderStatus.Pack, false);
                                else if (order.PaymentStatus == PaymentStatus.Paid ||
                                         order.PaymentStatus == PaymentStatus.Authorized)
                                    await SetOrderStatusAsync(order, CustomOrderStatus.Processing, false);
                                break;

                            case (int)CustomOrderStatus.PendingPickup:
                                if (!direction)
                                    await SetOrderStatusAsync(order, CustomOrderStatus.Pack, false);
                                else if (order.PaymentStatus == PaymentStatus.Paid ||
                                         order.PaymentStatus == PaymentStatus.Authorized)
                                    await SetOrderStatusAsync(order, CustomOrderStatus.Processing, false);
                                break;

                            case (int)CustomOrderStatus.PendingDispatch:
                                if (!direction)
                                    await SetOrderStatusAsync(order, CustomOrderStatus.Pack, false);
                                else if (order.PaymentStatus == PaymentStatus.Paid ||
                                         order.PaymentStatus == PaymentStatus.Authorized)
                                    await SetOrderStatusAsync(order, CustomOrderStatus.Dispatch, false);
                                break;
                        }

                    }
                    break;

                case (int)CustomOrderStatus.NewBackorder:
                    if (!direction)
                        await SetOrderStatusAsync(order, CustomOrderStatus.Pending, false);
                    else
                        await SetOrderStatusAsync(order, CustomOrderStatus.Backorder, false);
                    break;
                case (int)CustomOrderStatus.Backorder:
                    if (!direction)
                        await SetOrderStatusAsync(order, CustomOrderStatus.NewBackorder, false);
                    else
                        await SetOrderStatusAsync(order, CustomOrderStatus.Pick, false);
                    break;
            }
        }

        /// <summary>
        /// Sets an order status
        /// </summary>
        /// <param name="order">Order</param>
        /// <param name="os">New order status</param>
        /// <param name="notifyCustomer">True to notify customer</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task SetOrderStatusAsync(Order order, CustomOrderStatus os, bool notifyCustomer)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            var prevOrderStatus = order.OrderStatusId;
            if (prevOrderStatus == (int)os)
                return;

            //set and save new order status
            order.OrderStatusId = (int)os;
            await _orderService.UpdateOrderAsync(order);

            //order notes, notifications
            await AddOrderNoteAsync(order, $"Order status has been changed to {await _localizationService.GetLocalizedEnumAsync(os)}");

            if (prevOrderStatus != (int)CustomOrderStatus.Complete &&
                os == CustomOrderStatus.Complete
                && notifyCustomer)
            {

            }

        }

        /// <summary>
        /// Add order note
        /// </summary>
        /// <param name="order">Order</param>
        /// <param name="note">Note text</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task AddOrderNoteAsync(Order order, string note)
        {
            await _orderService.InsertOrderNoteAsync(new OrderNote
            {
                OrderId = order.Id,
                Note = note,
                DisplayToCustomer = false,
                CreatedOnUtc = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Gets built-in system record used for system tasks
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains a customer object
        /// </returns>
        public virtual async Task<Customer> GetOrCreateSystemManagerAsync(string email = null, string companyName = null, int storeId = 0)
        {
            if (email == null)
                email = "Manager@ApolloSystem.com";

            if (companyName == null)
                companyName = "System Manager";

            var systemCustomer = await _customerService.GetCustomerBySystemNameAsync(ApolloManagerDefaults.SystemCustomerName);
            if (systemCustomer == null)
            {
                //If for any reason the system user isn't in the database, then we add it
                systemCustomer = new Customer
                {
                    Email = email,
                    CustomerGuid = Guid.NewGuid(),
                    AdminComment = "Built-in system record used for management tasks",
                    Active = true,
                    IsSystemAccount = true,
                    SystemName = "SystemManager",
                    CreatedOnUtc = DateTime.UtcNow,
                    LastActivityDateUtc = DateTime.UtcNow,
                    RegisteredInStoreId = storeId,
                    Company = companyName
                };

                await _customerService.InsertCustomerAsync(systemCustomer);

                var systemManager = (await _customerService.GetAllCustomerRolesAsync()).Where(x => x.SystemName == "SystemManager").FirstOrDefault();
                if (systemManager == null)
                {
                    var systemManagerRole = new CustomerRole
                    {
                        Name = "System Manager",
                        Active = true,
                        SystemName = "SystemManager"
                    };

                    await _customerService.InsertCustomerRoleAsync(systemManagerRole);
                }

                systemManager = (await _customerService.GetAllCustomerRolesAsync()).Where(x => x.SystemName == "SystemManager").FirstOrDefault();
                if (systemManager != null)
                {
                    PermissionRecord superviseShipping = _systemHelper.GetAccessPermission(SystemHelper.AccessMode.Supervisor);
                    var permissionRecord = (await _permissionService.GetAllPermissionRecordsAsync()).Where(x => x.Name == superviseShipping.Name).FirstOrDefault();
                    if (permissionRecord != null)
                    {
                        await _customerService.AddCustomerRoleMappingAsync(new CustomerCustomerRoleMapping { CustomerRoleId = systemManager.Id, CustomerId = systemCustomer.Id });

                        var prcrm = new PermissionRecordCustomerRoleMapping { CustomerRoleId = systemManager.Id, PermissionRecordId = permissionRecord.Id };
                        await _permissionService.InsertPermissionRecordCustomerRoleMappingAsync(prcrm);
                    }

                    var registeredRole = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.RegisteredRoleName);

                    if (registeredRole is null)
                        throw new NopException("'Registered' role could not be loaded");

                    await _customerService.AddCustomerRoleMappingAsync(new CustomerCustomerRoleMapping { CustomerRoleId = registeredRole.Id, CustomerId = systemCustomer.Id });

                }
            }
            else
            {
                var customerUpdate = await _customerService.GetCustomerBySystemNameAsync(ApolloManagerDefaults.SystemCustomerName);
                if (customerUpdate != null)
                {
                    customerUpdate.Email = email;
                    customerUpdate.Company = companyName;
                    await _customerService.UpdateCustomerAsync(customerUpdate);
                }
            }

            return systemCustomer;
        }

        /// <summary>
        /// Get Company Name for Customer
        /// </summary>
        /// <returns>A string that represents the company name</returns> 
        public virtual async Task<string> GetCompanyNameForCustomerAsync(Customer customer)
        {
            var companyCustomer = await _customerService.GetCustomerByIdAsync(customer.Id);
            if (companyCustomer != null)
                return companyCustomer.Company;

            return "No Company";
        }

        /// <summary>
        /// Get Company Name for Customer
        /// </summary>
        /// <returns>A string that represents the company name</returns> 
        public virtual async Task<string> GetCompanyNameForCustomerAsync(int customerId)
        {
            var companyCustomer = await _customerService.GetCustomerByIdAsync(customerId);
            if (companyCustomer != null)
                return companyCustomer.Company;

            return "No Company";
        }

        /// <summary>
        /// Get Company Name for Employee
        /// </summary>
        /// <returns>A string that represents the company name</returns> 
        public virtual async Task<string> GetCompanyContactCustomerAsync(Customer customer)
        {
            var companyCustomer = await _customerService.GetCustomerByIdAsync(customer.Id);
            if (companyCustomer != null)
            {
                var firstName = customer.FirstName;
                var lastName = customer.LastName;
                return firstName + " " + lastName;
            }

            return "No Contact";
        }

        /// <summary>
        /// Get CustomerRole Name for CustomerRole
        /// </summary>
        /// <returns>A string that represents the customer role</returns> 
        public virtual async Task<string> GetCustomerRoleNameForCustomerAsync(int customerRoleId)
        {
            var roleName = "No Role";
            var customerRole = await _customerService.GetCustomerRoleByIdAsync(customerRoleId);
            if (customerRole != null)
                roleName = customerRole.Name;

            return roleName;
        }

        #endregion

    }

}