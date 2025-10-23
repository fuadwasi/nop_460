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
using Nop.Plugin.Apollo.Manager.Models.PaymentTerms;
using Nop.Plugin.Apollo.Manager.Services;
using Nop.Plugin.Apollo.Manager.Settings;
using System.Collections.Generic;

namespace Nop.Plugin.Apollo.Manager.Factories
{
    /// <summary>
    /// Represents the shipping model factory implementation
    /// </summary>
    public partial class PaymentTermsModelFactory : IPaymentTermsModelFactory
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
        private readonly IPaymentTermsService _paymentTermsService;
        private readonly ApolloManagerSettings _apolloManagerSettings;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly ShippingSettings _shippingSettings;
        private readonly IWorkContext _workContext;
        private readonly IEntityGroupService _entityGroupService;

        #endregion

        #region Ctor

        public PaymentTermsModelFactory(IAddressService addressService,
            IBaseAdminModelFactory baseAdminModelFactory,
            ICountryService countryService,
            IDateRangeService dateRangeService,
            ILocalizationService localizationService,
            ILocalizedModelFactory localizedModelFactory,
            IPickupPluginManager pickupPluginManager,
            IShippingPluginManager shippingPluginManager,
            IShippingService shippingService,
            IApolloManagerService apolloManagerService,
            IPaymentTermsService paymentTermsService,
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
            _paymentTermsService = paymentTermsService;
            _apolloManagerSettings = apolloManagerSettings;
            _stateProvinceService = stateProvinceService;
            _shippingSettings = shippingSettings;
            _workContext = workContext;
            _entityGroupService = entityGroupService;
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Prepare available payment terms
        /// </summary>
        /// <param name="items">PaymentTerms items</param>
        /// <param name="withSpecialDefaultItem">Whether to insert the first special item for the default value</param>
        /// <param name="defaultItemText">Default item text; pass null to use default value of the default item text</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task PreparePaymentTermsAsync(IList<SelectListItem> items, bool showAllCompany = false)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            //prepare available countries
            var availablePaymentTerms = await _paymentTermsService.GetAllPaymentTermsAsync(showHidden: false, showAllCompany);
            foreach (var paymentTerms in availablePaymentTerms)
            {
                items.Add(new SelectListItem { Value = paymentTerms.Id.ToString(), Text = paymentTerms.Name });
            }

            //insert special item for the default value
            await _apolloManagerService.PrepareDefaultItemAsync(items, true, "Plugins.Apollo.Manager.Company.SelectPaymentTerms");
        }

        #endregion

        #region PaymentTerms

        /// <summary>
        /// Prepare payment terms model
        /// </summary>
        /// <param name="model">PaymentTerms model</param>
        /// <param name="paymentTerms">PaymentTerms</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the PaymentTerms model
        /// </returns> 
        public virtual PaymentTermsModel PreparePaymentTermsModelAsync(PaymentTermsModel model, PaymentTerms paymentTerms, bool excludeProperties = false)
        {
            if (paymentTerms != null)
            {
                //fill in model values from the entity
                if (model == null)
                {
                    model = paymentTerms.ToModel<PaymentTermsModel>();
                }
            }

            return model;
        }

        /// <summary>
        /// Prepare paymentTerms search model
        /// </summary>
        /// <param name="searchModel">PaymentTerms search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the PaymentTerms search model
        /// </returns> 
        public virtual async Task<PaymentTermsSearchModel> PreparePaymentTermsSearchModelAsync(PaymentTermsSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //prepare page parameters
            searchModel.SetGridPageSize();

            searchModel.CustomerId = await _entityGroupService.GetActiveVendorScopeAsync();
            searchModel.Active = true;

            return searchModel;
        }

        public virtual async Task<PaymentTermsListModel> PreparePaymentTermsListModelAsync(PaymentTermsSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            var paymentTerms = (await _paymentTermsService.GetAllPaymentTermsAsync(searchModel)).ToPagedList(searchModel); 

            //prepare list model
            var model = await new PaymentTermsListModel().PrepareToGridAsync(searchModel, paymentTerms, () =>
            {
                return paymentTerms.SelectAwait(async paymentTerms =>
                {
                    //fill in model values from the entity

                    var paymentTermsModel = PreparePaymentTermsModelAsync(null, paymentTerms, false);

                    string companyName = await _entityGroupService.GetCompanyNameForEntityGroupAsync(paymentTerms);
                    paymentTermsModel.CompanyName = companyName;

                    return paymentTermsModel;
                });
            });

            return model;
        }

        #endregion

    }
}