using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Core.Domain.Shipping;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Tax;
using Nop.Data;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Services.Security;
using Nop.Services.Shipping.Pickup;
using Nop.Services.Tax;

using Nop.Plugin.Apollo.Integrator.Domain;
using Nop.Plugin.Apollo.Manager.Domain.Accounts;
using Nop.Plugin.Apollo.Manager.Domain.Orders;
using Nop.Plugin.Apollo.Manager.Models.Accounts;
using Nop.Plugin.Apollo.Manager.Settings;
using static LinqToDB.Reflection.Methods.LinqToDB.Insert;
using DocumentFormat.OpenXml.EMMA;
using System.Reflection.PortableExecutable;

namespace Nop.Plugin.Apollo.Manager.Services
{
    /// <summary>
    /// Shipping service
    /// </summary>
    public partial class AccountService : IAccountService
    {

        #region Fields

        private readonly IWorkContext _workContext;
        private readonly IStaticCacheManager _staticCacheManager;
        private readonly IAddressService _addressService;
        private readonly ICheckoutAttributeParser _checkoutAttributeParser;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly ILocalizationService _localizationService;
        private readonly ILogger _logger;
        private readonly IPickupPluginManager _pickupPluginManager;
        private readonly IPriceCalculationService _priceCalculationService;
        private readonly IProductAttributeParser _productAttributeParser;
        private readonly IProductService _productService;
        private readonly IStoreContext _storeContext;
        private readonly ShippingSettings _shippingSettings;
        private readonly ShoppingCartSettings _shoppingCartSettings;
        private readonly IEntityGroupService _entityGroupService;
        private readonly IRepository<Account> _accountRepository;
        private readonly IRepository<Transaction> _transactionRepository;
        private readonly IRepository<EntityGroup> _entityGroupRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IOrderService _orderService;
        private readonly ApolloManagerSettings _apolloManagerSettings;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly TaxSettings _taxSettings;
        private readonly IOrderTotalCalculationService _orderTotalCalculationService;
        private readonly ICurrencyService _currencyService;
        private readonly IPaymentService _paymentService;
        private readonly ITaxService _taxService;
        private readonly IGiftCardService _giftCardService;
        private readonly RewardPointsSettings _rewardPointsSettings;
        private readonly ICustomerService _customerService;
        private readonly IPermissionService _permissionService;
        private readonly IApolloManagerService _apolloManagerService;
        private readonly IPaymentTermsService _paymentTermsService;

        SystemHelper _systemHelper = new SystemHelper();

        #endregion

        #region Ctor

        public AccountService(IWorkContext workContext,
            IStaticCacheManager staticCacheManager,
            IAddressService addressService,
            ICheckoutAttributeParser checkoutAttributeParser,
            IGenericAttributeService genericAttributeService,
            ILocalizationService localizationService,
            ILogger logger,
            IPickupPluginManager pickupPluginManager,
            IPriceCalculationService priceCalculationService,
            IProductAttributeParser productAttributeParser,
            IProductService productService,
            IStoreContext storeContext,
            ShippingSettings shippingSettings,
            ShoppingCartSettings shoppingCartSettings,
            IEntityGroupService entityGroupService,
            IRepository<Account> accountRepository,
            IRepository<Transaction> transactionRepository,
            IRepository<EntityGroup> entityGroupRepository,
            IRepository<Order> orderRepository,
            IOrderService orderService,
            ApolloManagerSettings apolloManagerSettings,
            IShoppingCartService shoppingCartService,
            TaxSettings taxSettings,
            IOrderTotalCalculationService orderTotalCalculationService,
            ICurrencyService currencyService,
            IPaymentService paymentService,
            ITaxService taxService,
            IGiftCardService giftCardService,
            RewardPointsSettings rewardPointsSettings,
            ICustomerService customerService,
            IPermissionService permissionService,
            IApolloManagerService apolloManagerService,
            IPaymentTermsService paymentTermsService)
        {
            _workContext = workContext;
            _staticCacheManager = staticCacheManager;
            _addressService = addressService;
            _checkoutAttributeParser = checkoutAttributeParser;
            _genericAttributeService = genericAttributeService;
            _localizationService = localizationService;
            _logger = logger;
            _pickupPluginManager = pickupPluginManager;
            _priceCalculationService = priceCalculationService;
            _productAttributeParser = productAttributeParser;
            _productService = productService;
            _storeContext = storeContext;
            _shippingSettings = shippingSettings;
            _shoppingCartSettings = shoppingCartSettings;
            _entityGroupService = entityGroupService;
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
            _entityGroupRepository = entityGroupRepository;
            _orderRepository = orderRepository;
            _orderService = orderService;
            _apolloManagerSettings = apolloManagerSettings;
            _shoppingCartService = shoppingCartService;
            _taxSettings = taxSettings; 
            _orderTotalCalculationService = orderTotalCalculationService;
            _currencyService = currencyService;
            _paymentService = paymentService;
            _taxService = taxService;
            _giftCardService = giftCardService;
            _rewardPointsSettings = rewardPointsSettings;
            _customerService = customerService;
            _permissionService = permissionService;
            _apolloManagerService = apolloManagerService;
            _paymentTermsService = paymentTermsService;
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Approve an Order
        /// </summary>
        /// <param name="orderId">Order identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns>
        public virtual async Task ApproveOrder(int orderId)
        {
            var query = from t in _transactionRepository.Table
                        where t.OrderId == orderId &&
                               t.AccountId == 0 &&
                               t.TransactionTypeId == 0 &&
                               t.Deleted == true
                        orderby t.Date
                        select t;

            var transaction = query.FirstOrDefault();
            if (transaction != null)
            {
                transaction.Reconciled = true;
                transaction.Date = DateTime.UtcNow;
                await _transactionRepository.UpdateAsync(transaction);
            }
            else
            {

                transaction = new Transaction
                {
                    Description = "Order Approval",
                    Amount = 0,
                    AccountId = 0,
                    OrderId = orderId,
                    TransactionTypeId = 0,
                    Date = DateTime.UtcNow,
                    Reconciled = true,
                    Deleted = true
                };

                await _transactionRepository.InsertAsync(transaction);
            }
        }

        /// <summary>
        /// UnApprove an Order
        /// </summary>
        /// <param name="orderId">Order identifier</param>
        /// <param name="amount">The account value</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns>
        public virtual async Task UnApproveOrder(int orderId)
        {
            var query = from t in _transactionRepository.Table
                        where t.OrderId == orderId &&
                               t.AccountId == 0 &&
                               t.TransactionTypeId == 0 &&
                               t.Deleted == true
                        orderby t.Date
                        select t;

            var transaction = query.FirstOrDefault();
            if (transaction != null)
            {
                transaction.Reconciled = false; 
                await _transactionRepository.UpdateAsync(transaction);
            }
        }

        /// <summary>
        /// Check if order is approved
        /// </summary>
        /// <param name="orderId">Order identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if order is approved
        /// </returns>
        public virtual bool IsOrderApproved(int orderId)
        {
            var query = from t in _transactionRepository.Table
                        where  t.OrderId == orderId &&
                               t.AccountId == 0 &&
                               t.TransactionTypeId == 0 &&
                               t.Reconciled == true &&
                               t.Deleted == true
                        orderby t.Date
                        select t;

            var transaction = query.FirstOrDefault();
            if (transaction != null)
                return true;
            else
                return false;
        }

        /// <summary>
        /// Gate the date if Approved
        /// </summary>
        /// <param name="orderId">Order identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the date if order is approved otherwise null
        /// </returns>
        public DateTime? GetDateApproved(int orderId)
        {
            var query = from t in _transactionRepository.Table
                        where t.OrderId == orderId &&
                               t.AccountId == 0 &&
                               t.TransactionTypeId == 0 &&
                               t.Reconciled == true &&
                               t.Deleted == true
                        orderby t.Date
                        select t;

            var transaction = query.FirstOrDefault();
            if (transaction != null)
                return transaction.Date;
            else
                return null;
        }

        /// <summary>
        /// Gate the date if Approved
        /// </summary>
        /// <param name="orderId">Order identifier</param>
        /// <param name="customer">Customer</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the date if order is approved otherwise null
        /// </returns>
        public async Task<DateTime?> GetInvoiceDueDate(int orderId, Customer customer)
        {
            var dueDate = DateTime.UtcNow;
            var paymentTermsId = await _genericAttributeService.GetAttributeAsync<int>(customer, ApolloManagerDefaults.PaymentTerms);
            var paymentTerms = await _paymentTermsService.GetPaymentTermsByIdAsync(paymentTermsId);
            if (paymentTerms != null)
            {
                var approvedDate = GetDateApproved(orderId);
                if (approvedDate.HasValue)
                {
                    dueDate = approvedDate.Value.AddDays(paymentTerms.Period);
                    return dueDate;
                }
            }

            return null;
        }

        /// <summary>
        /// Prepare the order totals model
        /// </summary>
        /// <param name="cart">List of the shopping cart item</param>
        /// <param name="isEditable">Whether model is editable</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the order totals model
        /// </returns>
        public virtual async Task<OrderTotalsModel> PrepareOrderTotalsModelAsync(IList<ShoppingCartItem> cart, bool isEditable)
        {
            var model = new OrderTotalsModel
            {
                IsEditable = isEditable
            };

            if (cart.Any())
            {
                //subtotal
                var subTotalIncludingTax = await _workContext.GetTaxDisplayTypeAsync() == TaxDisplayType.IncludingTax && !_taxSettings.ForceTaxExclusionFromOrderSubtotal;
                var (orderSubTotalDiscountAmountBase, _, subTotalWithoutDiscountBase, _, _) = await _orderTotalCalculationService.GetShoppingCartSubTotalAsync(cart, subTotalIncludingTax);
                var subtotalBase = subTotalWithoutDiscountBase;
                var currentCurrency = await _workContext.GetWorkingCurrencyAsync();
                var subtotal = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(subtotalBase, currentCurrency);
                var currentLanguage = await _workContext.GetWorkingLanguageAsync();
                model.SubTotal = subtotal;

                if (orderSubTotalDiscountAmountBase > decimal.Zero)
                {
                    var orderSubTotalDiscountAmount = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(orderSubTotalDiscountAmountBase, currentCurrency);
                    model.SubTotalDiscount = -orderSubTotalDiscountAmount;
                }

                //shipping info
                model.RequiresShipping = await _shoppingCartService.ShoppingCartRequiresShippingAsync(cart);
                var customer = await _workContext.GetCurrentCustomerAsync();
                var store = await _storeContext.GetCurrentStoreAsync();
                if (model.RequiresShipping)
                {
                    var shoppingCartShippingBase = await _orderTotalCalculationService.GetShoppingCartShippingTotalAsync(cart);
                    if (shoppingCartShippingBase.HasValue)
                    {
                        var shoppingCartShipping = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(shoppingCartShippingBase.Value, currentCurrency);
                        model.Shipping = shoppingCartShipping;

                        //selected shipping method
                        var shippingOption = await _genericAttributeService.GetAttributeAsync<ShippingOption>(customer,
                            NopCustomerDefaults.SelectedShippingOptionAttribute, store.Id);
                        if (shippingOption != null)
                            model.SelectedShippingMethod = shippingOption.Name;
                    }
                }
                else
                {
                    model.HideShippingTotal = _shippingSettings.HideShippingTotal;
                }

                //payment method fee
                var paymentMethodSystemName = await _genericAttributeService.GetAttributeAsync<string>(customer, NopCustomerDefaults.SelectedPaymentMethodAttribute, store.Id);
                var paymentMethodAdditionalFee = await _paymentService.GetAdditionalHandlingFeeAsync(cart, paymentMethodSystemName);
                var (paymentMethodAdditionalFeeWithTaxBase, _) = await _taxService.GetPaymentMethodAdditionalFeeAsync(paymentMethodAdditionalFee, customer);
                if (paymentMethodAdditionalFeeWithTaxBase > decimal.Zero)
                {
                    var paymentMethodAdditionalFeeWithTax = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(paymentMethodAdditionalFeeWithTaxBase, currentCurrency);
                    model.PaymentMethodAdditionalFee = paymentMethodAdditionalFeeWithTax;
                }

                //tax
                bool displayTax;
                bool displayTaxRates;
                if (_taxSettings.HideTaxInOrderSummary && await _workContext.GetTaxDisplayTypeAsync() == TaxDisplayType.IncludingTax)
                {
                    displayTax = false;
                    displayTaxRates = false;
                }
                else
                {
                    var (shoppingCartTaxBase, taxRates) = await _orderTotalCalculationService.GetTaxTotalAsync(cart);
                    var shoppingCartTax = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(shoppingCartTaxBase, currentCurrency);

                    if (shoppingCartTaxBase == 0 && _taxSettings.HideZeroTax)
                    {
                        displayTax = false;
                        displayTaxRates = false;
                    }
                    else
                    {
                        displayTaxRates = _taxSettings.DisplayTaxRates && taxRates.Any();
                        displayTax = !displayTaxRates;

                        model.Tax = shoppingCartTax;
                        foreach (var tr in taxRates)
                        {
                            model.TaxRates.Add(new OrderTotalsModel.TaxRate
                            {
                                Rate = tr.Key,
                                Value = tr.Value,
                            });
                        }
                    }
                }

                model.DisplayTaxRates = displayTaxRates;
                model.DisplayTax = displayTax;

                //total
                var (shoppingCartTotalBase, orderTotalDiscountAmountBase, _, appliedGiftCards, redeemedRewardPoints, redeemedRewardPointsAmount) = await _orderTotalCalculationService.GetShoppingCartTotalAsync(cart);
                if (shoppingCartTotalBase.HasValue)
                {
                    var shoppingCartTotal = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(shoppingCartTotalBase.Value, currentCurrency);
                    model.OrderTotal = shoppingCartTotal;
                }

                //discount
                if (orderTotalDiscountAmountBase > decimal.Zero)
                {
                    var orderTotalDiscountAmount = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(orderTotalDiscountAmountBase, currentCurrency);
                    model.OrderTotalDiscount = -orderTotalDiscountAmount;
                }

                //gift cards
                if (appliedGiftCards != null && appliedGiftCards.Any())
                {
                    foreach (var appliedGiftCard in appliedGiftCards)
                    {
                        var gcModel = new OrderTotalsModel.GiftCard
                        {
                            Id = appliedGiftCard.GiftCard.Id,
                            CouponCode = appliedGiftCard.GiftCard.GiftCardCouponCode,
                        };
                        var amountCanBeUsed = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(appliedGiftCard.AmountCanBeUsed, currentCurrency);
                        gcModel.Amount = -amountCanBeUsed;

                        var remainingAmountBase = await _giftCardService.GetGiftCardRemainingAmountAsync(appliedGiftCard.GiftCard) - appliedGiftCard.AmountCanBeUsed;
                        var remainingAmount = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(remainingAmountBase, currentCurrency);
                        gcModel.Remaining = remainingAmount;

                        model.GiftCards.Add(gcModel);
                    }
                }

                //reward points to be spent (redeemed)
                if (redeemedRewardPointsAmount > decimal.Zero)
                {
                    var redeemedRewardPointsAmountInCustomerCurrency = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(redeemedRewardPointsAmount, currentCurrency);
                    model.RedeemedRewardPoints = redeemedRewardPoints;
                    model.RedeemedRewardPointsAmount = -redeemedRewardPointsAmountInCustomerCurrency;
                }

                //reward points to be earned
                if (_rewardPointsSettings.Enabled && _rewardPointsSettings.DisplayHowMuchWillBeEarned && shoppingCartTotalBase.HasValue)
                {
                    //get shipping total
                    var shippingBaseInclTax = !model.RequiresShipping ? 0 : (await _orderTotalCalculationService.GetShoppingCartShippingTotalAsync(cart, true)).shippingTotal ?? 0;

                    //get total for reward points
                    var totalForRewardPoints = _orderTotalCalculationService
                        .CalculateApplicableOrderTotalForRewardPoints(shippingBaseInclTax, shoppingCartTotalBase.Value);
                    if (totalForRewardPoints > decimal.Zero)
                        model.WillEarnRewardPoints = await _orderTotalCalculationService.CalculateRewardPointsAsync(customer, totalForRewardPoints);
                }
            }

            return model;
        }

        /// <summary>
        /// Get the next available credit Id
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the order totals model
        /// </returns>
        public virtual async Task<int> GetCreditId()
        {
            int id = 0;
            var customer = await _apolloManagerService.GetOrCreateSystemManagerAsync();
            if (customer != null)
            {
                id = await _genericAttributeService.GetAttributeAsync<int>(customer, ApolloManagerDefaults.SystemCreditIdentifier, 0, 0);
                id += 1;
                await _genericAttributeService.SaveAttributeAsync<int>(customer, ApolloManagerDefaults.SystemCreditIdentifier, id);
            }

            return id;
        }

        /// <summary>
        /// Get the company payment terms
        /// </summary>
        /// <param name="customer">Customer</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the payment terms name and days
        /// </returns>
        public virtual async Task<(string PaymentTerms, int PaymentDays)> GetPaymentTermsForCustomer(Customer customer)
        {
            string paymentTermsName = "No Payment Terms";
            int paymentTermsDays = 0;
            var paymentTermsId = await _genericAttributeService.GetAttributeAsync<int>(customer, ApolloManagerDefaults.PaymentTerms);
            var paymentTerms = await _paymentTermsService.GetPaymentTermsByIdAsync(paymentTermsId);
            if (paymentTerms != null)
            {
                paymentTermsName = paymentTerms.Name;
                paymentTermsDays = paymentTerms.Period;
            }

            return (paymentTermsName, paymentTermsDays);    
        }

#endregion

        #region Methods

        #region Accounts

        /// <summary>
        /// Gets a account
        /// </summary>
        /// <param name="accountId">The account identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public async Task<Account> GetAccountByIdAsync(int accountId)
        {
            return await _accountRepository.GetByIdAsync(accountId, cache => default);
        }


        /// <summary>
        /// Gets a account by name
        /// </summary>
        /// <param name="accountId">The account identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public virtual async Task<Account> GetAccountByNameAsync(string name)
        {
            if (string.IsNullOrEmpty(name))
                return null;
            else
                return (await GetAllAccountsAsync(true)).Where(c => c.Name.ToLower() == name.ToLower()).FirstOrDefault();
        }

        /// <summary>
        /// Create a credit account by name
        /// </summary>
        /// <param name="name">The account name</param>
        /// <param name="amount">The account value</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public virtual async Task<Account> UpdateCreditAccountAsync(int customerId, decimal amount)
        {
            var account = await GetDefaultCreditAccountAsync(customerId, true, false);
            if (account != null)
            {
                account.Limit = amount;
                await _accountRepository.UpdateAsync(account);
                return account;
            }

            return null;
        }

        /// <summary>
        /// Add credit to an account by name
        /// </summary>
        /// <param name="name">The account name</param>
        /// <param name="amount">The account value</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public virtual async Task<Account> AddCreditToAccountAsync(int customerId, decimal amount)
        {
            var account = await GetDefaultCreditAccountAsync(customerId, true, false);
            if (account != null)
            {
                var transaction = new Transaction //ToDo - Create Order for Payment - Set OrderId
                {
                    Description = "Company Add Credit",
                    Amount = amount,
                    AccountId = account.Id,
                    TransactionTypeId = (int)TransactionTypes.Credit,
                    PaymentId = await GetCreditId(),
                    Date = DateTime.UtcNow,
                    Reconciled = false,
                    Deleted = false
                };

                await _transactionRepository.InsertAsync(transaction);

                var customer = await _apolloManagerService.GetOrCreateSystemManagerAsync();
                if (customer != null)
                {
                    account = await GetDefaultCreditAccountAsync(customer.Id, true); // 1-1000

                    transaction = new Transaction
                    {
                        Description = "Company Add Credit",
                        Amount = -amount,
                        AccountId = account.Id,
                        TransactionTypeId = (int)TransactionTypes.Debit,
                        PaymentId = await GetCreditId(),
                        Date = DateTime.UtcNow,
                        Reconciled = false,
                        Deleted = false
                    };

                    await _transactionRepository.InsertAsync(transaction);

                }

                return account;
            }

            return null;
        }

        /// <summary>
        /// Get credit account balance
        /// </summary>
        /// <param name="name">The account name</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public virtual async Task<decimal> GetCreditAccountBalanceAsync(int customerId)
        {
            decimal balance = Decimal.Zero;

            var account = await GetDefaultCreditAccountAsync(customerId, false, false);
            if (account != null)
            {
                balance = account.Limit;
                var transactions = GetAllTransactionsNotRecociledAsync(account);
                foreach(var transaction in transactions)
                    balance += transaction.Amount;
            }

            return balance;
        }

        /// <summary>
        /// Allow credit purchase
        /// </summary>
        /// <param name="name">The account name</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true for approved or false if not approved
        /// </returns>
        public virtual async Task<bool> AllowCreditPurchase()
        {
            decimal balance = 0;

            var store = await _storeContext.GetCurrentStoreAsync();
            var customer = await _workContext.GetCurrentCustomerAsync();

            if (_apolloManagerSettings.AllowCreditOrders)
            {
                var cart = await _shoppingCartService.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, store.Id);
                if (cart.Count() > 0)
                {
                    var orderTotalsModel = await PrepareOrderTotalsModelAsync(cart, false);

                    var companyCustomer = await _customerService.GetCustomerByIdAsync(customer.Id);
                    int companyCustomerId = await _entityGroupService.GetActiveCompanyScopeAsync(companyCustomer);

                    var account = await GetCreditAccountAsync(companyCustomerId);
                    if (account != null)
                    {
                        balance = account.Limit;
                        var transactions = GetAllTransactionsNotRecociledAsync(account);
                        foreach (var transaction in transactions)
                            balance += transaction.Amount;

                        if (balance > orderTotalsModel.OrderTotal)
                            return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Get company credit account
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public virtual async Task<Account> GetCreditAccountAsync(int customerId, bool create = false)
        {
            int vendorId = await _entityGroupService.GetActiveVendorScopeAsync();

            var query = from entity in _accountRepository.Table
                        join eg in _entityGroupRepository.Table on entity.Id equals eg.EntityId
                        where entity.Name == "Credit Account" &&
                              (vendorId == 0 || eg.VendorId == vendorId) &&
                              (customerId == 0 || eg.CustomerId == customerId) &&
                              eg.KeyGroup == "Account"
                        orderby entity.Name
                        select entity;

            return query.FirstOrDefault();
        }

        /// <summary>
        /// Get system default credit account
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public virtual async Task<Account> GetDefaultCreditAccountAsync(int customerId, bool create = false, bool useSystem = true)
        {
            int vendorId = await _entityGroupService.GetActiveVendorScopeAsync();

            if (!create && useSystem)
            {
                var customer = await _apolloManagerService.GetOrCreateSystemManagerAsync();
                if (customer != null)
                    customerId = customer.Id;
            }

            var query = from entity in _accountRepository.Table
                        join eg in _entityGroupRepository.Table on entity.Id equals eg.EntityId
                        where entity.Name == "Credit Account" &&
                              (vendorId == 0 || eg.VendorId == vendorId) &&
                              (customerId == 0 || eg.CustomerId == customerId) &&
                              eg.KeyGroup == "Account"
                        orderby entity.Name
                        select entity;

            if (query.FirstOrDefault() == null && !useSystem)
            {

            }

            if (query.FirstOrDefault() == null && create)
            {
                string name = "Credit Account";
                string description = "System Default Credit Account";
                string accountNumber = _apolloManagerSettings.DefaultCreditAccountNumber;

                if (!useSystem)
                {
                    name = "Credit Account";
                    accountNumber = string.Format("{0}-{1:00000}", _apolloManagerSettings.DefaultCreditAccountNumber, customerId.ToString());
                    description = "Company Credit Account";
                }

                var account = new Account
                {
                    Name = name,
                    Description = description,
                    Active = true,
                    InitialBalance = 0,
                    OpeningBalance = 0,
                    Limit = 0,
                    AccountNumber = accountNumber,
                    ReconciliationDate = DateTime.UtcNow,
                    AccountTypeId = (int)AccountTypes.Asset
                };

                await InsertAccountAsync(account, false, customerId);

                return account;

            }

            return query.FirstOrDefault();

        }

        /// <summary>
        /// Get system trade debtors account
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public virtual async Task<Account> GetTradeDebtorsAccountAsync(bool create = false)
        {
            int vendorId = await _entityGroupService.GetActiveVendorScopeAsync();
            int storeId = await _entityGroupService.GetActiveStoreScopeConfiguration();

            var query = from entity in _accountRepository.Table
                        join eg in _entityGroupRepository.Table on entity.Id equals eg.EntityId
                        where entity.AccountNumber == _apolloManagerSettings.TradeDebtorsAccountNumber &&
                              (storeId == 0 || eg.StoreId == storeId) &&
                              eg.KeyGroup == "Account"
                        orderby entity.Name
                        select entity;

            if (query.FirstOrDefault() == null && create)
            {
                var account = new Account
                {
                    Name = "Trade Debtors",
                    Description = "System Trade Debtors Account",
                    Active = true,
                    InitialBalance = 0,
                    OpeningBalance = 0,
                    Limit = 0,
                    AccountNumber = _apolloManagerSettings.TradeDebtorsAccountNumber,
                    ReconciliationDate = DateTime.UtcNow,
                    AccountTypeId = (int)AccountTypes.Asset
                };

                await InsertAccountAsync(account, true);

                return account;

            }

            return query.FirstOrDefault();

        }

        /// <summary>
        /// Get company trade creditors account
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public virtual async Task<Account> GetTradeCreditorsAccountAsync(bool create = false)
        {
            int storeId = await _entityGroupService.GetActiveStoreScopeConfiguration();

            var query = from entity in _accountRepository.Table
                        join eg in _entityGroupRepository.Table on entity.Id equals eg.EntityId
                        where entity.AccountNumber == _apolloManagerSettings.TradeCreditorsAccountNumber &&
                              (storeId == 0 || eg.StoreId == storeId) &&
                              eg.KeyGroup == "Account"
                        orderby entity.Name
                        select entity;

            if (query.FirstOrDefault() == null && create)
            {
                var account = new Account
                {
                    Name = "Trade Creditors",
                    Description = "System Trade Creditors Account",
                    Active = true,
                    InitialBalance = 0,
                    OpeningBalance = 0,
                    Limit = 0,
                    AccountNumber = _apolloManagerSettings.TradeCreditorsAccountNumber,
                    ReconciliationDate = DateTime.UtcNow,
                    AccountTypeId = (int)AccountTypes.Liability
                };

                await InsertAccountAsync(account, true);

                return account;

            }

            return query.FirstOrDefault();

        }

        /// <summary>
        /// Get system default sales account
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public virtual async Task<Account> GetDefaultSalesAccountAsync(bool create = false)
        {
            int storeId = await _entityGroupService.GetActiveStoreScopeConfiguration();

            var query = from entity in _accountRepository.Table
                        join eg in _entityGroupRepository.Table on entity.Id equals eg.EntityId
                        where entity.AccountNumber == _apolloManagerSettings.DefaultSalesAccountNumber &&
                              (storeId == 0 || eg.StoreId == storeId) &&
                              eg.KeyGroup == "Account"
                        orderby entity.Name
                        select entity;

            if (query.FirstOrDefault() == null && create)
            {
                var account = new Account
                {
                    Name = "Sales Account",
                    Description = "System Default Sales Account",
                    Active = true,
                    InitialBalance = 0,
                    OpeningBalance = 0,
                    Limit = 0,
                    AccountNumber = _apolloManagerSettings.DefaultSalesAccountNumber,
                    ReconciliationDate = DateTime.UtcNow,
                    AccountTypeId = (int)AccountTypes.Liability
                };

                await InsertAccountAsync(account, true);

                return account;

            }

            return query.FirstOrDefault();

        }

        /// <summary>
        /// Get company trade creditors account
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public virtual async Task<Account> GetDefaultExpencesAccountAsync(bool create = false)
        {
            int storeId = await _entityGroupService.GetActiveStoreScopeConfiguration();

            var query = from entity in _accountRepository.Table
                        join eg in _entityGroupRepository.Table on entity.Id equals eg.EntityId
                        where entity.AccountNumber == _apolloManagerSettings.DefaultExpencesAccountNumber &&
                              (storeId == 0 || eg.StoreId == storeId) &&
                              eg.KeyGroup == "Account"
                        orderby entity.Name
                        select entity;

            if (query.FirstOrDefault() == null && create)
            {
                var account = new Account
                {
                    Name = "Expense Account",
                    Description = "Company Default Expense Account",
                    Active = true,
                    InitialBalance = 0,
                    OpeningBalance = 0,
                    Limit = 0,
                    AccountNumber = _apolloManagerSettings.DefaultExpencesAccountNumber,
                    ReconciliationDate = DateTime.UtcNow,
                    AccountTypeId = (int)AccountTypes.Liability
                };

                await InsertAccountAsync(account, true);

                return account;

            }

            return query.FirstOrDefault();

        }

        /// <summary>
        /// Gets all accounts
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of accounts
        /// </returns>
        public virtual async Task<IList<Account>> GetAllAccountsAsync(bool showHidden = false, bool showDeleted = false)
        {
            int vendorId = await _entityGroupService.GetActiveVendorScopeAsync();
            int customerId = await _entityGroupService.GetActiveCustomerScopeAsync();

            var cacheKey = _staticCacheManager.PrepareKeyForShortTermCache(ApolloManagerDefaults.AccountsByAllKey, customerId, vendorId);

            var query = await _accountRepository.GetAllAsync(query =>
            {
                return from entity in _accountRepository.Table
                       where showDeleted == entity.Deleted
                       orderby entity.Name
                       select entity;
            }, cache => cacheKey);

            if (vendorId != 0 || customerId != 0)
                query = (from entity in query
                         join eg in _entityGroupRepository.Table on entity.Id equals eg.EntityId
                         where (vendorId == 0 || eg.VendorId == vendorId) &&
                               (customerId == 0 || eg.CustomerId == customerId) &&
                               (showHidden == false || showHidden == entity.Deleted) &&
                               eg.KeyGroup == "Account"
                         orderby entity.Name
                         select entity).ToList();

            if (!showHidden)
                query = query.Where(a => a.Active).ToList();

            return query;

        }

        /// <summary>
        /// Gets all accounts
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the paged list of accounts
        /// </returns>
        public virtual async Task<IList<Account>> GetAllAccountsAsync(AccountSearchModel searchModel)
        {
            int vendorId = await _entityGroupService.GetActiveVendorScopeAsync();
            int customerId = await _entityGroupService.GetActiveCustomerScopeAsync();

            var cacheKey = _staticCacheManager.PrepareKeyForShortTermCache(ApolloManagerDefaults.AccountsByAllKey, customerId, vendorId);

            var query = await _accountRepository.GetAllAsync(query =>
            {
                return from entity in _accountRepository.Table
                       where searchModel.Deleted == entity.Deleted 
                       orderby entity.Name
                       select entity;
            }, cache => cacheKey);

            if (vendorId != 0 || customerId != 0)
                query = (from entity in query
                         join eg in _entityGroupRepository.Table on entity.Id equals eg.EntityId
                         where (vendorId == 0 || eg.VendorId == vendorId) &&
                               (customerId == 0 || eg.CustomerId == customerId) &&
                               eg.KeyGroup == "Account" &&
                               (searchModel.Deleted == true || entity.Deleted != true)
                         orderby entity.Name
                         select entity).ToList();

            if (searchModel.Active)
                query = query.Where(entity => entity.Active).ToList();

            if (!string.IsNullOrEmpty(searchModel.SearchName))
                query = query.Where(entity => entity.Name.ToLower().Contains(searchModel.SearchName.ToLower())).ToList();

            return query.ToList();
        }

        /// <summary>
        /// Inserts a account
        /// </summary>
        /// <param name="account">Account</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public virtual async Task InsertAccountAsync(Account account, bool useSystem = false, int customerId = 0)
        {
            await _accountRepository.InsertAsync(account);

            await _staticCacheManager.RemoveByPrefixAsync(ApolloManagerDefaults.AccountsByPatternKey);

            //Update entity groups
            if (useSystem)
            {
                var customer = await _apolloManagerService.GetOrCreateSystemManagerAsync();
                if (customer != null)
                    await _entityGroupService.CreateOrUpdateEntityGroupingAsync<Account>(account, customer.Id);
            }
            else if (customerId != 0)
                await _entityGroupService.CreateOrUpdateEntityGroupingAsync<Account>(account, customerId);
            else
                await _entityGroupService.CreateOrUpdateEntityGroupingAsync<Account>(account);
        }

        /// <summary>
        /// Updates the account
        /// </summary>
        /// <param name="account">Account</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns>  
        public virtual async Task UpdateAccountAsync(Account account)
        {
            await _accountRepository.UpdateAsync(account);

            await _staticCacheManager.RemoveByPrefixAsync(ApolloManagerDefaults.AccountsByPatternKey);

            //Update entity groups
            await _entityGroupService.CreateOrUpdateEntityGroupingAsync<Account>(account);
        }

        /// <summary>
        /// Deletes a account
        /// </summary>
        /// <param name="account">The account</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public virtual async Task DeleteAccountAsync(Account account)
        {
            //Get customer scope
            int customerId = await _entityGroupService.GetActiveCustomerScopeAsync();

            //Get vendor scope
            int vendorId = await _entityGroupService.GetActiveVendorScopeAsync();

            //Update entity groups
            await _entityGroupService.DeleteEntityGroupMemberAsync<Account>(account, "Member", customerId, vendorId);

            await _staticCacheManager.RemoveByPrefixAsync(ApolloManagerDefaults.AccountsByPatternKey);

            var entityGroups = _entityGroupService.GetAllEntityGroups(_entityGroupService.GetEntityKeyGroup(account), account.Id, "Member", null);
            if (entityGroups.Count == 0)
                await _accountRepository.DeleteAsync(account);
        }

        #endregion

        #region Transactions

        /// <summary>
        /// Gets a transaction
        /// </summary>
        /// <param name="transactionId">The transaction identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the transaction
        /// </returns>
        public async Task<Transaction> GetTransactionByIdAsync(int transactionId)
        {
            return await _transactionRepository.GetByIdAsync(transactionId);
        }


        /// <summary>
        /// Gets all transactions for an order
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of transactions
        /// </returns>
        public virtual IList<Transaction> GetAllTransactionsAsync(bool showHidden = false)
        {
            var query = from t in _transactionRepository.Table
                        where (showHidden == false || showHidden == t.Deleted)
                        orderby t.Date 
                        select t;

            return query.ToList();

        }

        /// <summary>
        /// Gets all transactions for an account
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of transactions
        /// </returns>
        public virtual IList<Transaction> GetAllAccountTransactionsAsync(int accountId = 0, bool showHidden = false)
        {
            var query = from entity in _transactionRepository.Table
                        where (showHidden == true || entity.Deleted == false) &&
                               entity.AccountId == accountId
                        orderby entity.Date
                        select entity;

            return query.ToList();
        }

        /// <summary>
        /// Gets all transactions
        /// </summary>
        /// <returns>
        /// The result contains the list of transactions
        /// </returns>
        public virtual IList<Transaction> GetAllOrderTransactions(int orderId = 0, bool showHidden = false)
        {
            var query = from entity in _transactionRepository.Table
                        where (showHidden == true || entity.Deleted == false) &&
                               entity.OrderId == orderId                      
                        orderby entity.Date
                        select entity;

            return query.ToList();
        }

        /// <summary>
        /// Gets all transactions
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the paged list of transactions
        /// </returns>
        public async Task<IList<Transaction>> GetAllTransactionsAsync(TransactionSearchModel searchModel)
        {

            var supervisor = await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Supervisor);

            bool accountsFound = false;
            var accounts = await GetAllAccountsAsync();
            if (accounts.Count() != 0)
                accountsFound = true;

            var query = from entity in _transactionRepository.Table
                        orderby entity.Date
                        where ((supervisor && accountsFound && searchModel.AccountId == 0) || 
                                entity.AccountId == searchModel.AccountId) &&
                              (searchModel.SearchOrderId == 0 || entity.OrderId == searchModel.SearchOrderId) &&
                              (searchModel.ReconcileTypeId == 0 || 
                                (searchModel.ReconcileTypeId == 10 && entity.Reconciled == false) ||
                                (searchModel.ReconcileTypeId == 20 && entity.Reconciled == true)) &&
                              (searchModel.TransactionTypeId == 0 || entity.TransactionTypeId == searchModel.TransactionTypeId) &&
                                entity.Date < searchModel.SearchTransactionDate &&
                              ((searchModel.SearchMin == Decimal.Zero && searchModel.SearchMax == Decimal.Zero) || 
                                (entity.Amount >= searchModel.SearchMin && entity.Amount <= searchModel.SearchMax)) &&
                              (searchModel.Deleted == true || entity.Deleted != true)
                        select entity;

            return query.ToList();
        }

        /// <summary>
        /// Gets all transactions
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the paged list of transactions
        /// </returns>
        public IList<Transaction> GetAllTransactionsNotRecociledAsync(Account account)
        {
            if (account == null)
                return null;
            else
            {
                var query = from t in _transactionRepository.Table
                orderby t.Date
                            where t.AccountId == account.Id &&
                                  !t.Reconciled &&
                                  t.Date >= account.ReconciliationDate &&
                                  !t.Deleted
                            select t;

                return query.ToList();
            }
        }

        /// <summary>
        /// Gets the total of all unreconcilled transactions
        /// </summary>
        /// <returns>
        /// decimal total
        /// </returns>
        public Decimal GetTotalTransactionsNotRecociledAsync(int accountId = 0)
        {

            decimal total = Decimal.Zero;

            var query = from t in _transactionRepository.Table
                        orderby t.Date
                        where t.AccountId == accountId &&
                              t.Reconciled == false &&
                              t.Deleted != true
                        select t;

            foreach (var t in query)
                total += t.Amount;

            return total;

        }

        /// <summary>
        /// Inserts a transaction
        /// </summary>
        /// <param name="transaction">Transaction</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public virtual async Task InsertTransactionAsync(Transaction transaction)
        {
            await _transactionRepository.InsertAsync(transaction);
        }

        /// <summary>
        /// Inserts a sale transaction
        /// </summary>
        /// <param name="transaction">Transaction</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public virtual async Task<List<Transaction>> InsertSaleTransactionAsync(Order order)
        {
            var date = DateTime.UtcNow;

            var transactions = new List<Transaction>();

            var account = await GetTradeDebtorsAccountAsync(true); // 1-2000
            if (account != null)
            {

                var debitTransaction = new Transaction
                {
                    Description = "Sale for Order " + order.CustomOrderNumber,
                    Amount = -order.OrderTotal,
                    AccountId = account.Id,
                    OrderId = order.Id,
                    TransactionTypeId = (int)TransactionTypes.Debit,
                    Date = date,
                    Reconciled = false,
                    Deleted = false             
                };

                await _transactionRepository.InsertAsync(debitTransaction);

                transactions.Add(debitTransaction);

                account = await GetDefaultSalesAccountAsync(true); // 4-1000
                if (account != null)
                {

                    var creditTransaction = new Transaction
                    {
                        Description = "Sale for Order " + order.CustomOrderNumber,
                        Amount = order.OrderTotal,
                        AccountId = account.Id,
                        OrderId = order.Id,
                        TransactionTypeId = (int)TransactionTypes.Credit,
                        Date = date,
                        Reconciled = false,
                        Deleted = false
                    };

                    await _transactionRepository.InsertAsync(creditTransaction);

                    transactions.Add(creditTransaction);

                    return transactions;
                }
            }

            return null;

        }

        /// <summary>
        /// Reverse a sale transaction
        /// </summary>
        /// <param name="transaction">Transaction</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of transactions updated
        /// </returns> 
        public virtual async Task<List<Transaction>> ReverseSaleTransactionAsync(Order order)
        {
            var date = DateTime.UtcNow;

            var transactions = GetAllOrderTransactions(order.Id);
            foreach(var t in transactions)
            {
                t.Deleted = true;
                t.Description = "Deleted for Reverse;" + t.Description;
                await UpdateTransactionAsync(t);
            }

            return transactions.ToList();
        }

        /// <summary>
        /// Inserts a credit transaction
        /// </summary>
        /// <param name="transaction">Transaction</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public virtual async Task<List<Transaction>> InsertCreditTransactionAsync(Order order)
        {
            var date = DateTime.UtcNow;

            int id = await GetCreditId();

            var transactions = new List<Transaction>();

            var account = new Account();

            if (order.PaymentMethodSystemName == ApolloManagerDefaults.SystemCreditPaymentMethod)
            {
                var creditBalance = await GetCreditAccountBalanceAsync(order.CustomerId);
                if (creditBalance > order.OrderTotal)
                    account = await GetDefaultCreditAccountAsync(order.CustomerId, true, false); // 1-1000-XXXX
            }
            
            if (account.Id == 0)
            {
                var customer = await _apolloManagerService.GetOrCreateSystemManagerAsync();
                if (customer != null)
                    account = await GetDefaultCreditAccountAsync(customer.Id, true); // 1-1000
            }

            if (account.Id != 0)
            {
                var debitTransaction = new Transaction
                {
                    Description = "Payment for Order " + order.Id.ToString() + ": " 
                        + order.PaymentMethodSystemName + "; Payment #" + id.ToString(),
                    Amount = -order.OrderTotal,
                    AccountId = account.Id,
                    OrderId = order.Id,
                    PaymentId = id,
                    TransactionTypeId = (int)TransactionTypes.Debit,
                    Date = date,
                    Reconciled = false,
                    Deleted = false
                };

                await _transactionRepository.InsertAsync(debitTransaction); // 1-2000

                transactions.Add(debitTransaction);

                account = await GetTradeDebtorsAccountAsync(true);
                if (account != null)
                {

                    var creditTransaction = new Transaction
                    {
                        Description = "Payment for Order " + order.Id.ToString() + ": "
                            + order.PaymentMethodSystemName + "; Payment #" + id.ToString(),
                        Amount = order.OrderTotal,
                        AccountId = account.Id,
                        OrderId = order.Id,
                        PaymentId = id,
                        TransactionTypeId = (int)TransactionTypes.Credit,
                        Date = date,
                        Reconciled = false,
                        Deleted = false
                    };

                    await _transactionRepository.InsertAsync(creditTransaction);

                    transactions.Add(creditTransaction);

                    return transactions;
                }
            }

            return null;

        }

        /// <summary>
        /// Reverse a credit transaction
        /// </summary>
        /// <param name="transaction">Transaction</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public virtual async Task<List<Transaction>> ReverseCreditTransactionAsync(Order order)
        {
            var date = DateTime.UtcNow;

            int id = await GetCreditId();

            var transactions = new List<Transaction>();

            var account = await GetDefaultCreditAccountAsync(order.CustomerId, true);
            if (account != null)
            {
                var debitTransaction = new Transaction
                {
                    Description = "Reverse: " + order.PaymentMethodSystemName + "; Credit #" + id.ToString(),
                    Amount = -order.OrderTotal,
                    AccountId = account.Id,
                    OrderId = order.Id,
                    PaymentId = id,
                    TransactionTypeId = (int)TransactionTypes.Debit,
                    Date = date,
                    Reconciled = false,
                    Deleted = false
                };

                await _transactionRepository.InsertAsync(debitTransaction);

                transactions.Add(debitTransaction);

                account = await GetTradeDebtorsAccountAsync(true);
                if (account != null)
                {

                    var creditTransaction = new Transaction
                    {
                        Description = "Reverse: " + order.PaymentMethodSystemName + "; Credit #" + id.ToString(),
                        Amount = order.OrderTotal,
                        AccountId = account.Id,
                        OrderId = order.Id,
                        PaymentId = id,
                        TransactionTypeId = (int)TransactionTypes.Credit,
                        Date = date,
                        Reconciled = false,
                        Deleted = false
                    };

                    await _transactionRepository.InsertAsync(creditTransaction);

                    transactions.Add(creditTransaction);

                    return transactions;
                }
            }

            return null;

        }

        /// <summary>
        /// Reverse a  transaction
        /// </summary>
        /// <param name="transaction">Transaction</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public virtual async Task<Transaction> ReverseTransactionAsync(Transaction transaction)
        {
            var date = DateTime.UtcNow;

            var transactions = new List<Transaction>();

            if (!transaction.Deleted)
            {
                int transactionTypeId = (int)TransactionTypes.Debit;
                if (transaction.TransactionType == TransactionTypes.Debit)
                    transactionTypeId = (int)TransactionTypes.Credit;

                var newTransaction = new Transaction
                {
                    Description = "Reverse;" + transaction.Description,
                    Amount = -transaction.Amount,
                    AccountId = transaction.AccountId,
                    OrderId = transaction.Id,
                    TransactionTypeId = transactionTypeId,
                    Date = date,
                    Reconciled = transaction.Reconciled,
                };

                await _transactionRepository.InsertAsync(newTransaction);

                return newTransaction;

            }

            return null;

        }

        /// <summary>
        /// Updates the transaction
        /// </summary>
        /// <param name="transaction">Transaction</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns>  
        public virtual async Task UpdateTransactionAsync(Transaction transaction)
        {
            await _transactionRepository.UpdateAsync(transaction);
        }

        /// <summary>
        /// Deletes a transaction
        /// </summary>
        /// <param name="transaction">The transaction</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public virtual async Task DeleteTransactionAsync(Transaction transaction)
        {
            await _transactionRepository.DeleteAsync(transaction);
        }

        #endregion

        #region Orders

        public virtual IList<Order> GetAllOrdersInCreditProcessing(int customerId = 0, int orderStatus = 0)
        {
            int osPending = (int)OrderStatus.Pending;
            int osProcessing = (int)OrderStatus.Complete;
            int osCancelled = (int)OrderStatus.Cancelled;
            int osQuote = (int)CustomOrderStatus.Quote;
            int psPaid = (int)PaymentStatus.Paid;
            int psAuthorised = (int)PaymentStatus.Authorized;

            var query = (from o in _orderRepository.Table
                         where (customerId == 0 || o.CustomerId == customerId) &&
                               (orderStatus == osPending
                                &&
                                o.OrderStatusId == osPending &&
                                o.OrderStatusId != osCancelled &&
                                o.OrderStatusId != osQuote)
                                ||
                               (orderStatus == 0 &&
                                   (
                                    o.OrderStatusId != osProcessing &&
                                    o.OrderStatusId != osCancelled &&
                                    o.OrderStatusId != osQuote &&
                                    o.PaymentStatusId != psPaid &&
                                    o.PaymentStatusId != psAuthorised)
                                   )
                               &&
                                !o.Deleted
                         select o);

            return query.ToList();
        }

        public Decimal GetCompanyAccountCredit(int customerId = 0)
        {
            return 0;
        }

        #endregion

        #endregion

    }
}