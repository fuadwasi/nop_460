using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using Nop.Core;
using Nop.Core.Domain.Directory;
using Nop.Data;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Directory;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Services.Shipping;
using Nop.Services.Stores;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using Nop.Web.Areas.Admin.Infrastructure.Mapper.Extensions;

using Nop.Plugin.Apollo.Manager.Domain.Accounts;
using Nop.Plugin.Apollo.Manager.Models.Accounts;
using Nop.Plugin.Apollo.Manager.Services;
using Nop.Plugin.Apollo.Manager.Factories;
using Nop.Plugin.Apollo.Manager.Settings;
using Nop.Plugin.Apollo.Manager.Domain.Orders;
using System;
using Microsoft.Identity.Client;
using Azure.Storage.Blobs.Models;
using DocumentFormat.OpenXml.Office2010.ExcelAc;

namespace Nop.Plugin.Apollo.Manager.Controllers
{
    [AuthorizeAdmin]
    [Area(AreaNames.Admin)]
    public class AccountController : BasePluginController
    {

        #region Fields

        private readonly CurrencySettings _currencySettings;
        private readonly ApolloManagerSettings _apolloManagerSettings;
        private readonly ICountryService _countryService;
        private readonly ICurrencyService _currencyService;
        private readonly ILocalizationService _localizationService;
        private readonly IMeasureService _measureService;
        private readonly IPermissionService _permissionService;
        private readonly ISettingService _settingService;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly IStoreService _storeService;
        private readonly MeasureSettings _measureSettings;
        private readonly IShippingService _shippingService;
        private readonly IApolloManagerService _apolloManagerService;
        private readonly IAccountService _accountService;
        private readonly IAccountModelFactory _accountModelFactory;
        private readonly IAddressService _addressService;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly INotificationService _notificationService;
        private readonly IShippingPluginManager _shippingPluginManager;
        private readonly IOrderService _orderService;
        private readonly IRepository<Transaction> _transactionRepository;
        private readonly IApolloManagerPdfService _apolloManagerPdfService;

        #endregion

        #region Ctor

        public AccountController(CurrencySettings currencySettings,
            ApolloManagerSettings apolloManagerSettings,
            ICountryService countryService,
            ICurrencyService currencyService,
            ILocalizationService localizationService,
            IMeasureService measureService,
            IPermissionService permissionService,
            ISettingService settingService,
            IStateProvinceService stateProvinceService,
            IStoreService storeService,
            MeasureSettings measureSettings,
            IShippingService shippingService,
            IApolloManagerService apolloManagerService,
            IAccountService accountService,
            IAccountModelFactory accountModelFactory,
            IAddressService addressService,
            ICustomerActivityService customerActivityService,
            INotificationService notificationService,
            IShippingPluginManager shippingPluginManager,
            IOrderService orderService,
            IRepository<Transaction> transactionRepository,
            IApolloManagerPdfService apolloManagerPdfService)
        {
            _currencySettings = currencySettings;
            _apolloManagerSettings = apolloManagerSettings;
            _countryService = countryService;
            _currencyService = currencyService;
            _localizationService = localizationService;
            _measureService = measureService;
            _permissionService = permissionService;
            _settingService = settingService;
            _stateProvinceService = stateProvinceService;           
            _storeService = storeService;
            _measureSettings = measureSettings;
            _shippingService = shippingService;
            _apolloManagerService = apolloManagerService;
            _accountService = accountService;
            _accountModelFactory = accountModelFactory;
            _addressService = addressService;
            _customerActivityService = customerActivityService;
            _notificationService = notificationService;
            _shippingPluginManager = shippingPluginManager;
            _orderService = orderService;
            _transactionRepository = transactionRepository;
            _apolloManagerPdfService = apolloManagerPdfService;
        }

        #endregion

        #region Accounts

        public virtual async Task<IActionResult> AccountList()
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //prepare model
            var model = await _accountModelFactory.PrepareAccountSearchModelAsync(new AccountSearchModel());

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Account/Accounts.cshtml", model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> AccountList(AccountSearchModel searchModel)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _accountModelFactory.PrepareAccountListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> CreateAccount()
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //prepare model
            var model = await _accountModelFactory.PrepareAccountModelAsync(new AccountModel(), null);

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Account/CreateAccount.cshtml", model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> CreateAccount(AccountModel model, bool continueEditing)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            if (ModelState.IsValid)
            {
                var account = model.ToEntity<Account>();
                account.InitialBalance = model.InitialBalance;
                account.OpeningBalance = model.InitialBalance; //ToDo

                await _accountService.InsertAccountAsync(account);

                //activity log
                await _customerActivityService.InsertActivityAsync("AddNewAccount",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewAccount"), account.Id), account);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Account.Added"));

                return continueEditing ? RedirectToAction("EditAccount", new { id = account.Id }) : RedirectToAction("AccountList");
            }

            //prepare model
            model = await _accountModelFactory.PrepareAccountModelAsync(model, null, true);

            //if we got this far, something failed, redisplay form
            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Account/CreateAccount.cshtml", model);
        }

        public virtual async Task<IActionResult> EditAccount(int id)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //try to get a account with the specified id
            var account = await _accountService.GetAccountByIdAsync(id);
            if (account == null)
                return RedirectToAction("AccountList");

            //prepare model
            var model = await _accountModelFactory.PrepareAccountModelAsync(null, account);

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Account/EditAccount.cshtml", model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> EditAccount(AccountModel model, bool continueEditing)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //try to get a account with the specified id
            var account = await _accountService.GetAccountByIdAsync(model.Id);
            if (account == null)
                return RedirectToAction("AccountList");

            if (ModelState.IsValid)
            {
                //fill entity from model
                account = model.ToEntity<Account>();
                account.InitialBalance = model.InitialBalance;
                account.OpeningBalance = model.InitialBalance; //ToDo

                await _accountService.UpdateAccountAsync(account);

                //activity log
                await _customerActivityService.InsertActivityAsync("EditAccount",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.EditAccount"), account.Id), account);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Account.Updated"));

                return continueEditing ? RedirectToAction("EditAccount", account.Id) : RedirectToAction("AccountList");
            }

            //prepare model
            model = await _accountModelFactory.PrepareAccountModelAsync(model, account, true);

            //if we got this far, something failed, redisplay form
            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Account/EditAccount.cshtml", model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeleteAccount(int id)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //try to get a account with the specified id
            var account = await _accountService.GetAccountByIdAsync(id);
            if (account == null)
                return RedirectToAction("AccountList");

            await _accountService.DeleteAccountAsync(account);

            //activity log
            await _customerActivityService.InsertActivityAsync("DeleteAccount",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteAccount"), account.Id), account);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Account.Deleted"));

            return RedirectToAction("AccountList");
        }

        public virtual async Task<IActionResult> AccountReport(int accountId)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            var account = await _accountService.GetAccountByIdAsync(accountId);
            if (account == null)
                throw new ArgumentNullException(nameof(account));

            var accounts = new List<Account> { account };

            try
            {
                byte[] bytes;
                await using (var stream = new MemoryStream())
                {
                    await _apolloManagerPdfService.PrintAccountsToPdf(stream, accounts);
                    bytes = stream.ToArray();
                }

                return File(bytes, MimeTypes.ApplicationPdf, $"account_{accountId.ToString()}_{DateTime.Now.ToShortDateString()}.pdf");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("EditAccount");
            }
        }

        public virtual async Task<IActionResult> AccountsReport()
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            var accounts = await _accountService.GetAllAccountsAsync();
            if (accounts != null && accounts.Count > 0)
            {
                try
                {
                    var stream = new MemoryStream();
                    await using (stream)
                    {
                        await _apolloManagerPdfService.PrintAccountsToPdf(stream, accounts);
                    }

                    byte[] bytes = stream.ToArray();
                    return File(bytes, MimeTypes.ApplicationPdf, $"accounts_{DateTime.Now.ToShortDateString()}.pdf");

                }
                catch (Exception exc)
                {
                    await _notificationService.ErrorNotificationAsync(exc);
                }
            }

            return RedirectToAction("AccountList");
        }

        #endregion

        #region Transactions

        public virtual async Task<IActionResult> TransactionList()
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //prepare model
            var model = await _accountModelFactory.PrepareTransactionSearchModelAsync(new TransactionSearchModel(), null);

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Account/Transactions.cshtml", model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> TransactionList(TransactionSearchModel searchModel)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _accountModelFactory.PrepareTransactionListModelAsync(searchModel);

            return Json(model);
        }

        #endregion

        #region Orders

        public virtual async Task<IActionResult> ApproveOrder(int orderId)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order != null)
            {
                if (order.OrderStatusId == (int)CustomOrderStatus.Quote)
                    await _apolloManagerService.CheckOrderStatusAsync(order, true);

                await _accountService.InsertSaleTransactionAsync(order);
                await _apolloManagerService.AddOrderNoteAsync(order, $"Invoice created for Order: {orderId.ToString()}");
                await _accountService.ApproveOrder(order.Id);
            }

            return RedirectToAction("Edit", "Order", new { id = orderId });
        }

        public virtual async Task<IActionResult> UnApproveOrder(int orderId)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order != null)
            {
                await _accountService.ReverseSaleTransactionAsync(order);
                await _apolloManagerService.AddOrderNoteAsync(order, $"Invoice reversed for Order: {orderId.ToString()}");
                await _accountService.UnApproveOrder(order.Id);
            }

            return RedirectToAction("Edit", "Order", new { id = orderId });
        }

        #endregion
    }
}