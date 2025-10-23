using System.Threading.Tasks;
using Nop.Plugin.Apollo.Manager.Models.Customers;
using Nop.Web.Areas.Admin.Models.Customers;

namespace Nop.Plugin.Apollo.Manager.Factories
{
    /// <summary>
    /// Represents the customer model factory
    /// </summary>
    public partial interface IApolloManagerModelFactory
    {
        /// <summary>
        /// Prepare customer search model
        /// </summary>
        /// <param name="searchModel">Customer search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the customer search model
        /// </returns>
        Task<CustomerMergeSearchModel> PrepareCustomerSearchModelAsync(CustomerMergeSearchModel searchModel);

        /// <summary>
        /// Prepare paged customer list model
        /// </summary>
        /// <param name="searchModel">Customer search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the customer list model
        /// </returns>
        Task<CustomerListModel> PrepareCustomerListModelAsync(CustomerMergeSearchModel searchModel);


    }
}