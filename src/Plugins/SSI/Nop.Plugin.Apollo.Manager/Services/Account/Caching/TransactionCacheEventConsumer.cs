using System.Threading.Tasks;

using Nop.Services.Caching;

using Nop.Plugin.Apollo.Manager.Domain.Accounts;

namespace Nop.Plugin.Apollo.Manager.Services.Caching
{
    /// <summary>
    /// Represents a customer attribute cache event consumer
    /// </summary>
    public partial class TransactionCacheEventConsumer : CacheEventConsumer<Transaction>
    {
        /// <summary>
        /// Clear cache data
        /// </summary>
        /// <param name="entity">Entity</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        protected override async Task ClearCacheAsync(Transaction entity)
        {
            if (entity != null)
            {
                await RemoveAsync(ApolloManagerDefaults.TransactionsByAllKey, entity);
            }
        }
    }
}
