using System;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Directory;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Shipping;
using Nop.Services;
using Nop.Services.Common;
using Nop.Services.Directory;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Shipping;
using Nop.Services.Shipping.Date;
using Nop.Services.Shipping.Pickup;
using Nop.Services.Catalog;
using Nop.Web.Areas.Admin.Infrastructure.Mapper.Extensions;
using Nop.Web.Areas.Admin.Models.Common;
using Nop.Web.Areas.Admin.Factories;
using Nop.Web.Framework.Factories;
using Nop.Web.Framework.Models.Extensions;

using Nop.Plugin.Apollo.Manager.Domain.Accounts;
using Nop.Plugin.Apollo.Manager.Models.Accounts;
using Nop.Plugin.Apollo.Manager.Models.Customers;
using Nop.Plugin.Apollo.Manager.Models.Payments;
using Nop.Plugin.Apollo.Manager.Services;
using Nop.Plugin.Apollo.Manager.Settings;
using Nop.Services.Customers;


namespace Nop.Plugin.Apollo.Manager.Factories
{
    /// <summary>
    /// Represents the shipping model factory implementation
    /// </summary>
    public partial class AccountModelFactory : IAccountModelFactory
    {

        #region Fields

        private readonly IAddressService _addressService;
        private readonly IBaseAdminModelFactory _baseAdminModelFactory;
        private readonly ICountryService _countryService;
        private readonly IDateRangeService _dateRangeService;
        private readonly ILocalizationService _localizationService;
        private readonly ILocalizedModelFactory _localizedModelFactory;
        private readonly IPickupPluginManager _pickupPluginManager;
        private readonly IShippingPluginManager _shippingPluginManager;
        private readonly IShippingService _shippingService;
        private readonly IApolloManagerService _shippingManagerService;
        private readonly IAccountService _accountService;
        private readonly ApolloManagerSettings _apolloManagerSettings;
        private readonly IApolloManagerService _apolloManagerService;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly ShippingSettings _shippingSettings;
        private readonly IWorkContext _workContext;
        private readonly IStoreContext _storeContext;
        private readonly IEntityGroupService _entityGroupService;
        private readonly CurrencySettings _currencySettings; 
        private readonly ICurrencyService _currencyService;
        private readonly IPriceFormatter _priceFormatter;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IManagerOrderReportService _managerOrderReportService;
        private readonly ICustomerService _customerService;

        #endregion

        #region Ctor

        public AccountModelFactory(IAddressService addressService,
            IBaseAdminModelFactory baseAdminModelFactory,
            ICountryService countryService,
            IDateRangeService dateRangeService,
            ILocalizationService localizationService,
            ILocalizedModelFactory localizedModelFactory,
            IPickupPluginManager pickupPluginManager,
            IShippingPluginManager shippingPluginManager,
            IShippingService shippingService,
            IApolloManagerService shippingManagerService,
            IAccountService accountService,
            ApolloManagerSettings apolloManagerSettings,
            IApolloManagerService apolloManagerService,
            IStateProvinceService stateProvinceService,
            ShippingSettings shippingSettings,
            IWorkContext workContext,
            IStoreContext storeContext,
            IEntityGroupService entityGroupService,
            CurrencySettings currencySettings,
            ICurrencyService currencyService,
            IPriceFormatter priceFormatter,
            IDateTimeHelper dateTimeHelper,
            IManagerOrderReportService managerorderReportService,
            ICustomerService customerService)
        {
            _addressService = addressService;
            _baseAdminModelFactory = baseAdminModelFactory;
            _countryService = countryService;
            _dateRangeService = dateRangeService;
            _localizationService = localizationService;
            _localizedModelFactory = localizedModelFactory;
            _pickupPluginManager = pickupPluginManager;
            _shippingPluginManager = shippingPluginManager;
            _shippingService = shippingService;
            _shippingManagerService = shippingManagerService;
            _accountService = accountService;
            _apolloManagerSettings = apolloManagerSettings;
            _apolloManagerService = apolloManagerService;
            _stateProvinceService = stateProvinceService;
            _shippingSettings = shippingSettings;
            _workContext = workContext;
            _storeContext = storeContext;
            _entityGroupService = entityGroupService;
            _currencySettings = currencySettings;
            _currencyService = currencyService;
            _priceFormatter = priceFormatter;
            _dateTimeHelper = dateTimeHelper;
            _managerOrderReportService = managerorderReportService;
            _customerService = customerService;
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Prepare address model
        /// </summary>
        /// <param name="model">Address model</param>
        /// <param name="address">Address</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Account address model
        /// </returns>  
        protected virtual async Task PrepareAddressModel(AddressModel model, Address address)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            //set some of address fields as enabled and required
            model.CountryRequired = true;

            //prepare available countries
            await _baseAdminModelFactory.PrepareCountriesAsync(model.AvailableCountries);

            //prepare available states
            await _baseAdminModelFactory.PrepareStatesAndProvincesAsync(model.AvailableStates, model.CountryId);
        }

        #endregion

        #region Account

        /// <summary>
        /// Prepare account model
        /// </summary>
        /// <param name="model">Account model</param>
        /// <param name="account">Account</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Account model
        /// </returns> 
        public virtual async Task<AccountModel> PrepareAccountModelAsync(AccountModel model, Account account, bool excludeProperties = false)
        {
            AccountTypes accountTypes = new AccountTypes();

            if (account != null)
            {
                //fill in model values from the entity
                if (model == null)
                {
                    model = account.ToModel<AccountModel>();
                    model.AccountNumber = account.AccountNumber;
                    model.Description = account.Description;
                    model.InitialBalance = account.InitialBalance;
                    model.OpeningBalance = account.OpeningBalance;
                    model.CreditLimit = account.Limit;
                    model.Rate = account.Rate;
                    model.PrimaryStoreCurrencyCode = (await _currencyService.GetCurrencyByIdAsync(_currencySettings.PrimaryStoreCurrencyId))?.CurrencyCode;
                    model.InitialBalanceFormated = await _priceFormatter.FormatPriceAsync(account.InitialBalance, true, false);
                    model.OpeningBalanceFormated = await _priceFormatter.FormatPriceAsync(account.OpeningBalance, true, false);
                }
            }

            model.AvailableAccountTypes = await accountTypes.ToSelectListAsync();

            var availableAccounts = await _accountService.GetAllAccountsAsync(false);
            foreach (var acc in availableAccounts)
            {
                if (account == null || acc.Id != account.Id)
                {
                    var item = new SelectListItem
                    {
                        Value = acc.Id.ToString(),
                        Text = acc.Name
                    };

                    model.AvailableAccounts.Add(item);
                }
            }

            await _apolloManagerService.PrepareDefaultItemAsync(model.AvailableAccounts, true, "Plugins.Apollo.Manager.SelectList.None");

            await PrepareTransactionSearchModelAsync(model.TransactionSearchModel, account);

            model.StatementBalance = model.OpeningBalance + model.TransactionSearchModel.SearchTotal;
            model.CurrentBalanceFormated = await _priceFormatter.FormatPriceAsync(model.StatementBalance, true, false);

            return model;
        }

        /// <summary>
        /// Prepare account search model
        /// </summary>
        /// <param name="searchModel">Account search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Account search model
        /// </returns> 
        public virtual async Task<AccountSearchModel> PrepareAccountSearchModelAsync(AccountSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //prepare page parameters
            searchModel.SetGridPageSize();

            searchModel.AccountId = 0;
            searchModel.Active = true;

            return searchModel;
        }

        public virtual async Task<AccountListModel> PrepareAccountListModelAsync(AccountSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            var accounts = (await _accountService.GetAllAccountsAsync(searchModel)).ToPagedList(searchModel);

            int customerId = await _entityGroupService.GetActiveCustomerScopeAsync();

            var orders = _accountService.GetAllOrdersInCreditProcessing(customerId, (int)OrderStatus.Pending);

            orders = _accountService.GetAllOrdersInCreditProcessing(customerId);

            //prepare list model
            var model = await new AccountListModel().PrepareToGridAsync(searchModel, accounts, () =>
            {
                return accounts.SelectAwait(async account =>
                {
                    //fill in model values from the entity

                    var accountModel = await PrepareAccountModelAsync(null, account, false);

                    string companyName = await _entityGroupService.GetCompanyNameForEntityGroupAsync(account);
                    accountModel.CompanyName = companyName;

                    return accountModel;
                });
            });

            return model;
        }

        /// <summary>
        /// Prepare accountvalues for company model
        /// </summary>
        /// <param name="CompanyModel">model</param>
        /// <returns>A task that represents the asynchronous operation</returns>

        public async Task<CompanyModel> PrepareAccountDetailsAsync(CompanyModel model)
        {
            var storeId = await _entityGroupService.GetActiveStoreScopeConfiguration();

            var account = await _accountService.GetDefaultCreditAccountAsync(model.Id, false, false);
            if (account != null)
            {
                model.CreditLimit = account.Limit;
                model.CreditLimitFormated = await _priceFormatter.FormatPriceAsync(account.Limit, false, false);
            }
            else
            {
                model.CreditLimit = Decimal.Zero;
                model.CreditLimitFormated = await _priceFormatter.FormatPriceAsync(Decimal.Zero, false, false);
            }

            var orderSales = await _managerOrderReportService.OrderSalesSummaryAsync(storeId, model.Id);

            model.LastYearSales = await _priceFormatter.FormatPriceAsync(orderSales.SumAllTimeOrders, false, false);

            model.YearToDateSales = await _priceFormatter.FormatPriceAsync(orderSales.SumThisYearOrders, false, false);

            var customerId = model.Id;
            if (_apolloManagerSettings.AllowCreditOrders)
            {
                var companyCustomer = await _customerService.GetCustomerByIdAsync(customerId);
                if (companyCustomer != null)    
                    customerId = await _entityGroupService.GetActiveCompanyScopeAsync(companyCustomer);        
            }

            model.LastOrderDate = _managerOrderReportService.GetLastOrderDateAsync(storeId, customerId);

            model.LastInvoiceDate = _managerOrderReportService.GetLastInvoiceDateAsync(storeId, customerId);

            var balanceUnpaid = _managerOrderReportService.GetUnpaidInvoiceTotalAsync(storeId, customerId);
            model.BalanceUnpaid = await _priceFormatter.FormatPriceAsync(balanceUnpaid, false, false);

            decimal availableCredit = decimal.Zero;
            var creditBalance = await _accountService.GetCreditAccountBalanceAsync(customerId);
            if (creditBalance > 0)
                availableCredit = await _accountService.GetCreditAccountBalanceAsync(customerId) - balanceUnpaid;
            else
                availableCredit = Decimal.Zero;

            model.AvailableCredit = await _priceFormatter.FormatPriceAsync(availableCredit, false, false);

            return model;
        }

        public async Task<PaymentModel> PreparePaymentDetailsAsync(PaymentModel model)
        {
            var storeId = await _entityGroupService.GetActiveStoreScopeConfiguration();

            var account = await _accountService.GetDefaultCreditAccountAsync(model.Id, false, false);
            if (account != null)
            {
                model.HasCreditAccount = true;
                model.CreditLimit = await _priceFormatter.FormatPriceAsync(account.Limit, false, false);
            }
            else
                model.CreditLimit = await _priceFormatter.FormatPriceAsync(Decimal.Zero, false, false);

            var orderSales = await _managerOrderReportService.OrderSalesSummaryAsync(storeId, model.Id);

            model.LastYearSales = await _priceFormatter.FormatPriceAsync(orderSales.SumAllTimeOrders, false, false);

            model.YearToDateSales = await _priceFormatter.FormatPriceAsync(orderSales.SumThisYearOrders, false, false);

            var customerId = model.Id;
            if (_apolloManagerSettings.AllowCreditOrders)
            {
                var companyCustomer = await _customerService.GetCustomerByIdAsync(customerId);
                if (companyCustomer != null)
                    customerId = await _entityGroupService.GetActiveCompanyScopeAsync(companyCustomer);
            }

            var balanceUnpaid = _managerOrderReportService.GetUnpaidInvoiceTotalAsync(storeId, customerId);
            model.BalanceUnpaid = await _priceFormatter.FormatPriceAsync(balanceUnpaid, false, false);

            decimal availableCredit = decimal.Zero;
            var creditBalance = await _accountService.GetCreditAccountBalanceAsync(customerId);
            if (creditBalance > 0)
            {
                availableCredit = await _accountService.GetCreditAccountBalanceAsync(customerId) - balanceUnpaid;
                model.AvailableCredit = await _priceFormatter.FormatPriceAsync(availableCredit, false, false);
            }
            else
                availableCredit = 0;

            if (availableCredit > 0)
                model.HasAccountCredit = true;

            if (availableCredit < 0)
                model.CreditLimitExceeded = true;

            return model;
        }

        #endregion

        #region Transaction

        /// <summary>
        /// Prepare transaction model
        /// </summary>
        /// <param name="model">Transaction model</param>
        /// <param name="transaction">Transaction</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Transaction model
        /// </returns> 
        public virtual async Task<TransactionModel> PrepareTransactionModelAsync(TransactionModel model, Transaction transaction, bool excludeProperties = false)
        {

            if (transaction != null)
            {
                //fill in model values from the entity
                if (model == null)
                {
                    model = transaction.ToModel<TransactionModel>();

                    //convert dates to the user time
                    model.TransactionDate = await _dateTimeHelper.ConvertToUserTimeAsync(transaction.Date, DateTimeKind.Utc);
                    model.Amount = transaction.Amount;
                    model.PrimaryStoreCurrencyCode = (await _currencyService.GetCurrencyByIdAsync(_currencySettings.PrimaryStoreCurrencyId))?.CurrencyCode;
                    model.AmountFormated = await _priceFormatter.FormatPriceAsync(transaction.Amount, true, false);
                    model.TransactionStatus = transaction.Reconciled;

                    var account = await _accountService.GetAccountByIdAsync(transaction.AccountId);
                    if (account != null)
                    {
                        model.AccountNumber = account.AccountNumber;
                    }
                }
            }

            var transactionTypes = new SelectList(Enum.GetValues(typeof(TransactionTypes)).Cast<TransactionTypes>().Select(v => new SelectListItem
            {
                Text = v.ToString(),
                Value = ((int)v).ToString()
            }).ToList(), "Value", "Text");


            foreach (var transactionType in transactionTypes)
            {
                model.AvailableTransactionTypes.Add(new SelectListItem
                {
                    Text = transactionType.Text,
                    Value = transactionType.Value.ToString()
                });
            }

            return model;
        }

        /// <summary>
        /// Prepare transaction search model
        /// </summary>
        /// <param name="searchModel">Transaction search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Transaction search model
        /// </returns> 
        public virtual async Task<TransactionSearchModel> PrepareTransactionSearchModelAsync(TransactionSearchModel searchModel, Account account)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //prepare page parameters
            searchModel.SetGridPageSize();

            if (account == null)
            {
                var companyId = await _entityGroupService.GetActiveCustomerScopeAsync();
                if (await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Supervisor) && companyId == 0)
                    searchModel.AvailableAccounts.Add(new SelectListItem { Text = "All", Value = "0" });

                var accounts = await _accountService.GetAllAccountsAsync();
                int firstId = 0;
                foreach (var acc in accounts)
                {
                    searchModel.AvailableAccounts.Add(new SelectListItem
                    {
                        Text = acc.Name + "(" + acc.AccountNumber + ")",
                        Value = acc.Id.ToString(),
                    });

                    if (firstId == 0 && companyId != 0)
                        firstId = acc.Id;

                }

                account = new Account();
                account.Id = firstId;

            }

            if (account != null)
            {
                searchModel.AccountId = account.Id;
                searchModel.SearchMin = Decimal.MinValue;
                searchModel.SearchMax = Decimal.MaxValue;
                searchModel.SearchTransactionDate = DateTime.Now.AddDays(1);

                var reconcileTypes = new SelectList(Enum.GetValues(typeof(ReconcileTypes)).Cast<ReconcileTypes>().Select(v => new SelectListItem
                {
                    Text = v.ToString(),
                    Value = ((int)v).ToString()
                }).ToList(), "Value", "Text");

                searchModel.AvailableReconcileTypes.Add(new SelectListItem { Text = "All", Value = "0" });
                foreach (var reconcileType in reconcileTypes)
                {
                    searchModel.AvailableReconcileTypes.Add(new SelectListItem
                    {
                        Text = reconcileType.Text,
                        Value = reconcileType.Value.ToString(),
                        Selected = reconcileType.Text == "NotReconciled"
                    });
                }

                searchModel.ReconcileTypeId = 10;
                var transactionTypes = new SelectList(Enum.GetValues(typeof(TransactionTypes)).Cast<TransactionTypes>().Select(v => new SelectListItem
                {
                    Text = v.ToString(),
                    Value = ((int)v).ToString()
                }).ToList(), "Value", "Text");

                searchModel.AvailableTransactionTypes.Add(new SelectListItem { Text = "All", Value = "0" });
                foreach (var transactionType in transactionTypes)
                {
                    searchModel.AvailableTransactionTypes.Add(new SelectListItem
                    {
                        Text = transactionType.Text,
                        Value = transactionType.Value.ToString()
                    });
                }
            }

            var findMin = Decimal.MaxValue;
            var findMax = Decimal.MinValue;
            var total = Decimal.Zero;

            var transactions = await _accountService.GetAllTransactionsAsync(searchModel);
            if (transactions.Any())
            {
                foreach (Transaction transaction in transactions)
                {
                    if (transaction.Amount < findMin)
                        findMin = transaction.Amount;
                    if (transaction.Amount > findMax)
                        findMax = transaction.Amount;
                    total += transaction.Amount;

                }

                searchModel.SearchMin = findMin;
                searchModel.SearchMax = findMax;
                searchModel.SearchTotal = total;
            }
            else
            {
                searchModel.SearchMin = Decimal.Zero;
                searchModel.SearchMax = Decimal.Zero;
                searchModel.SearchTotal = Decimal.Zero;
            }

            return searchModel;
        }

        public virtual async Task<TransactionListModel> PrepareTransactionListModelAsync(TransactionSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            var transactions = (await _accountService.GetAllTransactionsAsync(searchModel)).ToPagedList(searchModel);

            //prepare list model
            var model = await new TransactionListModel().PrepareToGridAsync(searchModel, transactions, () =>
            {
                return transactions.SelectAwait(async transaction =>
                {
                    //fill in model values from the entity

                    var transactionModel = await PrepareTransactionModelAsync(null, transaction, false);

                    return transactionModel;
                });
            });

            return model;
        }

        #endregion

    }
}