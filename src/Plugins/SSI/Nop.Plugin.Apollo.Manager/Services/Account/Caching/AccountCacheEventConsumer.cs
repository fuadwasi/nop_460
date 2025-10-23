using System.Threading.Tasks;

using Nop.Services.Caching;

using Nop.Plugin.Apollo.Manager.Domain.Accounts;
using Nop.Core.Domain.Orders;
using Nop.Core.Events;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nop.Plugin.Apollo.Manager.Services.Caching
{
    /// <summary>
    /// Represents account cache event consumer
    /// </summary>
    public partial class AccountCacheEventConsumer : CacheEventConsumer<Account>
    {
        #region Fields

        private readonly IAccountService _accountService;

        #endregion

        #region Ctor

        public AccountCacheEventConsumer(IAccountService accountService)
        {
            _accountService = accountService;
        }

        #endregion

        /// <summary>
        /// Clear cache data
        /// </summary>
        /// <param name="entity">Entity</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        protected override async Task ClearCacheAsync(Account entity)
        {
            if (entity != null)
            {
                await RemoveAsync(ApolloManagerDefaults.AccountsByAllKey, entity);
            }
        }

        /// <summary>
        /// Handle the update shopping cart item event
        /// </summary>
        /// <param name="eventMessage">The event message.</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        //public override async Task HandleEventAsync(EntityUpdatedEvent<Account> eventMessage)
        //{
        //    //handle event
        //    await _accountService.AddCreditToAccountAsync("Credit Account", 100);
        //}

    }
}
