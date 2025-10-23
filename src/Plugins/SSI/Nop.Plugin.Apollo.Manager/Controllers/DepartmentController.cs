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
using Nop.Plugin.Apollo.Manager.Models.Departments;
using Nop.Plugin.Apollo.Manager.Services;
using Nop.Plugin.Apollo.Manager.Factories;
using Nop.Plugin.Apollo.Manager.Settings;

namespace Nop.Plugin.Apollo.Manager.Controllers
{
    [AuthorizeAdmin]
    [Area(AreaNames.Admin)]
    public class DepartmentController : BasePluginController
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
        private readonly IDepartmentService _departmentService;
        private readonly IDepartmentModelFactory _departmentModelFactory;
        private readonly IAddressService _addressService;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly INotificationService _notificationService;
        private readonly IShippingPluginManager _shippingPluginManager;

        #endregion

        #region Ctor

        public DepartmentController(CurrencySettings currencySettings,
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
            IDepartmentService departmentService,
            IDepartmentModelFactory departmentModelFactory,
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
            _departmentService = departmentService;
            _departmentModelFactory = departmentModelFactory;
            _addressService = addressService;
            _customerActivityService = customerActivityService;
            _notificationService = notificationService;
            _shippingPluginManager = shippingPluginManager;
        }

        #endregion

        #region Departments

        public virtual async Task<IActionResult> DepartmentList()
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //prepare model
            var model = await _departmentModelFactory.PrepareDepartmentSearchModelAsync(new DepartmentSearchModel());

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Department/Departments.cshtml", model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> DepartmentList(DepartmentSearchModel searchModel)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _departmentModelFactory.PrepareDepartmentListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> CreateDepartment()
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //prepare model
            var model = _departmentModelFactory.PrepareDepartmentModelAsync(new DepartmentModel(), null);

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Department/CreateDepartment.cshtml", model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> CreateDepartment(DepartmentModel model, bool continueEditing)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            if (ModelState.IsValid)
            {

                var department = model.ToEntity<Department>();

                await _departmentService.InsertDepartmentAsync(department);

                //activity log
                await _customerActivityService.InsertActivityAsync("AddNewDepartment",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewDepartment"), department.Id), department);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Department.Added"));

                return continueEditing ? RedirectToAction("EditDepartment", new { id = department.Id }) : RedirectToAction("DepartmentList");
            }

            //prepare model
            model = _departmentModelFactory.PrepareDepartmentModelAsync(model, null, true);

            //if we got this far, something failed, redisplay form
            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Department/CreateDepartment.cshtml", model);
        }

        public virtual async Task<IActionResult> EditDepartment(int id)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //try to get a department with the specified id
            var department = await _departmentService.GetDepartmentByIdAsync(id);
            if (department == null)
                return RedirectToAction("DepartmentList");

            //prepare model
            var model = _departmentModelFactory.PrepareDepartmentModelAsync(null, department);

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Department/EditDepartment.cshtml", model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> EditDepartment(DepartmentModel model, bool continueEditing)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //try to get a department with the specified id
            var department = await _departmentService.GetDepartmentByIdAsync(model.Id);
            if (department == null)
                return RedirectToAction("DepartmentList");

            if (ModelState.IsValid)
            {
                //fill entity from model
                department.Name = model.Name;
                department.Description = model.Description;

                department.Active = model.Active;

                await _departmentService.UpdateDepartmentAsync(department);

                //activity log
                await _customerActivityService.InsertActivityAsync("EditDepartment",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.EditDepartment"), department.Id), department);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Department.Updated"));

                return continueEditing ? RedirectToAction("EditDepartment", department.Id) : RedirectToAction("DepartmentList");
            }

            //prepare model
            model = _departmentModelFactory.PrepareDepartmentModelAsync(model, department, true);

            //if we got this far, something failed, redisplay form
            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Department/EditDepartment.cshtml", model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeleteDepartment(int id)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //try to get a department with the specified id
            var department = await _departmentService.GetDepartmentByIdAsync(id);
            if (department == null)
                return RedirectToAction("DepartmentList");

            await _departmentService.DeleteDepartmentAsync(department);

            //activity log
            await _customerActivityService.InsertActivityAsync("DeleteDepartment",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteDepartment"), department.Id), department);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Department.Deleted"));

            return RedirectToAction("DepartmentList");
        }

        #endregion

    }
}