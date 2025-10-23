using System;
using System.Linq;
using System.Threading.Tasks;

using Nop.Services.Localization;
using Nop.Web.Areas.Admin.Infrastructure.Mapper.Extensions;
using Nop.Web.Framework.Factories;
using Nop.Web.Framework.Models.Extensions;

using Nop.Plugin.Apollo.Manager.Domain.Company;
using Nop.Plugin.Apollo.Manager.Models.Company;
using Nop.Plugin.Apollo.Manager.Services;
using System.Collections.Generic;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Services.Customers;
using Nop.Services.Common;
using Nop.Web.Models.Customer;

namespace Nop.Plugin.Apollo.Manager.Factories
{
    /// <summary>
    /// Represents the company attribute model factory implementation
    /// </summary>
    public partial class CompanyAttributeModelFactory : ICompanyAttributeModelFactory
    {

        #region Fields

        private readonly ICompanyAttributeService _companyAttributeService;
        private readonly ICompanyAttributeParser _companyAttributeParser;
        private readonly ILocalizationService _localizationService;
        private readonly ILocalizedModelFactory _localizedModelFactory;
        private readonly IGenericAttributeService _genericAttributeService;

        #endregion

        #region Ctor

        public CompanyAttributeModelFactory(ICompanyAttributeService companyAttributeService,
            ICompanyAttributeParser companyAttributeParser,
            ILocalizationService localizationService,
            ILocalizedModelFactory localizedModelFactory,
            IGenericAttributeService genericAttributeService)
        {
            _companyAttributeService = companyAttributeService;
            _companyAttributeParser = companyAttributeParser;
            _localizationService = localizationService;
            _localizedModelFactory = localizedModelFactory;
            _genericAttributeService = genericAttributeService;
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Prepare company attribute value search model
        /// </summary>
        /// <param name="searchModel">Company attribute value search model</param>
        /// <param name="companyAttribute">Company attribute</param>
        /// <returns>Company attribute value search model</returns>
        protected virtual CompanyAttributeValueSearchModel PrepareCompanyAttributeValueSearchModel(CompanyAttributeValueSearchModel searchModel,
            CompanyAttribute companyAttribute)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            if (companyAttribute == null)
                throw new ArgumentNullException(nameof(companyAttribute));

            searchModel.CompanyAttributeId = companyAttribute.Id;

            //prepare page parameters
            searchModel.SetGridPageSize();

            return searchModel;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Prepare company attribute search model
        /// </summary>
        /// <param name="searchModel">Company attribute search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attribute search model
        /// </returns>
        public virtual Task<CompanyAttributeSearchModel> PrepareCompanyAttributeSearchModelAsync(CompanyAttributeSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //prepare page parameters
            searchModel.SetGridPageSize();

            return Task.FromResult(searchModel);
        }

        /// <summary>
        /// Prepare paged company attribute list model
        /// </summary>
        /// <param name="searchModel">Company attribute search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attribute list model
        /// </returns>
        public virtual async Task<CompanyAttributeListModel> PrepareCompanyAttributeListModelAsync(CompanyAttributeSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //get company attributes
            var companyAttributes = (await _companyAttributeService.GetAllCompanyAttributesAsync()).ToPagedList(searchModel);

            //prepare list model
            var model = await new CompanyAttributeListModel().PrepareToGridAsync(searchModel, companyAttributes, () =>
            {
                return companyAttributes.SelectAwait(async attribute =>
                {
                    //fill in model values from the entity
                    var attributeModel = attribute.ToModel<CompanyAttributeModel>();

                    //fill in additional values (not existing in the entity)
                    attributeModel.AttributeControlTypeName = await _localizationService.GetLocalizedEnumAsync(attribute.AttributeControlType);

                    return attributeModel;
                });
            });

            return model;
        }

        /// <summary>
        /// Prepare company attribute model
        /// </summary>
        /// <param name="model">Company attribute model</param>
        /// <param name="companyAttribute">Company attribute</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attribute model
        /// </returns>
        public virtual async Task<CompanyAttributeModel> PrepareCompanyAttributeModelAsync(CompanyAttributeModel model,
            CompanyAttribute companyAttribute, bool excludeProperties = false)
        {
            Func<CompanyAttributeLocalizedModel, int, Task> localizedModelConfiguration = null;

            if (companyAttribute != null)
            {
                //fill in model values from the entity
                model ??= companyAttribute.ToModel<CompanyAttributeModel>();

                //prepare nested search model
                PrepareCompanyAttributeValueSearchModel(model.CompanyAttributeValueSearchModel, companyAttribute);

                //define localized model configuration action
                localizedModelConfiguration = async (locale, languageId) =>
                {
                    locale.Name = await _localizationService.GetLocalizedAsync(companyAttribute, entity => entity.Name, languageId, false, false);
                };
            }

            //prepare localized models
            if (!excludeProperties)
                model.Locales = await _localizedModelFactory.PrepareLocalizedModelsAsync(localizedModelConfiguration);

            return model;
        }

        /// <summary>
        /// Prepare paged company attribute value list model
        /// </summary>
        /// <param name="searchModel">Company attribute value search model</param>
        /// <param name="companyAttribute">Company attribute</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attribute value list model
        /// </returns>
        public virtual async Task<CompanyAttributeValueListModel> PrepareCompanyAttributeValueListModelAsync(CompanyAttributeValueSearchModel searchModel,
            CompanyAttribute companyAttribute)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            if (companyAttribute == null)
                throw new ArgumentNullException(nameof(companyAttribute));

            //get company attribute values
            var companyAttributeValues = (await _companyAttributeService
                .GetCompanyAttributeValuesAsync(companyAttribute.Id)).ToPagedList(searchModel);

            //prepare list model
            var model = new CompanyAttributeValueListModel().PrepareToGrid(searchModel, companyAttributeValues, () =>
            {
                //fill in model values from the entity
                return companyAttributeValues.Select(value => value.ToModel<CompanyAttributeValueModel>());
            });

            return model;
        }

        /// <summary>
        /// Prepare company attribute value model
        /// </summary>
        /// <param name="model">Company attribute value model</param>
        /// <param name="companyAttribute">Company attribute</param>
        /// <param name="companyAttributeValue">Company attribute value</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attribute value model
        /// </returns>
        public virtual async Task<CompanyAttributeValueModel> PrepareCompanyAttributeValueModelAsync(CompanyAttributeValueModel model,
            CompanyAttribute companyAttribute, CompanyAttributeValue companyAttributeValue, bool excludeProperties = false)
        {
            if (companyAttribute == null)
                throw new ArgumentNullException(nameof(companyAttribute));

            Func<CompanyAttributeValueLocalizedModel, int, Task> localizedModelConfiguration = null;

            if (companyAttributeValue != null)
            {
                //fill in model values from the entity
                model ??= companyAttributeValue.ToModel<CompanyAttributeValueModel>();

                //define localized model configuration action
                localizedModelConfiguration = async (locale, languageId) =>
                {
                    locale.Name = await _localizationService.GetLocalizedAsync(companyAttributeValue, entity => entity.Name, languageId, false, false);
                };
            }

            model.CompanyAttributeId = companyAttribute.Id;

            //prepare localized models
            if (!excludeProperties)
                model.Locales = await _localizedModelFactory.PrepareLocalizedModelsAsync(localizedModelConfiguration);

            return model;
        }

        /// <summary>
        /// Prepare the custom company attribute models
        /// </summary>
        /// <param name="customer">Customer</param>
        /// <param name="overrideAttributesXml">Overridden customer attributes in XML format; pass null to use CustomCompanyAttributes of customer</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of the customer attribute model
        /// </returns>
        public virtual async Task<IList<CompanyWebAttributeModel>> PrepareCustomCompanyAttributesAsync(Customer customer, string overrideAttributesXml = "")
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            var result = new List<CompanyWebAttributeModel>();

            var customerAttributes = await _companyAttributeService.GetAllCompanyAttributesAsync();
            foreach (var attribute in customerAttributes)
            {
                var attributeModel = new CompanyWebAttributeModel
                {
                    Id = attribute.Id,
                    Name = await _localizationService.GetLocalizedAsync(attribute, x => x.Name),
                    IsRequired = attribute.IsRequired,
                    AttributeControlType = attribute.AttributeControlType,
                };

                if (attribute.ShouldHaveValues())
                {
                    //values
                    var attributeValues = await _companyAttributeService.GetCompanyAttributeValuesAsync(attribute.Id);
                    foreach (var attributeValue in attributeValues)
                    {
                        var valueModel = new CompanyWebAttributeValueModel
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
                    await _genericAttributeService.GetAttributeAsync<string>(customer, ApolloManagerDefaults.CustomCompanyAttributes);
                switch (attribute.AttributeControlType)
                {
                    case AttributeControlType.DropdownList:
                    case AttributeControlType.RadioList:
                    case AttributeControlType.Checkboxes:
                        {
                            if (!string.IsNullOrEmpty(selectedAttributesXml))
                            {
                                if (!_companyAttributeParser.ParseValues(selectedAttributesXml, attribute.Id).Any())
                                    break;

                                //clear default selection                                
                                foreach (var item in attributeModel.Values)
                                    item.IsPreSelected = false;

                                //select new values
                                var selectedValues = await _companyAttributeParser.ParseCompanyAttributeValuesAsync(selectedAttributesXml);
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
                                var enteredText = _companyAttributeParser.ParseValues(selectedAttributesXml, attribute.Id);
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


        #endregion
    }
}