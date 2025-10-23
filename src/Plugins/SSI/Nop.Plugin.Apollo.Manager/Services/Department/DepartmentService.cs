using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Shipping;
using Nop.Data;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Orders;
using Nop.Services.Shipping.Pickup;

using Nop.Plugin.Apollo.Integrator.Domain;
using Nop.Plugin.Apollo.Manager.Domain.Customers;
using Nop.Plugin.Apollo.Manager.Models.Departments;

namespace Nop.Plugin.Apollo.Manager.Services
{
    /// <summary>
    /// Shipping service
    /// </summary>
    public partial class DepartmentService : IDepartmentService
    {

        #region Fields

        private readonly IStaticCacheManager _staticCacheManager;
        private readonly IAddressService _addressService;
        private readonly ICheckoutAttributeParser _checkoutAttributeParser;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly ILocalizationService _localizationService;
        private readonly ILogger _logger;
        private readonly IPickupPluginManager _pickupPluginManager;
        private readonly IPriceCalculationService _priceCalculationService;
        private readonly IProductAttributeParser _productAttributeParser;
        private readonly IProductService _productService;
        private readonly IRepository<Department> _departmentRepository;
        private readonly IStoreContext _storeContext;
        private readonly ShippingSettings _shippingSettings;
        private readonly ShoppingCartSettings _shoppingCartSettings;
        private readonly IEntityGroupService _entityGroupService;
        private readonly IRepository<EntityGroup> _entityGroupRepository;
        private readonly IWorkContext _workContext;

        #endregion

        #region Ctor

        public DepartmentService(IStaticCacheManager staticCacheManager,
            IAddressService addressService,
            ICheckoutAttributeParser checkoutAttributeParser,
            IGenericAttributeService genericAttributeService,
            ILocalizationService localizationService,
            ILogger logger,
            IPickupPluginManager pickupPluginManager,
            IPriceCalculationService priceCalculationService,
            IProductAttributeParser productAttributeParser,
            IProductService productService,
            IStoreContext storeContext,
            ShippingSettings shippingSettings,
            ShoppingCartSettings shoppingCartSettings,
            IEntityGroupService entityGroupService,
            IWorkContext workContext,
            IRepository<Department> departmentRepository,
            IRepository<EntityGroup> entityGroupRepository)
        {
            _staticCacheManager = staticCacheManager;
            _addressService = addressService;
            _checkoutAttributeParser = checkoutAttributeParser;
            _genericAttributeService = genericAttributeService;
            _localizationService = localizationService;
            _logger = logger;
            _pickupPluginManager = pickupPluginManager;
            _priceCalculationService = priceCalculationService;
            _productAttributeParser = productAttributeParser;
            _productService = productService;
            _storeContext = storeContext;
            _shippingSettings = shippingSettings;
            _shoppingCartSettings = shoppingCartSettings;
            _entityGroupService = entityGroupService;
            _workContext = workContext;
            _departmentRepository = departmentRepository;
            _entityGroupRepository = entityGroupRepository;
        }

        #endregion

        #region Utilities

        #endregion

        #region Methods

        #region Departments

        /// <summary>
        /// Gets a department
        /// </summary>
        /// <param name="departmentId">The department identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the department
        /// </returns>
        public async Task<Department> GetDepartmentByIdAsync(int departmentId)
        {
            var key = _staticCacheManager.PrepareKeyForDefaultCache(ApolloManagerDefaults.DepartmentsByIdCacheKey, departmentId);

            return await _departmentRepository.GetByIdAsync(departmentId, cache => default);
        }


        /// <summary>
        /// Gets a department by name
        /// </summary>
        /// <param name="departmentId">The department identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the department
        /// </returns>
        public virtual async Task<Department> GetDepartmentByNameAsync(string name)
        {
            if (string.IsNullOrEmpty(name))
                return null;
            else
                return (await GetAllDepartmentsAsync(true)).Where(c => c.Name.ToLower() == name.ToLower()).FirstOrDefault();
        }

        /// <summary>
        /// Gets all departments
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of departments
        /// </returns>
        public virtual async Task<IList<Department>> GetAllDepartmentsAsync(bool showHidden = false, bool showAllCompany = false)
        {
            int vendorId = await _entityGroupService.GetActiveVendorScopeAsync();
            int customerId = await _entityGroupService.GetActiveCustomerScopeAsync(false);

            var cacheKey = _staticCacheManager.PrepareKeyForShortTermCache(ApolloManagerDefaults.DepartmentsByAllKey, customerId, vendorId);

            var query = await _departmentRepository.GetAllAsync(query =>
            {
                return from entity in _departmentRepository.Table
                       orderby entity.Name
                       select entity;
            }, cache => cacheKey);

            if (vendorId != 0 || customerId != 0)
                query = (from entity in query
                         join eg in _entityGroupRepository.Table on entity.Id equals eg.EntityId
                         where (vendorId == 0 || eg.VendorId == vendorId) &&
                               ((customerId == 0 || eg.CustomerId == customerId) || 
                                showAllCompany && eg.CustomerId == 0) &&
                               eg.KeyGroup == "Department"
                         orderby entity.Name
                         select entity).ToList();

            if (!showHidden)
                query = query.Where(entity => entity.Active).ToList();

            return query;

        }

        /// <summary>
        /// Gets all departments
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the paged list of departments
        /// </returns>
        public virtual async Task<IList<Department>> GetAllDepartmentsAsync(DepartmentSearchModel searchModel)
        {
            int vendorId = await _entityGroupService.GetActiveVendorScopeAsync();
            int customerId = await _entityGroupService.GetActiveCustomerScopeAsync();

            var cacheKey = _staticCacheManager.PrepareKeyForShortTermCache(ApolloManagerDefaults.DepartmentsByAllKey, customerId, vendorId);

            var query = await _departmentRepository.GetAllAsync(query =>
            {
                return from entity in _departmentRepository.Table
                       orderby entity.Name
                       select entity;
            }, cache => cacheKey);

            if (vendorId != 0 || customerId != 0)
                query = (from entity in query
                         join eg in _entityGroupRepository.Table on entity.Id equals eg.EntityId
                         where (vendorId == 0 || eg.VendorId == vendorId) &&
                               (customerId == 0 || eg.CustomerId == customerId) &&
                               eg.KeyGroup == "Department"
                         orderby entity.Name
                         select entity).ToList();

            if (searchModel.Active)
                query = query.Where(entity => entity.Active).ToList();

            if (!string.IsNullOrEmpty(searchModel.SearchName))
                query = query.Where(entity => entity.Name.ToLower().Contains(searchModel.SearchName.ToLower())).ToList();

            return query.ToList();
        }

        /// <summary>
        /// Inserts a department
        /// </summary>
        /// <param name="department">Department</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public virtual async Task InsertDepartmentAsync(Department department)
        {
            await _departmentRepository.InsertAsync(department);

            await _staticCacheManager.RemoveByPrefixAsync(ApolloManagerDefaults.DepartmentsByPatternKey);

            //Update entity groups
            await _entityGroupService.CreateOrUpdateEntityGroupingAsync<Department>(department);
        }

        /// <summary>
        /// Updates the department
        /// </summary>
        /// <param name="department">Department</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns>  
        public virtual async Task UpdateDepartmentAsync(Department department)
        {
            await _departmentRepository.UpdateAsync(department);

            await _staticCacheManager.RemoveByPrefixAsync(ApolloManagerDefaults.DepartmentsByPatternKey);

            //Update entity groups
            await _entityGroupService.CreateOrUpdateEntityGroupingAsync<Department>(department);
        }

        /// <summary>
        /// Deletes a department
        /// </summary>
        /// <param name="department">The department</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public virtual async Task DeleteDepartmentAsync(Department department)
        {
            //Get customer scope
            int customerId = await _entityGroupService.GetActiveCustomerScopeAsync();

            //Get vendor scope
            int vendorId = await _entityGroupService.GetActiveVendorScopeAsync();

            //Update entity groups
            await _entityGroupService.DeleteEntityGroupMemberAsync<Department>(department, "Member", customerId, vendorId);

            await _staticCacheManager.RemoveByPrefixAsync(ApolloManagerDefaults.DepartmentsByPatternKey);

            var entityGroups = _entityGroupService.GetAllEntityGroups(_entityGroupService.GetEntityKeyGroup(department), department.Id, "Member", null);
            if (entityGroups.Count == 0)
                await _departmentRepository.DeleteAsync(department);
        }

        #endregion

        #endregion

    }
}