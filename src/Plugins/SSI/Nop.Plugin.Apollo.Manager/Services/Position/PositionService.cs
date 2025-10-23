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
using Nop.Plugin.Apollo.Manager.Models.Positions;

namespace Nop.Plugin.Apollo.Manager.Services
{
    /// <summary>
    /// Shipping service
    /// </summary>
    public partial class PositionService : IPositionService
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
        private readonly IRepository<Position> _positionRepository;
        private readonly IStoreContext _storeContext;
        private readonly ShippingSettings _shippingSettings;
        private readonly ShoppingCartSettings _shoppingCartSettings;
        private readonly IEntityGroupService _entityGroupService;
        private readonly IRepository<EntityGroup> _entityGroupRepository;
        private readonly IWorkContext _workContext;

        #endregion

        #region Ctor

        public PositionService(IStaticCacheManager staticCacheManager,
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
            IRepository<Position> positionRepository,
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
            _positionRepository = positionRepository;
            _entityGroupRepository = entityGroupRepository;
        }

        #endregion

        #region Utilities

        #endregion

        #region Methods

        #region Positions

        /// <summary>
        /// Gets a position
        /// </summary>
        /// <param name="positionId">The position identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the position
        /// </returns>
        public async Task<Position> GetPositionByIdAsync(int positionId)
        {
            var key = _staticCacheManager.PrepareKeyForDefaultCache(ApolloManagerDefaults.PositionsByIdCacheKey, positionId);

            return await _positionRepository.GetByIdAsync(positionId, cache => default);
        }


        /// <summary>
        /// Gets a position by name
        /// </summary>
        /// <param name="positionId">The position identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the position
        /// </returns>
        public virtual async Task<Position> GetPositionByNameAsync(string name)
        {
            if (string.IsNullOrEmpty(name))
                return null;
            else
                return (await GetAllPositionsAsync(true)).Where(c => c.Name.ToLower() == name.ToLower()).FirstOrDefault();
        }

        /// <summary>
        /// Gets all positions
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of positions
        /// </returns>
        public virtual async Task<IList<Position>> GetAllPositionsAsync(bool showHidden = false, bool showAllCompany = false)
        {
            int vendorId = await _entityGroupService.GetActiveVendorScopeAsync();
            int customerId = await _entityGroupService.GetActiveCustomerScopeAsync(false);

            var cacheKey = _staticCacheManager.PrepareKeyForShortTermCache(ApolloManagerDefaults.PositionsByAllKey, customerId, vendorId);

            var query = await _positionRepository.GetAllAsync(query =>
            {
                return from entity in _positionRepository.Table
                       orderby entity.Name
                       select entity;
            }, cache => cacheKey);

            if (vendorId != 0 || customerId != 0)
                query = (from entity in query
                         join eg in _entityGroupRepository.Table on entity.Id equals eg.EntityId
                         where (vendorId == 0 || eg.VendorId == vendorId) &&
                               ((customerId == 0 || eg.CustomerId == customerId) ||
                                showAllCompany && eg.CustomerId == 0) &&
                               eg.KeyGroup == "Position"
                         orderby entity.Name
                         select entity).ToList();

            if (!showHidden)
                query = query.Where(entity => entity.Active).ToList();

            return query;

        }

        /// <summary>
        /// Gets all positions
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the paged list of positions
        /// </returns>
        public virtual async Task<IList<Position>> GetAllPositionsAsync(PositionSearchModel searchModel)
        {
            int vendorId = await _entityGroupService.GetActiveVendorScopeAsync();
            int customerId = await _entityGroupService.GetActiveCustomerScopeAsync();

            var cacheKey = _staticCacheManager.PrepareKeyForShortTermCache(ApolloManagerDefaults.PositionsByAllKey, customerId, vendorId);

            var query = await _positionRepository.GetAllAsync(query =>
            {
                return from c in _positionRepository.Table
                       orderby c.Name
                       select c;
            }, cache => cacheKey);

            if (vendorId != 0 || customerId != 0)
                query = (from entity in query
                         join eg in _entityGroupRepository.Table on entity.Id equals eg.EntityId
                         where (vendorId == 0 || eg.VendorId == vendorId) &&
                               (customerId == 0 || eg.CustomerId == customerId) &&
                               eg.KeyGroup == "Position"
                         orderby entity.Name
                         select entity).ToList();

            if (searchModel.Active)
                query = query.Where(entity => entity.Active).ToList();

            if (!string.IsNullOrEmpty(searchModel.SearchName))
                query = query.Where(entity => entity.Name.ToLower().Contains(searchModel.SearchName.ToLower())).ToList();

            return query.ToList();
        }

        /// <summary>
        /// Inserts a position
        /// </summary>
        /// <param name="position">Position</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public virtual async Task InsertPositionAsync(Position position)
        {
            await _positionRepository.InsertAsync(position);

            await _staticCacheManager.RemoveByPrefixAsync(ApolloManagerDefaults.PositionsByPatternKey);

            //Update entity groups
            await _entityGroupService.CreateOrUpdateEntityGroupingAsync<Position>(position);
        }

        /// <summary>
        /// Updates the position
        /// </summary>
        /// <param name="position">Position</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns>  
        public virtual async Task UpdatePositionAsync(Position position)
        {
            await _positionRepository.UpdateAsync(position);

            await _staticCacheManager.RemoveByPrefixAsync(ApolloManagerDefaults.PositionsByPatternKey);

            //Update entity groups
            await _entityGroupService.CreateOrUpdateEntityGroupingAsync<Position>(position);
        }

        /// <summary>
        /// Deletes a position
        /// </summary>
        /// <param name="position">The position</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public virtual async Task DeletePositionAsync(Position position)
        {
            //Get customer scope
            int customerId = await _entityGroupService.GetActiveCustomerScopeAsync();

            //Get vendor scope
            int vendorId = await _entityGroupService.GetActiveVendorScopeAsync();

            //Update entity groups
            await _entityGroupService.DeleteEntityGroupMemberAsync<Position>(position, "Member", customerId, vendorId);

            await _staticCacheManager.RemoveByPrefixAsync(ApolloManagerDefaults.PositionsByPatternKey);

            var entityGroups = _entityGroupService.GetAllEntityGroups(_entityGroupService.GetEntityKeyGroup(position), position.Id, "Member", null);
            if (entityGroups.Count == 0)
                await _positionRepository.DeleteAsync(position);
        }

        #endregion

        #endregion

    }
}