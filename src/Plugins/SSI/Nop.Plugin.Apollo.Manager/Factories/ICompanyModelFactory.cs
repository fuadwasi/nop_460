using System.Threading.Tasks;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Web.Areas.Admin.Models.Customers;

using Nop.Plugin.Apollo.Manager.Models.Customers;
using Nop.Plugin.Apollo.Manager.Domain.Accounts;
using Nop.Plugin.Apollo.Manager.Models.Payments;

namespace Nop.Plugin.Apollo.Manager.Factories
{
    /// <summary>
    /// Represents the company model factory
    /// </summary>
    public partial interface ICompanyModelFactory
    {

        #region Company Methods

        /// <summary>
        /// Prepare company customer search model
        /// </summary>
        /// <param name="searchModel">Customer search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company customer search model
        /// </returns>
        Task<CompanySearchModel> PrepareCompanySearchModelAsync(CompanySearchModel searchModel);

        /// <summary>
        /// Prepare paged company customer list model
        /// </summary>
        /// <param name="searchModel">Customer search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company customer list model
        /// </returns>
        Task<CompanyListModel> PrepareCompanyListModelAsync(CompanySearchModel searchModel);

        /// <summary>
        /// Prepare company customer model
        /// </summary>
        /// <param name="model">Customer model</param>
        /// <param name="customer">Customer</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company customer model
        /// </returns>
        Task<CompanyModel> PrepareCompanyModelAsync(CompanyModel model, Customer customer, bool excludeProperties = false);

        /// <summary>
        /// Prepare paged company order list model
        /// </summary>
        /// <param name="searchModel">Customer order search model</param>
        /// <param name="customer">Customer</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the customer order list model
        /// </returns>
        Task<CompanyOrderListModel> PrepareCompanyOrderListModelAsync(CustomerOrderSearchModel searchModel, Customer customer);

        ///// <summary>
        ///// Prepare paged reward points list model
        ///// </summary>
        ///// <param name="searchModel">Reward points search model</param>
        ///// <param name="customer">Customer</param>
        ///// <returns>
        ///// A task that represents the asynchronous operation
        ///// The task result contains the reward points list model
        ///// </returns>
        //Task<CustomerRewardPointsListModel> PrepareRewardPointsListModelAsync(CustomerRewardPointsSearchModel searchModel, Customer customer);

        ///// <summary>
        ///// Prepare paged customer address list model
        ///// </summary>
        ///// <param name="searchModel">Customer address search model</param>
        ///// <param name="customer">Customer</param>
        ///// <returns>
        ///// A task that represents the asynchronous operation
        ///// The task result contains the customer address list model
        ///// </returns>
        //Task<CustomerAddressListModel> PrepareCustomerAddressListModelAsync(CustomerAddressSearchModel searchModel, Customer customer);

        ///// <summary>
        ///// Prepare customer address model
        ///// </summary>
        ///// <param name="model">Customer address model</param>
        ///// <param name="customer">Customer</param>
        ///// <param name="address">Address</param>
        ///// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        ///// <returns>
        ///// A task that represents the asynchronous operation
        ///// The task result contains the customer address model
        ///// </returns>
        //Task<CustomerAddressModel> PrepareCustomerAddressModelAsync(CustomerAddressModel model,
        //    Customer customer, Address address, bool excludeProperties = false);

        ///// <summary>
        ///// Prepare paged customer order list model
        ///// </summary>
        ///// <param name="searchModel">Customer order search model</param>
        ///// <param name="customer">Customer</param>
        ///// <returns>
        ///// A task that represents the asynchronous operation
        ///// The task result contains the customer order list model
        ///// </returns>
        //Task<CustomerOrderListModel> PrepareCustomerOrderListModelAsync(CustomerOrderSearchModel searchModel, Customer customer);

        ///// <summary>
        ///// Prepare paged customer shopping cart list model
        ///// </summary>
        ///// <param name="searchModel">Customer shopping cart search model</param>
        ///// <param name="customer">Customer</param>
        ///// <returns>
        ///// A task that represents the asynchronous operation
        ///// The task result contains the customer shopping cart list model
        ///// </returns>
        //Task<CustomerShoppingCartListModel> PrepareCustomerShoppingCartListModelAsync(CustomerShoppingCartSearchModel searchModel,
        //    Customer customer);

        ///// <summary>
        ///// Prepare paged customer activity log list model
        ///// </summary>
        ///// <param name="searchModel">Customer activity log search model</param>
        ///// <param name="customer">Customer</param>
        ///// <returns>
        ///// A task that represents the asynchronous operation
        ///// The task result contains the customer activity log list model
        ///// </returns>
        //Task<CustomerActivityLogListModel> PrepareCustomerActivityLogListModelAsync(CustomerActivityLogSearchModel searchModel, Customer customer);

        #endregion

        #region Employee Methods

        /// <summary>
        /// Prepare customer search model
        /// </summary>
        /// <param name="searchModel">Customer search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the customer search model
        /// </returns>
        public Task<CustomerSearchModel> PrepareEmployeeSearchModelAsync(CustomerSearchModel searchModel);

        /// <summary>
        /// Prepare paged emplyee list model
        /// </summary>
        /// <param name="searchModel">Customer search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the customer list model
        /// </returns>
        public Task<CustomerListModel> PrepareEmployeeListModelAsync(CustomerSearchModel searchModel);

        #endregion

        #region Payments

        /// <summary>
        /// Prepare account search model
        /// </summary>
        /// <param name="searchModel">Transaction search model</param>
        /// <returns>Transaction search model</returns>
        public Task<PaymentSearchModel> PreparePaymentSearchModelAsync(PaymentSearchModel searchModel, Customer company);

        /// <summary>
        /// Prepare paged account list model
        /// </summary>
        /// <param name="searchModel">Transaction search model</param>
        /// <returns>Transaction list model</returns>
        public Task<PaymentListModel> PreparePaymentListModelAsync(PaymentSearchModel searchModel);

        #endregion
    }
}