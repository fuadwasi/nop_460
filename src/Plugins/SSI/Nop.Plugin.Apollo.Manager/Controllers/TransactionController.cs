using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using Nop.Core.Domain.Directory;
using Nop.Services;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Directory;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Messages;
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
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core;
using Nop.Web.Framework.Mvc;
using Microsoft.Identity.Client;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.EMMA;

namespace Nop.Plugin.Apollo.Manager.Controllers
{
    [AuthorizeAdmin]
    [Area(AreaNames.Admin)]
    public class TransactionController : BasePluginController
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

        #endregion

        #region Ctor

        public TransactionController(CurrencySettings currencySettings,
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
            IShippingPluginManager shippingPluginManager)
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
        }

        #endregion

        #region Transactions

        [HttpPost]
        public virtual async Task<IActionResult> TransactionList(TransactionSearchModel searchModel)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return await AccessDeniedDataTablesJson();

            var account = await _accountService.GetAccountByIdAsync(searchModel.AccountId) ??
                throw new ArgumentException("No account found with the specified id");

            searchModel.Deleted = false;

            //prepare model
            var model = await _accountModelFactory.PrepareTransactionListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> CreateTransaction()
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //prepare model
            var model = await _accountModelFactory.PrepareTransactionModelAsync(new TransactionModel(), null);

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Account/CreateTransaction.cshtml", model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> CreateTransaction(TransactionModel model, bool continueEditing)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            if (ModelState.IsValid)
            {
                var transaction = model.ToEntity<Transaction>();
                transaction.Amount = model.Amount;

                await _accountService.InsertTransactionAsync(transaction);

                //activity log
                await _customerActivityService.InsertActivityAsync("AddNewTransaction",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewTransaction"), transaction.Id), transaction);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Transaction.Added"));

                return continueEditing ? RedirectToAction("EditTransaction", new { id = transaction.Id }) : RedirectToAction("TransactionList");
            }

            //prepare model
            model = await _accountModelFactory.PrepareTransactionModelAsync(model, null, true);

            //if we got this far, something failed, redisplay form
            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Account/CreateTransaction.cshtml", model);
        }

        public virtual async Task<IActionResult> EditTransaction(int id)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //try to get a transaction with the specified id
            var transaction = await _accountService.GetTransactionByIdAsync(id);
            if (transaction == null)
                return RedirectToAction("TransactionList");

            //prepare model
            var model = await _accountModelFactory.PrepareTransactionModelAsync(null, transaction);

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Account/EditTransaction.cshtml", model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> EditTransaction(TransactionModel model, bool continueEditing)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //try to get a transaction with the specified id
            var transaction = await _accountService.GetTransactionByIdAsync(model.Id);
            if (transaction == null)
                return RedirectToAction("TransactionList");

            if (ModelState.IsValid)
            {
                //fill entity from model
                transaction = model.ToEntity<Transaction>();
                transaction.Amount = model.Amount;

                await _accountService.UpdateTransactionAsync(transaction);

                //activity log
                await _customerActivityService.InsertActivityAsync("EditTransaction",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.EditTransaction"), transaction.Id), transaction);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Transaction.Updated"));

                return continueEditing ? RedirectToAction("EditTransaction", transaction.Id) : RedirectToAction("TransactionList");
            }

            //prepare model
            model = await _accountModelFactory.PrepareTransactionModelAsync(model, transaction, true);

            //if we got this far, something failed, redisplay form
            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Account/EditTransaction.cshtml", model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeleteTransaction(int id)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //try to get a transaction with the specified id
            var transaction = await _accountService.GetTransactionByIdAsync(id);
            if (transaction == null)
                return RedirectToAction("TransactionList");

            await _accountService.DeleteTransactionAsync(transaction);

            //activity log
            await _customerActivityService.InsertActivityAsync("DeleteTransaction",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteTransaction"), transaction.Id), transaction);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Transaction.Deleted"));

            return RedirectToAction("TransactionList");
        }

        #endregion
    }
}