using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core.Caching;
using Nop.Data;

using Nop.Plugin.Apollo.Manager.Domain.Company;

namespace Nop.Plugin.Apollo.Manager.Services
{
    /// <summary>
    /// Company attribute service
    /// </summary>
    public partial class CompanyAttributeService : ICompanyAttributeService
    {
        #region Fields

        private readonly IRepository<CompanyAttribute> _companyAttributeRepository;
        private readonly IRepository<CompanyAttributeValue> _companyAttributeValueRepository;
        private readonly IStaticCacheManager _staticCacheManager;

        #endregion

        #region Ctor

        public CompanyAttributeService(IRepository<CompanyAttribute> companyAttributeRepository,
            IRepository<CompanyAttributeValue> companyAttributeValueRepository,
            IStaticCacheManager staticCacheManager)
        {
            _companyAttributeRepository = companyAttributeRepository;
            _companyAttributeValueRepository = companyAttributeValueRepository;
            _staticCacheManager = staticCacheManager;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Deletes a company attribute
        /// </summary>
        /// <param name="companyAttribute">Company attribute</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task DeleteCompanyAttributeAsync(CompanyAttribute companyAttribute)
        {
            await _companyAttributeRepository.DeleteAsync(companyAttribute);
        }

        /// <summary>
        /// Gets all company attributes
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attributes
        /// </returns>
        public virtual async Task<IList<CompanyAttribute>> GetAllCompanyAttributesAsync()
        {
            return await _companyAttributeRepository.GetAllAsync(query =>
            {
                return from ca in query
                    orderby ca.DisplayOrder, ca.Id
                    select ca;
            }, cache => default);
        }

        /// <summary>
        /// Gets a company attribute 
        /// </summary>
        /// <param name="companyAttributeId">Company attribute identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attribute
        /// </returns>
        public virtual async Task<CompanyAttribute> GetCompanyAttributeByIdAsync(int companyAttributeId)
        {
            return await _companyAttributeRepository.GetByIdAsync(companyAttributeId, cache => default);
        }

        /// <summary>
        /// Inserts a company attribute
        /// </summary>
        /// <param name="companyAttribute">Company attribute</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task InsertCompanyAttributeAsync(CompanyAttribute companyAttribute)
        {
            await _companyAttributeRepository.InsertAsync(companyAttribute);
        }

        /// <summary>
        /// Updates the company attribute
        /// </summary>
        /// <param name="companyAttribute">Company attribute</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task UpdateCompanyAttributeAsync(CompanyAttribute companyAttribute)
        {
            await _companyAttributeRepository.UpdateAsync(companyAttribute);
        }

        /// <summary>
        /// Deletes a company attribute value
        /// </summary>
        /// <param name="companyAttributeValue">Company attribute value</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task DeleteCompanyAttributeValueAsync(CompanyAttributeValue companyAttributeValue)
        {
            await _companyAttributeValueRepository.DeleteAsync(companyAttributeValue);
        }

        /// <summary>
        /// Gets company attribute values by company attribute identifier
        /// </summary>
        /// <param name="companyAttributeId">The company attribute identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attribute values
        /// </returns>
        public virtual async Task<IList<CompanyAttributeValue>> GetCompanyAttributeValuesAsync(int companyAttributeId)
        {
            var key = _staticCacheManager.PrepareKeyForDefaultCache(ApolloManagerDefaults.CompanyAttributeValuesByAttributeCacheKey, companyAttributeId);

            var query = from cav in _companyAttributeValueRepository.Table
                orderby cav.DisplayOrder, cav.Id
                where cav.CompanyAttributeId == companyAttributeId
                select cav;

            var companyAttributeValues = await _staticCacheManager.GetAsync(key, async () => await query.ToListAsync());

            return companyAttributeValues;
        }

        /// <summary>
        /// Gets a company attribute value
        /// </summary>
        /// <param name="companyAttributeValueId">Company attribute value identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attribute value
        /// </returns>
        public virtual async Task<CompanyAttributeValue> GetCompanyAttributeValueByIdAsync(int companyAttributeValueId)
        {
            return await _companyAttributeValueRepository.GetByIdAsync(companyAttributeValueId, cache => default);
        }

        /// <summary>
        /// Inserts a company attribute value
        /// </summary>
        /// <param name="companyAttributeValue">Company attribute value</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task InsertCompanyAttributeValueAsync(CompanyAttributeValue companyAttributeValue)
        {
            await _companyAttributeValueRepository.InsertAsync(companyAttributeValue);
        }

        /// <summary>
        /// Updates the company attribute value
        /// </summary>
        /// <param name="companyAttributeValue">Company attribute value</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task UpdateCompanyAttributeValueAsync(CompanyAttributeValue companyAttributeValue)
        {
            await _companyAttributeValueRepository.UpdateAsync(companyAttributeValue);
        }

        #endregion
    }
}