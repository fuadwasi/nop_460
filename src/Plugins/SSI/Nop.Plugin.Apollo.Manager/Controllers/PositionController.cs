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
using Nop.Plugin.Apollo.Manager.Models.Positions;
using Nop.Plugin.Apollo.Manager.Services;
using Nop.Plugin.Apollo.Manager.Factories;
using Nop.Plugin.Apollo.Manager.Settings;

namespace Nop.Plugin.Apollo.Manager.Controllers
{
    [AuthorizeAdmin]
    [Area(AreaNames.Admin)]
    public class PositionController : BasePluginController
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
        private readonly IPositionService _positionService;
        private readonly IPositionModelFactory _positionModelFactory;
        private readonly IAddressService _addressService;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly INotificationService _notificationService;
        private readonly IShippingPluginManager _shippingPluginManager;

        #endregion

        #region Ctor

        public PositionController(CurrencySettings currencySettings,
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
            IPositionService positionService,
            IPositionModelFactory positionModelFactory,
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
            _positionService = positionService;
            _positionModelFactory = positionModelFactory;
            _addressService = addressService;
            _customerActivityService = customerActivityService;
            _notificationService = notificationService;
            _shippingPluginManager = shippingPluginManager;
        }

        #endregion

        #region Positions

        public virtual async Task<IActionResult> PositionList()
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //prepare model
            var model = await _positionModelFactory.PreparePositionSearchModelAsync(new PositionSearchModel());

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Position/Positions.cshtml", model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> PositionList(PositionSearchModel searchModel)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _positionModelFactory.PreparePositionListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> CreatePosition()
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //prepare model
            var model = _positionModelFactory.PreparePositionModelAsync(new PositionModel(), null);

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Position/CreatePosition.cshtml", model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> CreatePosition(PositionModel model, bool continueEditing)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            if (ModelState.IsValid)
            {

                var position = model.ToEntity<Position>();

                await _positionService.InsertPositionAsync(position);

                //activity log
                await _customerActivityService.InsertActivityAsync("AddNewPosition",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewPosition"), position.Id), position);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Position.Added"));

                return continueEditing ? RedirectToAction("EditPosition", new { id = position.Id }) : RedirectToAction("PositionList");
            }

            //prepare model
            model = _positionModelFactory.PreparePositionModelAsync(model, null, true);

            //if we got this far, something failed, redisplay form
            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Position/CreatePosition.cshtml", model);
        }

        public virtual async Task<IActionResult> EditPosition(int id)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //try to get a position with the specified id
            var position = await _positionService.GetPositionByIdAsync(id);
            if (position == null)
                return RedirectToAction("PositionList");

            //prepare model
            var model = _positionModelFactory.PreparePositionModelAsync(null, position);

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Position/EditPosition.cshtml", model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> EditPosition(PositionModel model, bool continueEditing)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //try to get a position with the specified id
            var position = await _positionService.GetPositionByIdAsync(model.Id);
            if (position == null)
                return RedirectToAction("PositionList");

            if (ModelState.IsValid)
            {
                //fill entity from model
                position.Name = model.Name;
                position.Description = model.Description;

                position.Active = model.Active;

                await _positionService.UpdatePositionAsync(position);

                //activity log
                await _customerActivityService.InsertActivityAsync("EditPosition",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.EditPosition"), position.Id), position);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Position.Updated"));

                return continueEditing ? RedirectToAction("EditPosition", position.Id) : RedirectToAction("PositionList");
            }

            //prepare model
            model = _positionModelFactory.PreparePositionModelAsync(model, position, true);

            //if we got this far, something failed, redisplay form
            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Position/EditPosition.cshtml", model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeletePosition(int id)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //try to get a position with the specified id
            var position = await _positionService.GetPositionByIdAsync(id);
            if (position == null)
                return RedirectToAction("PositionList");

            await _positionService.DeletePositionAsync(position);

            //activity log
            await _customerActivityService.InsertActivityAsync("DeletePosition",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeletePosition"), position.Id), position);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Position.Deleted"));

            return RedirectToAction("PositionList");
        }

        #endregion

    }
}