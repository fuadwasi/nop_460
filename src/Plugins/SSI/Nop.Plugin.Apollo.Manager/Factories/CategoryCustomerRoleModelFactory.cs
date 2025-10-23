using System;
using Nop.Web.Framework.Models.Extensions;

using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Directory;
using Nop.Plugin.Apollo.Manager.Models.CategoryCustomerRole;
using Nop.Services.Catalog;
using Nop.Services.Directory;
using Nop.Services.Discounts;
using Nop.Services.Localization;
using Nop.Services.Seo;
using Nop.Web.Areas.Admin.Infrastructure.Mapper.Extensions;
using Nop.Web.Areas.Admin.Factories;
using Nop.Web.Framework.Extensions;
using Nop.Web.Framework.Factories;

using Nop.Plugin.Apollo.Manager.Services;

namespace Nop.Plugin.Apollo.Manager.Factories
{
    /// <summary>
    /// Represents the category customer role model factory implementation
    /// </summary>
    public partial class CategoryCustomerRoleModelFactory : ICategoryCustomerRoleModelFactory
    {

        #region Fields

        private readonly CatalogSettings _catalogSettings;
        private readonly CurrencySettings _currencySettings;
        private readonly ICurrencyService _currencyService;
        private readonly IAclSupportedModelFactory _aclSupportedModelFactory;
        private readonly IBaseAdminModelFactory _baseAdminModelFactory;
        private readonly ICategoryService _categoryService;
        private readonly IDiscountService _discountService;
        private readonly IDiscountSupportedModelFactory _discountSupportedModelFactory;
        private readonly ILocalizationService _localizationService;
        private readonly ILocalizedModelFactory _localizedModelFactory;
        private readonly IProductService _productService;
        private readonly IStoreMappingSupportedModelFactory _storeMappingSupportedModelFactory;
        private readonly IUrlRecordService _urlRecordService;
        private readonly ICategoryCustomerRoleService _categoryCustomerRoleService;
        private readonly IApolloManagerService _apolloManagerService;

        #endregion

        #region Ctor

        public CategoryCustomerRoleModelFactory(CatalogSettings catalogSettings,
            CurrencySettings currencySettings,
            ICurrencyService currencyService,
            IAclSupportedModelFactory aclSupportedModelFactory,
            IBaseAdminModelFactory baseAdminModelFactory,
            ICategoryService categoryService,
            IDiscountService discountService,
            IDiscountSupportedModelFactory discountSupportedModelFactory,
            ILocalizationService localizationService,
            ILocalizedModelFactory localizedModelFactory,
            IProductService productService,
            IStoreMappingSupportedModelFactory storeMappingSupportedModelFactory,
            IUrlRecordService urlRecordService,
            ICategoryCustomerRoleService categoryCustomerRoleService,
            IApolloManagerService apolloManagerService)
        {
            _catalogSettings = catalogSettings;
            _currencySettings = currencySettings;
            _currencyService = currencyService;
            _aclSupportedModelFactory = aclSupportedModelFactory;
            _baseAdminModelFactory = baseAdminModelFactory;
            _categoryService = categoryService;
            _discountService = discountService;
            _discountSupportedModelFactory = discountSupportedModelFactory;
            _localizationService = localizationService;
            _localizedModelFactory = localizedModelFactory;
            _productService = productService;
            _storeMappingSupportedModelFactory = storeMappingSupportedModelFactory;
            _urlRecordService = urlRecordService;
            _categoryCustomerRoleService = categoryCustomerRoleService;
            _apolloManagerService = apolloManagerService;
        }

        #endregion

        #region Utilities

        #endregion

        #region Methods

        /// <summary>
        /// Prepare category customer role search model
        /// </summary>
        /// <param name="searchModel">Category Customer Role search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the category search model
        /// </returns>
        public virtual async Task<CategoryCustomerRoleSearchModel> PrepareCategoryCustomerRoleSearchModelAsync(CategoryCustomerRoleSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //prepare available stores
            await _baseAdminModelFactory.PrepareStoresAsync(searchModel.AvailableStores);

            searchModel.HideStoresList = _catalogSettings.IgnoreStoreLimitations || searchModel.AvailableStores.SelectionIsNotPossible();

            //prepare "published" filter (0 - all; 1 - published only; 2 - unpublished only)
            searchModel.AvailablePublishedOptions.Add(new SelectListItem
            {
                Value = "0",
                Text = await _localizationService.GetResourceAsync("Admin.Catalog.Categories.List.SearchPublished.All")
            });
            searchModel.AvailablePublishedOptions.Add(new SelectListItem
            {
                Value = "1",
                Text = await _localizationService.GetResourceAsync("Admin.Catalog.Categories.List.SearchPublished.PublishedOnly")
            });
            searchModel.AvailablePublishedOptions.Add(new SelectListItem
            {
                Value = "2",
                Text = await _localizationService.GetResourceAsync("Admin.Catalog.Categories.List.SearchPublished.UnpublishedOnly")
            });

            //prepare page parameters
            searchModel.SetGridPageSize();

            return searchModel;
        }

        /// <summary>
        /// Prepare paged category customer role list model
        /// </summary>
        /// <param name="searchModel">Category Customer Role search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the category list model
        /// </returns>
        public virtual async Task<CategoryCustomerRoleListModel> PrepareCategoryCustomerRoleListModelAsync(CategoryCustomerRoleSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));
            //get categories
            var categories = await _categoryService.GetAllCategoriesAsync(categoryName: searchModel.SearchCategoryName,
                showHidden: true,
                storeId: searchModel.SearchStoreId,
                pageIndex: searchModel.Page - 1, pageSize: searchModel.PageSize,
                overridePublished: searchModel.SearchPublishedId == 0 ? null : (bool?)(searchModel.SearchPublishedId == 1));

            var categoryCustomerRoles = (await _categoryCustomerRoleService.GetAllCategoryCustomerRolesAsync(searchModel, categories)).ToPagedList(searchModel);

            //prepare grid model
            var model = await new CategoryCustomerRoleListModel().PrepareToGridAsync(searchModel, categoryCustomerRoles, () =>
            {
                return categoryCustomerRoles.SelectAwait(async categoryCustomerRole =>
                {
                    //fill in model values from the entity
                    var categoryModel = categoryCustomerRole.ToModel<CategoryCustomerRoleModel>();

                    var category = await _categoryService.GetCategoryByIdAsync(categoryModel.Id);
                    if (category != null)
                    {
                        //fill in additional values (not existing in the entity)
                        categoryModel.Breadcrumb = await _categoryService.GetFormattedBreadCrumbAsync(category);
                        categoryModel.SeName = await _urlRecordService.GetSeNameAsync(category, 0, true, false);

                        categoryModel.Company = await _apolloManagerService.GetCompanyNameForCustomerAsync(categoryCustomerRole.CustomerId);
                        categoryModel.CustomerRole = await _apolloManagerService.GetCustomerRoleNameForCustomerAsync(categoryCustomerRole.CustomerId);   

                        return categoryModel;
                    }

                    return null;

                });
            });

            return model;
        }

        /// <summary>
        /// Prepare category customer role model
        /// </summary>
        /// <param name="model">Category Customer Role model</param>
        /// <param name="category">Category</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the category model
        /// </returns>
        public virtual async Task<CategoryCustomerRoleModel> PrepareCategoryCustomerRoleModelAsync(CategoryCustomerRoleModel model, Category category, bool excludeProperties = false)
        {
            if (category != null)
            {
                //fill in model values from the entity
                if (model == null)
                {
                    model = category.ToModel<CategoryCustomerRoleModel>();
                    model.SeName = await _urlRecordService.GetSeNameAsync(category, 0, true, false);
                }
            }

            //set default values for the new model
            if (category == null)
            {
                model.PageSize = _catalogSettings.DefaultCategoryPageSize;
                model.PageSizeOptions = _catalogSettings.DefaultCategoryPageSizeOptions;
                model.Published = true;
                model.IncludeInTopMenu = true;
                model.AllowCustomersToSelectPageSize = true;
                model.PriceRangeFiltering = true;
                model.ManuallyPriceRange = true;
                model.PriceFrom = NopCatalogDefaults.DefaultPriceRangeFrom;
                model.PriceTo = NopCatalogDefaults.DefaultPriceRangeTo;
            }

            model.PrimaryStoreCurrencyCode = (await _currencyService.GetCurrencyByIdAsync(_currencySettings.PrimaryStoreCurrencyId)).CurrencyCode;

            //prepare available category templates
            await _baseAdminModelFactory.PrepareCategoryTemplatesAsync(model.AvailableCategoryTemplates, false);

            //prepare available parent categories
            await _baseAdminModelFactory.PrepareCategoriesAsync(model.AvailableCategories,
                defaultItemText: await _localizationService.GetResourceAsync("Admin.Catalog.Categories.Fields.Parent.None"));

            //prepare model customer roles
            await _aclSupportedModelFactory.PrepareModelCustomerRolesAsync(model, category, excludeProperties);

            //prepare model stores
            await _storeMappingSupportedModelFactory.PrepareModelStoresAsync(model, category, excludeProperties);

            return model;
        }

        #endregion
    }
}