using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Orders;
using Nop.Data;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Services.Stores;
using Nop.Web.Framework.Controllers;

using Nop.Plugin.Apollo.Manager.Services;
using Nop.Plugin.Apollo.Manager.Models.Accounts;
using Nop.Plugin.Apollo.Manager.Domain.Accounts;

namespace Nop.Plugin.Apollo.Manager.Controllers
{
    public class AccountTransactionController : BasePluginController
    {

        #region Fields

        private readonly IWorkContext _workContext;
        private readonly ICustomerService _customerService;
        private readonly ILanguageService _languageService;
        private readonly ILocalizationService _localizationService;
        private readonly ILocalizedEntityService _localizedEntityService;
        private readonly ISettingService _settingService;
        private readonly IStoreService _storeService;
        private readonly IStoreContext _storeContext;
        private readonly IPermissionService _permissionService;
        private readonly INotificationService _notificationService;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IStaticCacheManager _cacheManager;
        private readonly IRepository<Product> _productRepository;
        private readonly IProductService _productService;
        private readonly IAccountService _accountService;
        private readonly IApolloManagerService _apolloManagerService;
        private readonly IPriceFormatter _priceFormatter;
        private readonly IOrderService _orderService;

        #endregion

        #region Ctor

        public AccountTransactionController(IWorkContext workContext,
            ICustomerService customerService,
            ILanguageService languageService,
            ILocalizationService localizationService,
            ILocalizedEntityService localizedEntityService,
            ISettingService settingService,
            IStoreService storeService,
            IStoreContext storeContext,
            IPermissionService permissionService,
            INotificationService notificationService,
            IDateTimeHelper dateTimeHelper,
            IStaticCacheManager cacheManager,
            IRepository<Product> productRepository,
            IProductService productService,
            IAccountService accountService,
            IApolloManagerService apolloManagerService,
            IPriceFormatter priceFormatter,
            IOrderService orderService)

        {
            _workContext = workContext;
            _customerService = customerService;
            _languageService = languageService;
            _localizationService = localizationService;
            _localizedEntityService = localizedEntityService;
            _settingService = settingService;
            _storeService = storeService;
            _storeContext = storeContext;
            _permissionService = permissionService;
            _notificationService = notificationService;
            _dateTimeHelper = dateTimeHelper;
            _cacheManager = cacheManager;
            _productRepository = productRepository;
            _productService = productService;
            _accountService = accountService;
            _apolloManagerService = apolloManagerService;
            _priceFormatter = priceFormatter;
            _orderService = orderService;
        }

        #endregion

        #region Account Transactions

        public async Task<IActionResult> AccountTransactionCreate(int id)
        {
            var model = new TransactionModel();

            var transactionAccount = await _accountService.GetAccountByIdAsync(id);

            if (transactionAccount == null)
            {
                return RedirectToAction("AccountList");
            }
            else
            { 
                model.Id = 0;
                model.Description = string.Empty;
                model.Amount = 0;
                model.AccountId = transactionAccount.Id;
                model.TransactionTypeId = 0;
                model.TransactionDate = DateTime.UtcNow;
                model.TransactionDateString = await _apolloManagerService.GetLocalisedDateTimeAsync(DateTime.UtcNow);
                model.OrderId = 0;
                model.PaymentId = 0;
                model.Reconciled = false;
                model.Deleted = false;
            }

            var accounts = await _accountService.GetAllAccountsAsync(false);
            foreach (var account in accounts)
                model.AvailableAccounts.Add(new SelectListItem { Text = account.Name, Value = account.Id.ToString(), Selected = account.Id == id });

            var transactionTypes = new SelectList(Enum.GetValues(typeof(TransactionTypes)).Cast<TransactionTypes>().Select(v => new SelectListItem
            {
                Text = v.ToString(),
                Value = ((int)v).ToString()
            }).ToList(), "Value", "Text");

            foreach (var transactionType in transactionTypes)
                model.AvailableTransactionTypes.Add(new SelectListItem
                {
                    Text = transactionType.Text,
                    Value = transactionType.Value.ToString()
                });

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Account/CreateOrUpdateTransaction.cshtml", model);
        }

        [HttpPost]
        public async Task<IActionResult> AccountTransactionCreate(string btnId, TransactionModel model)
        {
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

            var transaction = await _accountService.GetTransactionByIdAsync(model.Id);
            if (transaction != null)
            {
                transaction.Description = model.Description;
                transaction.Amount = model.Amount;
                transaction.AccountId = model.AccountId;
                transaction.TransactionTypeId = model.TransactionTypeId;
                transaction.Date = _dateTimeHelper.ConvertToUtcTime(model.TransactionDate);
                transaction.Reconciled = model.Reconciled;
                transaction.OrderId = model.OrderId;
                transaction.PaymentId = model.PaymentId;
                transaction.Deleted = model.Deleted;

                await _accountService.UpdateTransactionAsync(transaction);
            }
            else
            {
                transaction = new Transaction();

                transaction.Description = model.Description;
                transaction.Amount = model.Amount;
                transaction.AccountId = model.AccountId;
                transaction.TransactionTypeId = model.TransactionTypeId;
                transaction.Date = _dateTimeHelper.ConvertToUtcTime(model.TransactionDate);
                transaction.OrderId = model.OrderId;
                transaction.PaymentId = await _accountService.GetCreditId();
                transaction.Reconciled = model.Reconciled;
                transaction.Deleted = model.Deleted;

                await _accountService.InsertTransactionAsync(transaction);
            }

            ViewBag.RefreshPage = true;
            ViewBag.btnId = btnId;

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Account/CreateOrUpdateTransaction.cshtml", model);
        }

        public async Task<IActionResult> AccountTransactionUpdate(int id)
        {
            var model = new TransactionModel();

            if (model.PaymentId == 0)
                model.PaymentId = await _accountService.GetCreditId();

            var transaction = await _accountService.GetTransactionByIdAsync(id);

            if (transaction != null)
            {
                model.Id = transaction.Id;
                model.Description = transaction.Description;
                model.Amount = transaction.Amount;
                model.AccountId = transaction.AccountId;
                model.TransactionTypeId = transaction.TransactionTypeId;
                model.TransactionDate = await _dateTimeHelper.ConvertToUserTimeAsync(transaction.Date, DateTimeKind.Utc);
                model.TransactionDateString = await _apolloManagerService.GetLocalisedDateTimeAsync(transaction.Date);
                model.OrderId = transaction.OrderId;
                model.PaymentId = transaction.PaymentId;
                model.Reconciled = transaction.Reconciled;
                model.Deleted = transaction.Deleted;
            }
            else
            {
                model.Amount = 0;
                model.AccountId = 0;
                model.TransactionTypeId = 0;
                model.TransactionDate = await _dateTimeHelper.ConvertToUserTimeAsync(DateTime.UtcNow, DateTimeKind.Utc);
                model.TransactionDateString = await _apolloManagerService.GetLocalisedDateTimeAsync(transaction.Date);
                model.OrderId = 0;
                model.PaymentId = await _accountService.GetCreditId();
                model.Reconciled = false;
                model.Deleted = false;
            }

            int accountId = 0;
            if (transaction != null)
                accountId = transaction.AccountId;

            var accounts = await _accountService.GetAllAccountsAsync(false);
            foreach (var account in accounts)
                model.AvailableAccounts.Add(new SelectListItem { Text = account.Name, Value = account.Id.ToString(), Selected = account.Id == accountId });

            var transactionTypes = new SelectList(Enum.GetValues(typeof(TransactionTypes)).Cast<TransactionTypes>().Select(v => new SelectListItem
            {
                Text = v.ToString(),
                Value = ((int)v).ToString()
            }).ToList(), "Value", "Text");


            foreach (var transactionType in transactionTypes)
                model.AvailableTransactionTypes.Add(new SelectListItem
                {
                    Text = transactionType.Text,
                    Value = transactionType.Value.ToString()
                });

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Account/CreateOrUpdateTransaction.cshtml", model);
        }

        [HttpPost]
        public async Task<IActionResult> AccountTransactionUpdate(string btnId, TransactionModel model)
        {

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

            if (model.PaymentId == 0)
                model.PaymentId = await _accountService.GetCreditId();

            var transaction = await _accountService.GetTransactionByIdAsync(model.Id);
            if (transaction != null)
            {
                transaction.Description = model.Description;
                transaction.Amount = model.Amount;
                transaction.AccountId = model.AccountId;
                transaction.TransactionTypeId = model.TransactionTypeId;
                transaction.Date = _dateTimeHelper.ConvertToUtcTime(model.TransactionDate);
                transaction.OrderId = model.OrderId;
                transaction.PaymentId = model.PaymentId;
                transaction.Reconciled = model.Reconciled;
                transaction.Deleted = model.Deleted;

                await _accountService.UpdateTransactionAsync(transaction);
            }
            else
            {
                transaction = new Transaction();

                transaction.Description = model.Description;
                transaction.Amount = model.Amount;
                transaction.AccountId = model.AccountId;
                transaction.TransactionTypeId = model.TransactionTypeId;
                transaction.Date = _dateTimeHelper.ConvertToUtcTime(model.TransactionDate);
                transaction.OrderId = model.OrderId;
                transaction.PaymentId = model.PaymentId;
                transaction.Reconciled = model.Reconciled;
                transaction.Deleted = model.Deleted;

                await _accountService.InsertTransactionAsync(transaction);
            }

            ViewBag.RefreshPage = true;
            ViewBag.btnId = btnId;

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Account/CreateOrUpdateTransaction.cshtml", model);
        }

        public async Task<IActionResult> CalculateAccountBalance(int accountId = 0, decimal openingBalance = 0)
        {
            decimal balance = openingBalance + _accountService.GetTotalTransactionsNotRecociledAsync(accountId);
            var accountBalance = await _priceFormatter.FormatPriceAsync(balance, true, false);
            return Json(new { AccountBalance = accountBalance });
        }

        public async Task<IActionResult> CalculatePaymentAmount(decimal paymentAmount, string selectedIds)
        {
            decimal currentBalance = Decimal.Zero;  

            var orders = new List<Order>();
            if (selectedIds != null)
            {
                var ids = selectedIds
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => Convert.ToInt32(x))
                    .ToArray();
                orders.AddRange(await (await _orderService.GetOrdersByIdsAsync(ids)).ToListAsync());
            }

            try
            {
                foreach (var order in orders)
                {
                    currentBalance += order.OrderTotal;
                }
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
            }

            var currentBalanceFormated = await _priceFormatter.FormatPriceAsync(currentBalance, true, false);
            return Json(new { CurrentBalance = currentBalanceFormated });
        }

        #endregion

    }
}