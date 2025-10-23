using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Discounts;
using Nop.Data;
using Nop.Services.Customers;
using Nop.Services.Discounts;
using Nop.Services.Localization;
using Nop.Services.Security;
using Nop.Services.Stores;

using Nop.Plugin.Apollo.Manager.Data;
using Nop.Plugin.Apollo.Manager.Models.CategoryCustomerRole;
using Nop.Core.Domain.Vendors;

namespace Nop.Plugin.Apollo.Manager.Services
{
    /// <summary>
    /// CategoryCustomerRole service
    /// </summary>
    public partial class CategoryCustomerRoleService : ICategoryCustomerRoleService
    {
        #region Fields

        private readonly IAclService _aclService;
        private readonly ICustomerService _customerService;
        private readonly ILocalizationService _localizationService;
        private readonly IRepository<CategoryCustomerRole> _categoryCustomerRoleRepository;
        private readonly IRepository<Category> _categoryRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<CustomerRole> _customerRoleRepository;
        private readonly IStaticCacheManager _staticCacheManager;
        private readonly IStoreContext _storeContext;
        private readonly IStoreMappingService _storeMappingService;
        private readonly IWorkContext _workContext;
        private readonly IEntityGroupService _entityGroupService;

        #endregion

        #region Ctor

        public CategoryCustomerRoleService(
            IAclService aclService,
            ICustomerService customerService,
            ILocalizationService localizationService,
            IRepository<CategoryCustomerRole> categoryCustomerRoleRepository,
            IRepository<Category> categoryRepository,
            IRepository<Product> productRepository,
            IRepository<CustomerRole> customerRoleRepository,
            IStaticCacheManager staticCacheManager,
            IStoreContext storeContext,
            IStoreMappingService storeMappingService,
            IWorkContext workContext,
            IEntityGroupService entityGroupService)
        {
            _aclService = aclService;
            _customerService = customerService;
            _localizationService = localizationService;
            _categoryCustomerRoleRepository = categoryCustomerRoleRepository;
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
            _customerRoleRepository = customerRoleRepository;
            _staticCacheManager = staticCacheManager;
            _storeContext = storeContext;
            _storeMappingService = storeMappingService;
            _workContext = workContext;
            _entityGroupService = entityGroupService;   
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Gets a product category customer role mapping collection
        /// </summary>
        /// <param name="productId">Product identifier</param>
        /// <param name="storeId">Store identifier (used in multi-store environment). "showHidden" parameter should also be "true"</param>
        /// <param name="showHidden"> A value indicating whether to show hidden records</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the product categoryCustomerRole mapping collection
        /// </returns>
        protected virtual async Task<IList<CategoryCustomerRole>> GetCategoryCustomerRoleByProductIdAsync(int productId, int storeId,
            bool showHidden = false)
        {
            if (productId == 0)
                return new List<CategoryCustomerRole>();

            var customer = await _workContext.GetCurrentCustomerAsync();
            var customerRoleIds = await _customerService.GetCustomerRoleIdsAsync(customer);

            return await _categoryCustomerRoleRepository.GetAllAsync(async query =>
            {
                if (!showHidden)
                {
                    var categoriesQuery = _categoryCustomerRoleRepository.Table.Where(c => c.Active);

                    query = query.Where(pc => categoriesQuery.Any(c => !c.Active && c.Id == pc.CustomerRoleId));
                }

                return query.Where(pc => pc.CategoryId == productId);

            }, cache => _staticCacheManager.PrepareKeyForDefaultCache(ApolloManagerDefaults.CategoryCustomerRoleByProductCacheKey,
                productId, showHidden, customerRoleIds, storeId));
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets all category customer roles
        /// </summary>
        /// <param name="searchModel">CategoryCustomerRole search model</param>
        /// <param name="categories">Categories list</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of category customer roles
        /// </returns>
        public virtual async Task<IList<CategoryCustomerRole>> GetAllCategoryCustomerRolesAsync(CategoryCustomerRoleSearchModel searchModel, IList<Category> categories)
        {
            int customerId = await _entityGroupService.GetActiveCustomerScopeAsync();

            var allCcategoryCustomerRoles = new List<CategoryCustomerRole>();

            foreach (var category in categories)
            {
                var categoryCustomerRoles = GetAllCategoryCustomerRoles(category.Id, customerId,
                    overridePublished: searchModel.SearchPublishedId == 0 ? null : (bool?)(searchModel.SearchPublishedId == 1));

                if (categoryCustomerRoles != null)
                    allCcategoryCustomerRoles.AddRange(categoryCustomerRoles);
            }

            return allCcategoryCustomerRoles.ToList();
        }

        /// <summary>
        /// Gets all category customer roles list
        /// </summary>
        /// <param name="categoryId">Category identifier</param>
        /// <param name="customerId">Customer identifier</param>
        /// <param name="customerRoleId">CustomerRole identifier</param>
        /// <param name="showHidden">A value indicating whether to show hidden records</param>
        /// <param name="overridePublished">
        /// null - process "Published" property according to "showHidden" parameter
        /// true - load only "Published" products
        /// false - load only "Unpublished" products
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the category customer roles
        /// </returns>
        public virtual IList<CategoryCustomerRole> GetAllCategoryCustomerRoles(int categoryId = 0, 
            int customerId = 0, int customerRoleId = 0,
            bool showHidden = false, bool? overridePublished = null)
        {

            var query = from entity in _categoryCustomerRoleRepository.Table
                        where (categoryId == 0 || entity.CategoryId == categoryId) &&
                              (customerId == 0 || entity.CustomerId == customerId) &&
                              (customerRoleId == 0 || entity.CustomerRoleId == customerRoleId)
                        select entity;

            if (!showHidden)
                query = query.Where(c => c.Active);
            else if (overridePublished.HasValue)
                query = query.Where(c => c.Active == overridePublished.Value);

            return query.ToList();
        }

        /// <summary>
        /// Gets all category customer roles as a paged list
        /// </summary>
        /// <param name="categoryId">Category identifier</param>
        /// <param name="customerId">Customer identifier</param>
        /// <param name="customerRoleId">CustomerRole identifier</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="showHidden">A value indicating whether to show hidden records</param>
        /// <param name="overridePublished">
        /// null - process "Published" property according to "showHidden" parameter
        /// true - load only "Published" products
        /// false - load only "Unpublished" products
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the category customer roles
        /// </returns>
        public virtual async Task<IPagedList<CategoryCustomerRole>> GetAllCategoryCustomerRolesAsync(int categoryId, int customerId, int customerRoleId,
            int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false, bool? overridePublished = null)
        {

            var categoryCustomerRole = await _categoryCustomerRoleRepository.GetAllAsync(async query =>
            {
                if (!showHidden)
                    query = query.Where(c => c.Active);
                else if (overridePublished.HasValue)
                    query = query.Where(c => c.Active == overridePublished.Value);

                query = from entity in _categoryCustomerRoleRepository.Table
                        where (categoryId == 0 || entity.CategoryId == categoryId) &&
                              (customerId == 0 || entity.CustomerId == customerId) &&
                              (customerRoleId == 0 || entity.CustomerRoleId == customerRoleId)
                        select entity;

                return query.OrderBy(c => c.CategoryId).ThenBy(c => c.CustomerId).ThenBy(c => c.CustomerRoleId);
            });

            //paging
            return new PagedList<CategoryCustomerRole>(categoryCustomerRole, pageIndex, pageSize);
        }

        /// <summary>
        /// Delete category customer role
        /// </summary>
        /// <param name="categoryCustomerRole">CategoryCustomerRole</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task DeleteCategoryCustomerRoleAsync(CategoryCustomerRole categoryCustomerRole)
        {
            await _categoryCustomerRoleRepository.DeleteAsync(categoryCustomerRole);
        }

        /// <summary>
        /// Delete category customer roles
        /// </summary>
        /// <param name="categoryCustomerRoles">CategoryCustomerRoles</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task DeleteCategoryCustomerRolesAsync(IList<CategoryCustomerRole> categoryCustomerRoles)
        {
            if (categoryCustomerRoles == null)
                throw new ArgumentNullException(nameof(categoryCustomerRoles));

            foreach (var categoryCustomerRole in categoryCustomerRoles)
                await DeleteCategoryCustomerRoleAsync(categoryCustomerRole);
        }

        /// <summary>
        /// Gets a categoryCustomerRole
        /// </summary>
        /// <param name="categoryCustomerRoleId">CategoryCustomerRole identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the categoryCustomerRole
        /// </returns>
        public virtual async Task<CategoryCustomerRole> GetCategoryCustomerRoleByIdAsync(int categoryCustomerRoleId)
        {
            return await _categoryCustomerRoleRepository.GetByIdAsync(categoryCustomerRoleId, cache => default);
        }

        /// <summary>
        /// Inserts categoryCustomerRole
        /// </summary>
        /// <param name="categoryCustomerRole">CategoryCustomerRole</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task InsertCategoryCustomerRoleAsync(CategoryCustomerRole categoryCustomerRole)
        {
            await _categoryCustomerRoleRepository.InsertAsync(categoryCustomerRole);
        }

        /// <summary>
        /// Updates the categoryCustomerRole
        /// </summary>
        /// <param name="categoryCustomerRole">CategoryCustomerRole</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task UpdateCategoryCustomerRoleAsync(CategoryCustomerRole categoryCustomerRole)
        {
            if (categoryCustomerRole == null)
                throw new ArgumentNullException(nameof(categoryCustomerRole));

            await _categoryCustomerRoleRepository.UpdateAsync(categoryCustomerRole);
        }

        /// <summary>
        /// Gets categories by identifier
        /// </summary>
        /// <param name="categoryCustomerRoleIds">CategoryCustomerRole identifiers</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the categories
        /// </returns>
        public virtual async Task<IList<CategoryCustomerRole>> GetCategoryCustomerRoleByIdsAsync(int[] categoryCustomerRoleIds)
        {
            return await _categoryCustomerRoleRepository.GetByIdsAsync(categoryCustomerRoleIds, includeDeleted: false);
        }

        #endregion
    }
}