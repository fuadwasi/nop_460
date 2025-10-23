using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Forums;
using Nop.Core.Domain.Gdpr;
using Nop.Core.Domain.Media;
using Nop.Core.Domain.Tax;
using Nop.Services.Affiliates;
using Nop.Services.Authentication.External;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Gdpr;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Media;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Services.Stores;
using Nop.Services.Tax;
using Nop.Web.Areas.Admin.Infrastructure.Mapper.Extensions;
using Nop.Web.Framework.Factories;
using Nop.Web.Framework.Models.Extensions;
using Nop.Web.Areas.Admin.Factories;

using Nop.Plugin.Apollo.Manager.Services;
using Nop.Plugin.Apollo.Manager.Models.Payments;
using Nop.Plugin.Apollo.Manager.Domain.Orders;
using StackExchange.Profiling.Internal;
using Nop.Web.Areas.Admin.Models.Orders;

namespace Nop.Plugin.Apollo.Manager.Factories
{
    /// <summary>
    /// Represents the customer model factory implementation
    /// </summary>
    public partial class PaymentModelFactory : IPaymentModelFactory
    {

        #region Fields

        private readonly AddressSettings _addressSettings;
        private readonly CustomerSettings _customerSettings;
        private readonly DateTimeSettings _dateTimeSettings;
        private readonly GdprSettings _gdprSettings;
        private readonly ForumSettings _forumSettings;
        private readonly IAclSupportedModelFactory _aclSupportedModelFactory;
        private readonly IAddressAttributeFormatter _addressAttributeFormatter;
        private readonly IAddressService _addressService;
        private readonly IAffiliateService _affiliateService;
        private readonly IAuthenticationPluginManager _authenticationPluginManager;
        private readonly IBackInStockSubscriptionService _backInStockSubscriptionService;
        private readonly IBaseAdminModelFactory _baseAdminModelFactory;
        private readonly ICountryService _countryService;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly ICustomerAttributeParser _customerAttributeParser;
        private readonly ICustomerAttributeService _customerAttributeService;
        private readonly ICustomerService _customerService;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IExternalAuthenticationService _externalAuthenticationService;
        private readonly IGdprService _gdprService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IGeoLookupService _geoLookupService;
        private readonly ILocalizationService _localizationService;
        private readonly INewsLetterSubscriptionService _newsLetterSubscriptionService;
        private readonly IOrderService _orderService;
        private readonly IPaymentPluginManager _paymentPluginManager;
        private readonly IPictureService _pictureService;
        private readonly IPriceFormatter _priceFormatter;
        private readonly IProductAttributeFormatter _productAttributeFormatter;
        private readonly IProductService _productService;
        private readonly IRewardPointService _rewardPointService;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly IStoreContext _storeContext;
        private readonly IStoreService _storeService;
        private readonly ITaxService _taxService;
        private readonly MediaSettings _mediaSettings;
        private readonly RewardPointsSettings _rewardPointsSettings;
        private readonly TaxSettings _taxSettings;
        private readonly ICompanyService _companyService;
        private readonly IDepartmentModelFactory _departmentModelFactory;
        private readonly IPositionModelFactory _positionModelFactory;
        private readonly IPaymentTermsModelFactory _paymentTermsModelFactory;
        private readonly IAccountModelFactory _accountModelFactory;
        private readonly IApolloManagerService _apolloManagerService;
        private readonly IAccountService _accountService;

        #endregion

        #region Ctor

        public PaymentModelFactory(AddressSettings addressSettings,
            CustomerSettings customerSettings,
            DateTimeSettings dateTimeSettings,
            GdprSettings gdprSettings,
            ForumSettings forumSettings,
            IAclSupportedModelFactory aclSupportedModelFactory,
            IAddressAttributeFormatter addressAttributeFormatter,
            IAddressService addressService,
            IAffiliateService affiliateService,
            IAuthenticationPluginManager authenticationPluginManager,
            IBackInStockSubscriptionService backInStockSubscriptionService,
            IBaseAdminModelFactory baseAdminModelFactory,
            ICountryService countryService,
            ICustomerActivityService customerActivityService,
            ICustomerAttributeParser customerAttributeParser,
            ICustomerAttributeService customerAttributeService,
            ICustomerService customerService,
            IDateTimeHelper dateTimeHelper,
            IExternalAuthenticationService externalAuthenticationService,
            IGdprService gdprService,
            IGenericAttributeService genericAttributeService,
            IGeoLookupService geoLookupService,
            ILocalizationService localizationService,
            INewsLetterSubscriptionService newsLetterSubscriptionService,
            IOrderService orderService,
            IPaymentPluginManager paymentPluginManager,
            IPictureService pictureService,
            IPriceFormatter priceFormatter,
            IProductAttributeFormatter productAttributeFormatter,
            IProductService productService,
            IRewardPointService rewardPointService,
            IShoppingCartService shoppingCartService,
            IStateProvinceService stateProvinceService,
            IStoreContext storeContext,
            IStoreService storeService,
            ITaxService taxService,
            MediaSettings mediaSettings,
            RewardPointsSettings rewardPointsSettings,
            TaxSettings taxSettings,
            ICompanyService companyService,
            IDepartmentModelFactory departmentModelFactory,
            IPositionModelFactory positionModelFactory,
            IPaymentTermsModelFactory paymentTermsModelFactory,
            IAccountModelFactory accountModelFactory,
            IApolloManagerService apolloManagerService,
            IAccountService accountService)
        {
            _addressSettings = addressSettings;
            _customerSettings = customerSettings;
            _dateTimeSettings = dateTimeSettings;
            _gdprSettings = gdprSettings;
            _forumSettings = forumSettings;
            _aclSupportedModelFactory = aclSupportedModelFactory;
            _addressAttributeFormatter = addressAttributeFormatter;
            _addressService = addressService;
            _affiliateService = affiliateService;
            _authenticationPluginManager = authenticationPluginManager;
            _backInStockSubscriptionService = backInStockSubscriptionService;
            _baseAdminModelFactory = baseAdminModelFactory;
            _countryService = countryService;
            _customerActivityService = customerActivityService;
            _customerAttributeParser = customerAttributeParser;
            _customerAttributeService = customerAttributeService;
            _customerService = customerService;
            _dateTimeHelper = dateTimeHelper;
            _externalAuthenticationService = externalAuthenticationService;
            _gdprService = gdprService;
            _genericAttributeService = genericAttributeService;
            _geoLookupService = geoLookupService;
            _localizationService = localizationService;
            _newsLetterSubscriptionService = newsLetterSubscriptionService;
            _orderService = orderService;
            _paymentPluginManager = paymentPluginManager;
            _pictureService = pictureService;
            _priceFormatter = priceFormatter;
            _productAttributeFormatter = productAttributeFormatter;
            _productService = productService;
            _rewardPointService = rewardPointService;
            _shoppingCartService = shoppingCartService;
            _stateProvinceService = stateProvinceService;
            _storeContext = storeContext;
            _storeService = storeService;
            _taxService = taxService;
            _mediaSettings = mediaSettings;
            _rewardPointsSettings = rewardPointsSettings;
            _taxSettings = taxSettings;
            _companyService = companyService;
            _departmentModelFactory = departmentModelFactory;
            _positionModelFactory = positionModelFactory;
            _paymentTermsModelFactory = paymentTermsModelFactory;
            _accountModelFactory  = accountModelFactory;
            _apolloManagerService = apolloManagerService;
            _accountService = accountService;
        }

        #endregion

        #region Utilities

        #endregion

        #region Payment

        ///// <summary>
        ///// Prepare payment model
        ///// </summary>
        ///// <param name="model">Transaction model</param>
        ///// <param name="transaction">Transaction</param>
        ///// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        ///// <returns>
        ///// A task that represents the asynchronous operation
        ///// The task result contains the Transaction model
        ///// </returns> 
        //public virtual async Task<PaymentModel> PreparePaymentModelAsync(PaymentModel model, Customer customer, bool excludeProperties = false)
        //{
        //    return model;
        //}

        /// <summary>
        /// Prepare payment search model
        /// </summary>
        /// <param name="searchModel">Transaction search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Transaction search model
        /// </returns> 
        public virtual async Task<PaymentSearchModel> PreparePaymentSearchModelAsync(PaymentSearchModel searchModel, Customer company)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            searchModel.UsernamesEnabled = _customerSettings.UsernamesEnabled;
            searchModel.FirstNameEnabled = _customerSettings.FirstNameEnabled;
            searchModel.LastNameEnabled = _customerSettings.LastNameEnabled;

            //prepare page parameters
            searchModel.SetGridPageSize();

            return searchModel;
        }

        public virtual async Task<PaymentListModel> PreparePaymentListModelAsync(PaymentSearchModel searchModel)
        {

            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //get customers
            var customers = await _companyService.GetAllCompaniesAsync(email: searchModel.SearchEmail,
                username: searchModel.SearchUsername,
                firstName: searchModel.SearchFirstName,
                lastName: searchModel.SearchLastName,
                company: searchModel.SearchCompany,
                orderId: !string.IsNullOrEmpty(searchModel.SearchOrderId) ? int.Parse(searchModel.SearchOrderId) : 0,
                paymentId: !string.IsNullOrEmpty(searchModel.SearchPaymentId) ? int.Parse(searchModel.SearchPaymentId) : 0,
                pageIndex: searchModel.Page - 1, pageSize: searchModel.PageSize);

            //prepare list model
            var model = await new PaymentListModel().PrepareToGridAsync(searchModel, customers, () =>
            {
                var list = customers.SelectAwait(async customer =>
                {
                    //fill in model values from the entity
                    var paymentModel = customer.ToModel<PaymentModel>();

                    paymentModel.CompanyName = customer.Company;

                    paymentModel.Email = (await _customerService.IsRegisteredAsync(customer))
                        ? customer.Email
                        : await _localizationService.GetResourceAsync("Admin.Customers.Guest");
                    paymentModel.FullName = await _customerService.GetCustomerFullNameAsync(customer);

                    paymentModel.Company = paymentModel.CompanyName;
                    paymentModel.Company += "<br>" + "(" + paymentModel.FullName + ")";
                    paymentModel.Company += "<br>" + "<a href=\"mailto:" + paymentModel.Email + "\">" + paymentModel.Email + "</a>";
                   
                    await _accountModelFactory.PreparePaymentDetailsAsync(paymentModel);

                    if (searchModel.CreditLimitExceeded && paymentModel.CreditLimitExceeded)
                        return paymentModel;
                    else if (searchModel.HasAccountCredit && paymentModel.HasAccountCredit)
                        return paymentModel;
                    else if (searchModel.HasCreditAccount && paymentModel.HasCreditAccount)
                        return paymentModel;
                    else if (!searchModel.CreditLimitExceeded &&
                             !searchModel.HasAccountCredit &&
                             !searchModel.HasCreditAccount)
                        return paymentModel;
                    else
                        return null;

                }).Where(item => item is not null);

                return list;

            });

            return model;
        }

        #endregion

        #region Receipts

        /// <summary>
        /// Prepare order search model
        /// </summary>
        /// <param name="searchModel">Order search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the order search model
        /// </returns>
        public virtual async Task<ReceiptSearchModel> PrepareReceiptSearchModelAsync(ReceiptSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            await _baseAdminModelFactory.PreparePaymentStatusesAsync(searchModel.AvailablePaymentStatuses);
            if (searchModel.AvailablePaymentStatuses.Any())
            {
                if (searchModel.PaymentStatusIds?.Any() ?? false)
                {
                    var ids = searchModel.PaymentStatusIds.Select(id => id.ToString());
                    searchModel.AvailablePaymentStatuses.Where(statusItem => ids.Contains(statusItem.Value)).ToList()
                        .ForEach(statusItem => statusItem.Selected = true);
                }
                else
                    searchModel.AvailablePaymentStatuses.FirstOrDefault().Selected = true;
            }

            //prepare available payment methods
            searchModel.AvailablePaymentMethods = (await _paymentPluginManager.LoadAllPluginsAsync()).Select(method =>
                new SelectListItem { Text = method.PluginDescriptor.FriendlyName, Value = method.PluginDescriptor.SystemName }).ToList();
            searchModel.AvailablePaymentMethods.Insert(0, new SelectListItem { Text = await _localizationService.GetResourceAsync("Admin.Common.All"), Value = string.Empty });

            //prepare grid
            searchModel.SetGridPageSize();

            return searchModel;
        }

        /// <summary>
        /// Prepare paged order list model
        /// </summary>
        /// <param name="searchModel">Order search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the order list model
        /// </returns>
        public virtual async Task<ReceiptListModel> PrepareReceiptListModelAsync(ReceiptSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //get parameters to filter orders
            var paymentStatusIds = (searchModel.PaymentStatusIds?.Contains(0) ?? true) ? null : searchModel.PaymentStatusIds.ToList();

            var startDateValue = !searchModel.StartDate.HasValue ? null
                : (DateTime?)_dateTimeHelper.ConvertToUtcTime(searchModel.StartDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync());
            var endDateValue = !searchModel.EndDate.HasValue ? null
                : (DateTime?)_dateTimeHelper.ConvertToUtcTime(searchModel.EndDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync()).AddDays(1);

            var orderStatusIds = new List<int>();
            orderStatusIds.Add((int)CustomOrderStatus.Pending);
            orderStatusIds.Add((int)CustomOrderStatus.Pick);
            orderStatusIds.Add((int)CustomOrderStatus.Pack);
            orderStatusIds.Add((int)CustomOrderStatus.NewBackorder);
            orderStatusIds.Add((int)CustomOrderStatus.Backorder);

            //get orders
            var orders = await _orderService.SearchOrdersAsync(customerId: searchModel.CustomerId,
                paymentMethodSystemName: searchModel.PaymentMethodSystemName,
                createdFromUtc: startDateValue,
                createdToUtc: endDateValue,
                psIds: paymentStatusIds,
                osIds: orderStatusIds,
                pageIndex: searchModel.Page - 1, pageSize: searchModel.PageSize);

            //prepare list model
            var model = await new ReceiptListModel().PrepareToGridAsync(searchModel, orders, () =>
            {
                //fill in model values from the entity
                var list = orders.SelectAwait(async order =>
                {
                    var billingAddress = await _addressService.GetAddressByIdAsync(order.BillingAddressId);

                    //fill in model values from the entity
                    var receiptModel = new ReceiptModel
                    {
                        Id = order.Id,
                        PaymentStatusId = order.PaymentStatusId,
                        OrderStatusId = order.OrderStatusId,
                        CustomerEmail = billingAddress.Email,
                        CustomerFullName = $"{billingAddress.FirstName} {billingAddress.LastName}",
                        CustomerId = order.CustomerId,
                        CustomOrderNumber = order.CustomOrderNumber
                    };

                    //convert dates to the user time
                    receiptModel.CreatedOn = await _dateTimeHelper.ConvertToUserTimeAsync(order.CreatedOnUtc, DateTimeKind.Utc);

                    switch (order.OrderStatusId)
                    {
                        case (int)CustomOrderStatus.Quote:
                            receiptModel.OrderStatus = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.Quote);
                            break;
                        case (int)CustomOrderStatus.Pick:
                            receiptModel.OrderStatus = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.Pick);
                            break;
                        case (int)CustomOrderStatus.Pack:
                            receiptModel.OrderStatus = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.Pack);
                            break;
                        case (int)CustomOrderStatus.PendingPickup:
                            receiptModel.OrderStatus = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.PendingPickup);
                            break;
                        case (int)CustomOrderStatus.PendingDispatch:
                            receiptModel.OrderStatus = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.PendingDispatch);
                            break;
                        case (int)CustomOrderStatus.Dispatch:
                            receiptModel.OrderStatus = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.Dispatch);
                            break;
                        case (int)CustomOrderStatus.OnHold:
                            receiptModel.OrderStatus = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.OnHold);
                            break;
                        case (int)CustomOrderStatus.NewBackorder:
                            receiptModel.OrderStatus = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.NewBackorder);
                            break;
                        case (int)CustomOrderStatus.Backorder:
                            receiptModel.OrderStatus = await _localizationService.GetLocalizedEnumAsync(CustomOrderStatus.Backorder);
                            break;
                        default:
                            receiptModel.OrderStatus = await _localizationService.GetLocalizedEnumAsync(order.OrderStatus);
                            break;
                    }

                    //fill in additional values (not existing in the entity)
                    receiptModel.PaymentStatus = await _localizationService.GetLocalizedEnumAsync(order.PaymentStatus);

                    receiptModel.OrderTotal = await _priceFormatter.FormatPriceAsync(order.OrderTotal, true, false);

                    var accountTransactions = _accountService.GetAllOrderTransactions(order.Id);
                    if (accountTransactions != null && accountTransactions.Count > 0)
                        receiptModel.InvoiceDue = (await _dateTimeHelper.ConvertToUserTimeAsync(accountTransactions.FirstOrDefault().Date, DateTimeKind.Utc)).AddDays(searchModel.PaymentTermsDays);
                    else
                        receiptModel.InvoiceDue = receiptModel.CreatedOn;

                    if (searchModel.DueNow)
                    {
                        if (receiptModel.InvoiceDue < DateTime.UtcNow)
                            return receiptModel;
                        else
                            return null;

                    }

                    return receiptModel;

                }).Where(item => item is not null);

                return list;

            });

            return model;
        }

        #endregion

    }
}