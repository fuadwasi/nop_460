using System.Threading.Tasks;

using Nop.Services.Caching;

using Nop.Plugin.Apollo.Manager.Domain.Company;

namespace Nop.Plugin.Apollo.Manager.Services.Caching
{
    /// <summary>
    /// Represents a customer attribute cache event consumer
    /// </summary>
    public partial class CompanyAttributeCacheEventConsumer : CacheEventConsumer<CompanyAttribute>
    {
        /// <summary>
        /// Clear cache data
        /// </summary>
        /// <param name="entity">Entity</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        protected override async Task ClearCacheAsync(CompanyAttribute entity)
        {
            if (entity != null)
            {
                await RemoveAsync(ApolloManagerDefaults.CompanyAttributeValuesByAttributeCacheKey, entity);
            }
        }
    }
}
