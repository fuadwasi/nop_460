using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Forums;
using Nop.Core.Domain.Gdpr;
using Nop.Core.Domain.Media;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Security;
using Nop.Core.Domain.Tax;
using Nop.Core.Domain.Vendors;
using Nop.Services.Authentication.External;
using Nop.Services.Authentication.MultiFactor;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Gdpr;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Seo;
using Nop.Services.Stores;
using Nop.Web.Models.Customer;
using Nop.Web.Factories;

using Nop.Plugin.Apollo.Manager.Services;
using Nop.Plugin.Apollo.Manager.Models.Customers;

namespace Nop.Plugin.Apollo.Manager.Factories
{
    /// <summary>
    /// Represents the customer model factory
    /// </summary>
    public partial class CustomCustomerModelFactory : CustomerModelFactory
    {

        #region Fields

        private readonly AddressSettings _addressSettings;
        private readonly CaptchaSettings _captchaSettings;
        private readonly CatalogSettings _catalogSettings;
        private readonly CommonSettings _commonSettings;
        private readonly CustomerSettings _customerSettings;
        private readonly DateTimeSettings _dateTimeSettings;
        private readonly ExternalAuthenticationSettings _externalAuthenticationSettings;
        private readonly ForumSettings _forumSettings;
        private readonly GdprSettings _gdprSettings;
        private readonly IAddressModelFactory _addressModelFactory;
        private readonly IAuthenticationPluginManager _authenticationPluginManager;
        private readonly ICountryService _countryService;
        private readonly ICustomerAttributeParser _customerAttributeParser;
        private readonly ICustomerAttributeService _customerAttributeService;
        private readonly ICustomerService _customerService;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IExternalAuthenticationService _externalAuthenticationService;
        private readonly IGdprService _gdprService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly ILocalizationService _localizationService;
        private readonly IMultiFactorAuthenticationPluginManager _multiFactorAuthenticationPluginManager;
        private readonly INewsLetterSubscriptionService _newsLetterSubscriptionService;
        private readonly IOrderService _orderService;
        private readonly IPictureService _pictureService;
        private readonly IProductService _productService;
        private readonly IReturnRequestService _returnRequestService;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly IStoreContext _storeContext;
        private readonly IStoreMappingService _storeMappingService;
        private readonly IUrlRecordService _urlRecordService;
        private readonly IWorkContext _workContext;
        private readonly MediaSettings _mediaSettings;
        private readonly OrderSettings _orderSettings;
        private readonly RewardPointsSettings _rewardPointsSettings;
        private readonly SecuritySettings _securitySettings;
        private readonly TaxSettings _taxSettings;
        private readonly VendorSettings _vendorSettings;
        private readonly IEntityGroupService _entityGroupService;
        private readonly ICompanyAttributeParser _companyAttributeParser;
        private readonly ICompanyAttributeService _companyAttributeService;

        #endregion

        #region Ctor

        public CustomCustomerModelFactory(AddressSettings addressSettings,
            CaptchaSettings captchaSettings,
            CatalogSettings catalogSettings,
            CommonSettings commonSettings,
            CustomerSettings customerSettings,
            DateTimeSettings dateTimeSettings,
            ExternalAuthenticationSettings externalAuthenticationSettings,
            ForumSettings forumSettings,
            GdprSettings gdprSettings,
            IAddressModelFactory addressModelFactory,
            IAuthenticationPluginManager authenticationPluginManager,
            ICountryService countryService,
            ICustomerAttributeParser customerAttributeParser,
            ICustomerAttributeService customerAttributeService,
            ICustomerService customerService,
            IDateTimeHelper dateTimeHelper,
            IExternalAuthenticationService externalAuthenticationService,
            IGdprService gdprService,
            IGenericAttributeService genericAttributeService,
            ILocalizationService localizationService,
            IMultiFactorAuthenticationPluginManager multiFactorAuthenticationPluginManager,
            INewsLetterSubscriptionService newsLetterSubscriptionService,
            IOrderService orderService,
            IPictureService pictureService,
            IProductService productService,
            IReturnRequestService returnRequestService,
            IStateProvinceService stateProvinceService,
            IStoreContext storeContext,
            IStoreMappingService storeMappingService,
            IUrlRecordService urlRecordService,
            IWorkContext workContext,
            MediaSettings mediaSettings,
            OrderSettings orderSettings,
            RewardPointsSettings rewardPointsSettings,
            SecuritySettings securitySettings,
            TaxSettings taxSettings,
            VendorSettings vendorSettings,
            IEntityGroupService entityGroupService,
            ICompanyAttributeParser companyAttributeParser,
            ICompanyAttributeService companyAttributeService) : base(addressSettings,
                captchaSettings,
                catalogSettings,
                commonSettings,
                customerSettings,
                dateTimeSettings,
                externalAuthenticationSettings,
                forumSettings,
                gdprSettings,
                addressModelFactory,
                authenticationPluginManager,
                countryService,
                customerAttributeParser,
                customerAttributeService,
                customerService,
                dateTimeHelper,
                externalAuthenticationService,
                gdprService,
                genericAttributeService,
                localizationService,
                multiFactorAuthenticationPluginManager,
                newsLetterSubscriptionService,
                orderService,
                pictureService,
                productService,
                returnRequestService,
                stateProvinceService,
                storeContext,
                storeMappingService,
                urlRecordService,
                workContext,
                mediaSettings,
                orderSettings,
                rewardPointsSettings,
                securitySettings,
                taxSettings,
                vendorSettings)
        {
            _addressSettings = addressSettings;
            _captchaSettings = captchaSettings;
            _catalogSettings = catalogSettings;
            _commonSettings = commonSettings;
            _customerSettings = customerSettings;
            _dateTimeSettings = dateTimeSettings;
            _externalAuthenticationService = externalAuthenticationService;
            _externalAuthenticationSettings = externalAuthenticationSettings;
            _forumSettings = forumSettings;
            _gdprSettings = gdprSettings;
            _addressModelFactory = addressModelFactory;
            _authenticationPluginManager = authenticationPluginManager;
            _countryService = countryService;
            _customerAttributeParser = customerAttributeParser;
            _customerAttributeService = customerAttributeService;
            _customerService = customerService;
            _dateTimeHelper = dateTimeHelper;
            _gdprService = gdprService;
            _genericAttributeService = genericAttributeService;
            _localizationService = localizationService;
            _multiFactorAuthenticationPluginManager = multiFactorAuthenticationPluginManager;
            _newsLetterSubscriptionService = newsLetterSubscriptionService;
            _orderService = orderService;
            _pictureService = pictureService;
            _productService = productService;
            _returnRequestService = returnRequestService;
            _stateProvinceService = stateProvinceService;
            _storeContext = storeContext;
            _storeMappingService = storeMappingService;
            _urlRecordService = urlRecordService;
            _workContext = workContext;
            _mediaSettings = mediaSettings;
            _orderSettings = orderSettings;
            _rewardPointsSettings = rewardPointsSettings;
            _securitySettings = securitySettings;
            _taxSettings = taxSettings;
            _vendorSettings = vendorSettings;
            _entityGroupService = entityGroupService;
            _companyAttributeParser = companyAttributeParser;
            _companyAttributeService = companyAttributeService;
        }

        #endregion

        #region Utilities

        #endregion

        #region Methods

        /// <summary>
        /// Prepare the custom customer attribute models
        /// </summary>
        /// <param name="customer">Customer</param>
        /// <param name="overrideAttributesXml">Overridden customer attributes in XML format; pass null to use CustomCustomerAttributes of customer</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of the customer attribute model
        /// </returns>
        public override async Task<IList<CustomerAttributeModel>> PrepareCustomCustomerAttributesAsync(Customer customer, string overrideAttributesXml = "")
        {
            var customerAttributeModel = new List<CustomerAttributeModel>();

            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            bool isCompany = _entityGroupService.CustomerIsCompany(customer);

            if (!isCompany)
            {
                var result = new List<CustomerAttributeModel>();

                var customerAttributes = await _customerAttributeService.GetAllCustomerAttributesAsync();
                foreach (var attribute in customerAttributes)
                {
                    var attributeModel = new CustomerAttributeModel
                    {
                        Id = attribute.Id,
                        Name = await _localizationService.GetLocalizedAsync(attribute, x => x.Name),
                        IsRequired = attribute.IsRequired,
                        AttributeControlType = attribute.AttributeControlType,
                    };

                    if (attribute.ShouldHaveValues())
                    {
                        //values
                        var attributeValues = await _customerAttributeService.GetCustomerAttributeValuesAsync(attribute.Id);
                        foreach (var attributeValue in attributeValues)
                        {
                            var valueModel = new CustomerAttributeValueModel
                            {
                                Id = attributeValue.Id,
                                Name = await _localizationService.GetLocalizedAsync(attributeValue, x => x.Name),
                                IsPreSelected = attributeValue.IsPreSelected
                            };
                            attributeModel.Values.Add(valueModel);
                        }
                    }

                    //set already selected attributes
                    var selectedAttributesXml = !string.IsNullOrEmpty(overrideAttributesXml) ?
                        overrideAttributesXml :
                        await _genericAttributeService.GetAttributeAsync<string>(customer, NopCustomerDefaults.CustomCustomerAttributes);
                    switch (attribute.AttributeControlType)
                    {
                        case AttributeControlType.DropdownList:
                        case AttributeControlType.RadioList:
                        case AttributeControlType.Checkboxes:
                            {
                                if (!string.IsNullOrEmpty(selectedAttributesXml))
                                {
                                    if (!_customerAttributeParser.ParseValues(selectedAttributesXml, attribute.Id).Any())
                                        break;

                                    //clear default selection                                
                                    foreach (var item in attributeModel.Values)
                                        item.IsPreSelected = false;

                                    //select new values
                                    var selectedValues = await _customerAttributeParser.ParseCustomerAttributeValuesAsync(selectedAttributesXml);
                                    foreach (var attributeValue in selectedValues)
                                        foreach (var item in attributeModel.Values)
                                            if (attributeValue.Id == item.Id)
                                                item.IsPreSelected = true;
                                }
                            }
                            break;
                        case AttributeControlType.ReadonlyCheckboxes:
                            {
                                //do nothing
                                //values are already pre-set
                            }
                            break;
                        case AttributeControlType.TextBox:
                        case AttributeControlType.MultilineTextbox:
                            {
                                if (!string.IsNullOrEmpty(selectedAttributesXml))
                                {
                                    var enteredText = _customerAttributeParser.ParseValues(selectedAttributesXml, attribute.Id);
                                    if (enteredText.Any())
                                        attributeModel.DefaultValue = enteredText[0];
                                }
                            }
                            break;
                        case AttributeControlType.ColorSquares:
                        case AttributeControlType.ImageSquares:
                        case AttributeControlType.Datepicker:
                        case AttributeControlType.FileUpload:
                        default:
                            //not supported attribute control types
                            break;
                    }

                    result.Add(attributeModel);
                }

                return result;
            }
            else
            {
                var result = new List<CompanyAttributeModel>();

                var companyAttributes = await _companyAttributeService.GetAllCompanyAttributesAsync();
                foreach (var attribute in companyAttributes)
                {
                    var attributeModel = new CompanyAttributeModel
                    {
                        Id = attribute.Id,
                        Name = await _localizationService.GetLocalizedAsync(attribute, x => x.Name),
                        IsRequired = attribute.IsRequired,
                        AttributeControlType = attribute.AttributeControlType,
                    };

                    if (attribute.ShouldHaveValues())
                    {
                        //values
                        var attributeValues = await _customerAttributeService.GetCustomerAttributeValuesAsync(attribute.Id);
                        foreach (var attributeValue in attributeValues)
                        {
                            var valueModel = new CompanyAttributeValueModel
                            {
                                Id = attributeValue.Id,
                                Name = await _localizationService.GetLocalizedAsync(attributeValue, x => x.Name),
                                IsPreSelected = attributeValue.IsPreSelected
                            };
                            attributeModel.Values.Add(valueModel);
                        }
                    }

                    //set already selected attributes
                    var selectedAttributesXml = !string.IsNullOrEmpty(overrideAttributesXml) ?
                        overrideAttributesXml :
                        await _genericAttributeService.GetAttributeAsync<string>(customer, NopCustomerDefaults.CustomCustomerAttributes);
                    switch (attribute.AttributeControlType)
                    {
                        case AttributeControlType.DropdownList:
                        case AttributeControlType.RadioList:
                        case AttributeControlType.Checkboxes:
                            {
                                if (!string.IsNullOrEmpty(selectedAttributesXml))
                                {
                                    if (!_customerAttributeParser.ParseValues(selectedAttributesXml, attribute.Id).Any())
                                        break;

                                    //clear default selection                                
                                    foreach (var item in attributeModel.Values)
                                        item.IsPreSelected = false;

                                    //select new values
                                    var selectedValues = await _customerAttributeParser.ParseCustomerAttributeValuesAsync(selectedAttributesXml);
                                    foreach (var attributeValue in selectedValues)
                                        foreach (var item in attributeModel.Values)
                                            if (attributeValue.Id == item.Id)
                                                item.IsPreSelected = true;
                                }
                            }
                            break;
                        case AttributeControlType.ReadonlyCheckboxes:
                            {
                                //do nothing
                                //values are already pre-set
                            }
                            break;
                        case AttributeControlType.TextBox:
                        case AttributeControlType.MultilineTextbox:
                            {
                                if (!string.IsNullOrEmpty(selectedAttributesXml))
                                {
                                    var enteredText = _customerAttributeParser.ParseValues(selectedAttributesXml, attribute.Id);
                                    if (enteredText.Any())
                                        attributeModel.DefaultValue = enteredText[0];
                                }
                            }
                            break;
                        case AttributeControlType.ColorSquares:
                        case AttributeControlType.ImageSquares:
                        case AttributeControlType.Datepicker:
                        case AttributeControlType.FileUpload:
                        default:
                            //not supported attribute control types
                            break;
                    }

                    result.Add(attributeModel);
                }

                foreach(var ca in companyAttributes)
                {
                    customerAttributeModel.Add(ca);

                }

                return customerAttributeModel;
            }

        }

        #endregion
    }
}