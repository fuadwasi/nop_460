using System.Threading.Tasks;

using Nop.Services.Caching;

using Nop.Plugin.Apollo.Manager.Domain.Company;

namespace Nop.Plugin.Apollo.Manager.Services.Caching
{
    /// <summary>
    /// Represents a customer attribute value cache event consumer
    /// </summary>
    public partial class CompanyAttributeValueCacheEventConsumer : CacheEventConsumer<CompanyAttributeValue>
    {
        /// <summary>
        /// Clear cache data
        /// </summary>
        /// <param name="entity">Entity</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        protected override async Task ClearCacheAsync(CompanyAttributeValue entity)
        {
            if (entity != null)
            {
                await RemoveAsync(ApolloManagerDefaults.CompanyAttributeValuesByAttributeCacheKey, entity.CompanyAttributeId);
            }
        }
    }
}