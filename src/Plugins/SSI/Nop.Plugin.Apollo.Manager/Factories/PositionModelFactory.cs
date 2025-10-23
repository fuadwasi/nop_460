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
using Nop.Plugin.Apollo.Manager.Models.Positions;
using Nop.Plugin.Apollo.Manager.Services;
using Nop.Plugin.Apollo.Manager.Settings;
using System.Collections.Generic;

namespace Nop.Plugin.Apollo.Manager.Factories
{
    /// <summary>
    /// Represents the position factory implementation
    /// </summary>
    public partial class PositionModelFactory : IPositionModelFactory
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
        private readonly IPositionService _positionService;
        private readonly ApolloManagerSettings _apolloManagerSettings;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly ShippingSettings _shippingSettings;
        private readonly IWorkContext _workContext;
        private readonly IEntityGroupService _entityGroupService;

        #endregion

        #region Ctor

        public PositionModelFactory(IAddressService addressService,
            IBaseAdminModelFactory baseAdminModelFactory,
            ICountryService countryService,
            IDateRangeService dateRangeService,
            ILocalizationService localizationService,
            ILocalizedModelFactory localizedModelFactory,
            IPickupPluginManager pickupPluginManager,
            IShippingPluginManager shippingPluginManager,
            IShippingService shippingService,
            IApolloManagerService apolloManagerService,
            IPositionService positionService,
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
            _positionService = positionService;
            _apolloManagerSettings = apolloManagerSettings;
            _stateProvinceService = stateProvinceService;
            _shippingSettings = shippingSettings;
            _workContext = workContext;
            _entityGroupService = entityGroupService;
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Prepare available positions
        /// </summary>
        /// <param name="items">Position items</param>
        /// <param name="withSpecialDefaultItem">Whether to insert the first special item for the default value</param>
        /// <param name="defaultItemText">Default item text; pass null to use default value of the default item text</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task PreparePositionsAsync(IList<SelectListItem> items, bool showAllCompany = false)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            //prepare available countries
            var availablePositions = await _positionService.GetAllPositionsAsync(showHidden: false, showAllCompany);
            foreach (var position in availablePositions)
            {
                items.Add(new SelectListItem { Value = position.Id.ToString(), Text = position.Name });
            }

            //insert special item for the default value
            await _apolloManagerService.PrepareDefaultItemAsync(items, true, "Plugins.Apollo.Manager.Customers.SelectPosition");
        }

        #endregion

        #region Position

        /// <summary>
        /// Prepare position model
        /// </summary>
        /// <param name="model">Position model</param>
        /// <param name="position">Position</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Position model
        /// </returns> 
        public virtual PositionModel PreparePositionModelAsync(PositionModel model, Position position, bool excludeProperties = false)
        {
            if (position != null)
            {
                //fill in model values from the entity
                if (model == null)
                {
                    model = position.ToModel<PositionModel>();
                }
            }

            return model;
        }

        /// <summary>
        /// Prepare position search model
        /// </summary>
        /// <param name="searchModel">Position search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Position search model
        /// </returns> 
        public virtual async Task<PositionSearchModel> PreparePositionSearchModelAsync(PositionSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //prepare page parameters
            searchModel.SetGridPageSize();

            searchModel.CustomerId = await _entityGroupService.GetActiveVendorScopeAsync();
            searchModel.Active = true;

            return searchModel;
        }

        public virtual async Task<PositionListModel> PreparePositionListModelAsync(PositionSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            var positions = (await _positionService.GetAllPositionsAsync(searchModel)).ToPagedList(searchModel); 

            //prepare list model
            var model = await new PositionListModel().PrepareToGridAsync(searchModel, positions, () =>
            {
                return positions.SelectAwait(async position =>
                {
                    //fill in model values from the entity

                    var positionModel = PreparePositionModelAsync(null, position, false);

                    string companyName = await _entityGroupService.GetCompanyNameForEntityGroupAsync(position);
                    positionModel.CompanyName = companyName;

                    return positionModel;
                });
            });

            return model;
        }

        #endregion

    }
}