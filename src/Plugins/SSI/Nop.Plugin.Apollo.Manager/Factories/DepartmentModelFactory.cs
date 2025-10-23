using System;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Shipping;
using Nop.Services.Common;
using Nop.Services.Directory;
using Nop.Services.Localization;
using Nop.Services.Shipping;
using Nop.Services.Shipping.Date;
using Nop.Services.Shipping.Pickup;
using Nop.Web.Areas.Admin.Infrastructure.Mapper.Extensions;
using Nop.Web.Areas.Admin.Models.Common;
using Nop.Web.Areas.Admin.Factories;
using Nop.Web.Framework.Factories;
using Nop.Web.Framework.Models.Extensions;

using Nop.Plugin.Apollo.Manager.Domain.Customers;
using Nop.Plugin.Apollo.Manager.Models.Departments;
using Nop.Plugin.Apollo.Manager.Services;
using Nop.Plugin.Apollo.Manager.Settings;
using System.Collections.Generic;

namespace Nop.Plugin.Apollo.Manager.Factories
{
    /// <summary>
    /// Represents the department model factory implementation
    /// </summary>
    public partial class DepartmentModelFactory : IDepartmentModelFactory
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
        private readonly IApolloManagerService _apolloManagerService;
        private readonly IDepartmentService _departmentService;
        private readonly ApolloManagerSettings _apolloManagerSettings;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly ShippingSettings _shippingSettings;
        private readonly IWorkContext _workContext;
        private readonly IEntityGroupService _entityGroupService;

        #endregion

        #region Ctor

        public DepartmentModelFactory(IAddressService addressService,
            IBaseAdminModelFactory baseAdminModelFactory,
            ICountryService countryService,
            IDateRangeService dateRangeService,
            ILocalizationService localizationService,
            ILocalizedModelFactory localizedModelFactory,
            IPickupPluginManager pickupPluginManager,
            IShippingPluginManager shippingPluginManager,
            IShippingService shippingService,
            IApolloManagerService apolloManagerService,
            IDepartmentService departmentService,
            ApolloManagerSettings apolloManagerSettings,
            IStateProvinceService stateProvinceService,
            ShippingSettings shippingSettings,
            IWorkContext workContext,
            IEntityGroupService entityGroupService)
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
            _apolloManagerService = apolloManagerService;
            _departmentService = departmentService;
            _apolloManagerSettings = apolloManagerSettings;
            _stateProvinceService = stateProvinceService;
            _shippingSettings = shippingSettings;
            _workContext = workContext;
            _entityGroupService = entityGroupService;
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
        /// The task result contains the Department address model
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

        /// <summary>
        /// Prepare available departments
        /// </summary>
        /// <param name="items">Department items</param>
        /// <param name="withSpecialDefaultItem">Whether to insert the first special item for the default value</param>
        /// <param name="defaultItemText">Default item text; pass null to use default value of the default item text</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task PrepareDepartmentsAsync(IList<SelectListItem> items, bool showAllCompany = false)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            //prepare available countries
            var availableDepartments = await _departmentService.GetAllDepartmentsAsync(showHidden: false, showAllCompany: true);
            foreach (var department in availableDepartments)
                items.Add(new SelectListItem { Value = department.Id.ToString(), Text = department.Name });

            //insert special item for the default value
            await _apolloManagerService.PrepareDefaultItemAsync(items, true, "Plugins.Apollo.Manager.Customers.SelectDepartment");
        }

        #endregion

        #region Department

        /// <summary>
        /// Prepare department model
        /// </summary>
        /// <param name="model">Department model</param>
        /// <param name="department">Department</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Department model
        /// </returns> 
        public virtual DepartmentModel PrepareDepartmentModelAsync(DepartmentModel model, Department department, bool excludeProperties = false)
        {
            if (department != null)
            {
                //fill in model values from the entity
                if (model == null)
                {
                    model = department.ToModel<DepartmentModel>();
                }
            }

            return model;
        }

        /// <summary>
        /// Prepare department search model
        /// </summary>
        /// <param name="searchModel">Department search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Department search model
        /// </returns> 
        public virtual async Task<DepartmentSearchModel> PrepareDepartmentSearchModelAsync(DepartmentSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //prepare page parameters
            searchModel.SetGridPageSize();

            searchModel.CustomerId = await _entityGroupService.GetActiveVendorScopeAsync();
            searchModel.Active = true;

            return searchModel;
        }

        public virtual async Task<DepartmentListModel> PrepareDepartmentListModelAsync(DepartmentSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            var departments = (await _departmentService.GetAllDepartmentsAsync(searchModel)).ToPagedList(searchModel); 

            //prepare list model
            var model = await new DepartmentListModel().PrepareToGridAsync(searchModel, departments, () =>
            {
                return departments.SelectAwait(async department =>
                {
                    //fill in model values from the entity

                    var departmentModel = PrepareDepartmentModelAsync(null, department, false);

                    string companyName = await _entityGroupService.GetCompanyNameForEntityGroupAsync(department);
                    departmentModel.CompanyName = companyName;

                    return departmentModel;
                });
            });

            return model;
        }

        #endregion

    }
}