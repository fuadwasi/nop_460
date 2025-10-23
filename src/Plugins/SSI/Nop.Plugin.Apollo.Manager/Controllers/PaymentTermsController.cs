using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Directory;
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

using Nop.Plugin.Apollo.Manager.Domain.Customers;
using Nop.Plugin.Apollo.Manager.Models.PaymentTerms;
using Nop.Plugin.Apollo.Manager.Services;
using Nop.Plugin.Apollo.Manager.Factories;
using Nop.Plugin.Apollo.Manager.Settings;

namespace Nop.Plugin.Apollo.Manager.Controllers
{
    [AuthorizeAdmin]
    [Area(AreaNames.Admin)]
    public class PaymentTermsController : BasePluginController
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
        private readonly IPaymentTermsService _paymentTermsService;
        private readonly IPaymentTermsModelFactory _paymentTermsModelFactory;
        private readonly IAddressService _addressService;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly INotificationService _notificationService;
        private readonly IShippingPluginManager _shippingPluginManager;

        #endregion

        #region Ctor

        public PaymentTermsController(CurrencySettings currencySettings,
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
            IPaymentTermsService paymentTermsService,
            IPaymentTermsModelFactory paymentTermsModelFactory,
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
            _paymentTermsService = paymentTermsService;
            _paymentTermsModelFactory = paymentTermsModelFactory;
            _addressService = addressService;
            _customerActivityService = customerActivityService;
            _notificationService = notificationService;
            _shippingPluginManager = shippingPluginManager;
        }

        #endregion

        #region PaymentTerms

        public virtual async Task<IActionResult> PaymentTermsList()
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //prepare model
            var model = await _paymentTermsModelFactory.PreparePaymentTermsSearchModelAsync(new PaymentTermsSearchModel());

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/PaymentTerms/PaymentTerms.cshtml", model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> PaymentTermsList(PaymentTermsSearchModel searchModel)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _paymentTermsModelFactory.PreparePaymentTermsListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> CreatePaymentTerms()
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //prepare model
            var model = _paymentTermsModelFactory.PreparePaymentTermsModelAsync(new PaymentTermsModel(), null);

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/PaymentTerms/CreatePaymentTerms.cshtml", model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> CreatePaymentTerms(PaymentTermsModel model, bool continueEditing)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            if (ModelState.IsValid)
            {

                var paymentTerms = model.ToEntity<PaymentTerms>();

                await _paymentTermsService.InsertPaymentTermsAsync(paymentTerms);

                //activity log
                await _customerActivityService.InsertActivityAsync("AddNewPaymentTerms",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewPaymentTerms"), paymentTerms.Id), paymentTerms);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.PaymentTerms.Added"));

                return continueEditing ? RedirectToAction("EditPaymentTerms", new { id = paymentTerms.Id }) : RedirectToAction("PaymentTermsList");
            }

            //prepare model
            model = _paymentTermsModelFactory.PreparePaymentTermsModelAsync(model, null, true);

            //if we got this far, something failed, redisplay form
            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/PaymentTerms/CreatePaymentTerms.cshtml", model);
        }

        public virtual async Task<IActionResult> EditPaymentTerms(int id)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //try to get a paymentTerms with the specified id
            var paymentTerms = await _paymentTermsService.GetPaymentTermsByIdAsync(id);
            if (paymentTerms == null)
                return RedirectToAction("PaymentTermsList");

            //prepare model
            var model = _paymentTermsModelFactory.PreparePaymentTermsModelAsync(null, paymentTerms);

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/PaymentTerms/EditPaymentTerms.cshtml", model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> EditPaymentTerms(PaymentTermsModel model, bool continueEditing)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //try to get a paymentTerms with the specified id
            var paymentTerms = await _paymentTermsService.GetPaymentTermsByIdAsync(model.Id);
            if (paymentTerms == null)
                return RedirectToAction("PaymentTermsList");

            if (ModelState.IsValid)
            {
                //fill entity from model
                paymentTerms.Name = model.Name;
                paymentTerms.Period = model.Period;
                paymentTerms.Description = model.Description;

                paymentTerms.Active = model.Active;

                await _paymentTermsService.UpdatePaymentTermsAsync(paymentTerms);

                //activity log
                await _customerActivityService.InsertActivityAsync("EditPaymentTerms",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.EditPaymentTerms"), paymentTerms.Id), paymentTerms);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.PaymentTerms.Updated"));

                return continueEditing ? RedirectToAction("EditPaymentTerms", paymentTerms.Id) : RedirectToAction("PaymentTermsList");
            }

            //prepare model
            model = _paymentTermsModelFactory.PreparePaymentTermsModelAsync(model, paymentTerms, true);

            //if we got this far, something failed, redisplay form
            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/PaymentTerms/EditPaymentTerms.cshtml", model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeletePaymentTerms(int id)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //try to get a paymentTerms with the specified id
            var paymentTerms = await _paymentTermsService.GetPaymentTermsByIdAsync(id);
            if (paymentTerms == null)
                return RedirectToAction("PaymentTermsList");

            await _paymentTermsService.DeletePaymentTermsAsync(paymentTerms);

            //activity log
            await _customerActivityService.InsertActivityAsync("DeletePaymentTerms",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeletePaymentTerms"), paymentTerms.Id), paymentTerms);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.PaymentTerms.Deleted"));

            return RedirectToAction("PaymentTermsList");
        }

        #endregion

    }
}