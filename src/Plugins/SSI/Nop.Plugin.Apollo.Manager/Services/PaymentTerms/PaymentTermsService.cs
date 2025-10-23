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
using Nop.Plugin.Apollo.Manager.Models.PaymentTerms;

namespace Nop.Plugin.Apollo.Manager.Services
{
    /// <summary>
    /// Shipping service
    /// </summary>
    public partial class PaymentTermsService : IPaymentTermsService
    {

        #region Fields

        private readonly IStaticCacheManager _staticCacheManager;
        private readonly IRepository<PaymentTerms> _paymentTermsRepository;
        private readonly IEntityGroupService _entityGroupService;
        private readonly IRepository<EntityGroup> _entityGroupRepository;

        #endregion

        #region Ctor

        public PaymentTermsService(IStaticCacheManager staticCacheManager,
            IEntityGroupService entityGroupService,
            IRepository<PaymentTerms> paymentTermsRepository,
            IRepository<EntityGroup> entityGroupRepository)
        {
            _staticCacheManager = staticCacheManager;
            _entityGroupService = entityGroupService;
            _paymentTermsRepository = paymentTermsRepository;
            _entityGroupRepository = entityGroupRepository;
        }

        #endregion

        #region Utilities

        #endregion

        #region Methods

        #region PaymentTerms

        /// <summary>
        /// Gets a paymentTerms
        /// </summary>
        /// <param name="paymentTermsId">The paymentTerms identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the paymentTerms
        /// </returns>
        public async Task<PaymentTerms> GetPaymentTermsByIdAsync(int paymentTermsId)
        {
            var key = _staticCacheManager.PrepareKeyForDefaultCache(ApolloManagerDefaults.PaymentTermsByIdCacheKey, paymentTermsId);

            return await _paymentTermsRepository.GetByIdAsync(paymentTermsId, cache => default);
        }


        /// <summary>
        /// Gets a paymentTerms by name
        /// </summary>
        /// <param name="paymentTermsId">The paymentTerms identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the paymentTerms
        /// </returns>
        public virtual async Task<PaymentTerms> GetPaymentTermsByNameAsync(string name)
        {
            if (string.IsNullOrEmpty(name))
                return null;
            else
                return (await GetAllPaymentTermsAsync(true)).Where(c => c.Name.ToLower() == name.ToLower()).FirstOrDefault();
        }

        /// <summary>
        /// Gets all paymentTerms
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of paymentTerms
        /// </returns>
        public virtual async Task<IList<PaymentTerms>> GetAllPaymentTermsAsync(bool showHidden = false, bool showAllCompany = false)
        {
            int vendorId = await _entityGroupService.GetActiveVendorScopeAsync();
            int customerId = await _entityGroupService.GetActiveCustomerScopeAsync(false);

            var cacheKey = _staticCacheManager.PrepareKeyForShortTermCache(ApolloManagerDefaults.PaymentTermsByAllKey, customerId, vendorId);

            var query = await _paymentTermsRepository.GetAllAsync(query =>
            {
                return from entity in _paymentTermsRepository.Table
                       orderby entity.Name
                       select entity;
            }, cache => cacheKey);

            if (vendorId != 0 || customerId != 0)
                query = (from entity in query
                         join eg in _entityGroupRepository.Table on entity.Id equals eg.EntityId
                         where (vendorId == 0 || eg.VendorId == vendorId) &&
                               ((customerId == 0 || eg.CustomerId == customerId) ||
                                showAllCompany && eg.CustomerId == 0) &&
                               eg.KeyGroup == "PaymentTerms"
                         orderby entity.Name
                         select entity).ToList();

            if (!showHidden)
                query = query.Where(entity => entity.Active).ToList();

            return query;

        }

        /// <summary>
        /// Gets all paymentTerms
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the paged list of paymentTerms
        /// </returns>
        public virtual async Task<IList<PaymentTerms>> GetAllPaymentTermsAsync(PaymentTermsSearchModel searchModel)
        {
            int vendorId = await _entityGroupService.GetActiveVendorScopeAsync();
            int customerId = await _entityGroupService.GetActiveCustomerScopeAsync();

            var cacheKey = _staticCacheManager.PrepareKeyForShortTermCache(ApolloManagerDefaults.PaymentTermsByAllKey, customerId, vendorId);

            var query = await _paymentTermsRepository.GetAllAsync(query =>
            {
                return from c in _paymentTermsRepository.Table
                       orderby c.Name
                       select c;
            }, cache => cacheKey);

            if (vendorId != 0 || customerId != 0)
                query = (from entity in query
                         join eg in _entityGroupRepository.Table on entity.Id equals eg.EntityId
                         where (vendorId == 0 || eg.VendorId == vendorId) &&
                               (customerId == 0 || eg.CustomerId == customerId) &&
                               eg.KeyGroup == "PaymentTerms"
                         orderby entity.Name
                         select entity).ToList();

            if (searchModel.Active)
                query = query.Where(entity => entity.Active).ToList();

            if (!string.IsNullOrEmpty(searchModel.SearchName))
                query = query.Where(entity => entity.Name.ToLower().Contains(searchModel.SearchName.ToLower())).ToList();

            return query.ToList();
        }

        /// <summary>
        /// Inserts a paymentTerms
        /// </summary>
        /// <param name="paymentTerms">PaymentTerms</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public virtual async Task InsertPaymentTermsAsync(PaymentTerms paymentTerms)
        {
            await _paymentTermsRepository.InsertAsync(paymentTerms);

            await _staticCacheManager.RemoveByPrefixAsync(ApolloManagerDefaults.PaymentTermsByPatternKey);

            //Update entity groups
            await _entityGroupService.CreateOrUpdateEntityGroupingAsync<PaymentTerms>(paymentTerms);
        }

        /// <summary>
        /// Updates the paymentTerms
        /// </summary>
        /// <param name="paymentTerms">PaymentTerms</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns>  
        public virtual async Task UpdatePaymentTermsAsync(PaymentTerms paymentTerms)
        {
            await _paymentTermsRepository.UpdateAsync(paymentTerms);

            await _staticCacheManager.RemoveByPrefixAsync(ApolloManagerDefaults.PaymentTermsByPatternKey);

            //Update entity groups
            await _entityGroupService.CreateOrUpdateEntityGroupingAsync<PaymentTerms>(paymentTerms);
        }

        /// <summary>
        /// Deletes a paymentTerms
        /// </summary>
        /// <param name="paymentTerms">The paymentTerms</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public virtual async Task DeletePaymentTermsAsync(PaymentTerms paymentTerms)
        {
            //Get customer scope
            int customerId = await _entityGroupService.GetActiveCustomerScopeAsync();

            //Get vendor scope
            int vendorId = await _entityGroupService.GetActiveVendorScopeAsync();

            //Update entity groups
            await _entityGroupService.DeleteEntityGroupMemberAsync<PaymentTerms>(paymentTerms, "Member", customerId, vendorId);

            await _staticCacheManager.RemoveByPrefixAsync(ApolloManagerDefaults.PaymentTermsByPatternKey);

            var entityGroups = _entityGroupService.GetAllEntityGroups(_entityGroupService.GetEntityKeyGroup(paymentTerms), paymentTerms.Id, "Member", null);
            if (entityGroups.Count == 0)
                await _paymentTermsRepository.DeleteAsync(paymentTerms);
        }

        #endregion

        #endregion

    }
}