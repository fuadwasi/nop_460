using System.Threading.Tasks;

using Nop.Plugin.Apollo.Manager.Domain.Accounts;
using Nop.Plugin.Apollo.Manager.Models.Accounts;
using Nop.Plugin.Apollo.Manager.Models.Customers;
using Nop.Plugin.Apollo.Manager.Models.Payments;

namespace Nop.Plugin.Apollo.Manager.Factories
{
    /// <summary>
    /// Represents the shipping model factory
    /// </summary>
    public partial interface IAccountModelFactory
    {

        #region Accounts

        /// <summary>
        /// Prepare account model
        /// </summary>
        /// <param name="model">Account model</param>
        /// <param name="account">Account</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>Account model</returns>
        public Task<AccountModel> PrepareAccountModelAsync(AccountModel model, Account account, bool excludeProperties = false);

        /// <summary>
        /// Prepare account search model
        /// </summary>
        /// <param name="searchModel">Account search model</param>
        /// <returns>Account search model</returns>
        public Task<AccountSearchModel> PrepareAccountSearchModelAsync(AccountSearchModel searchModel);

        /// <summary>
        /// Prepare paged account list model
        /// </summary>
        /// <param name="searchModel">Account search model</param>
        /// <returns>Account list model</returns>
        public Task<AccountListModel> PrepareAccountListModelAsync(AccountSearchModel searchModel);

        /// <summary>
        /// Prepare account values for company model
        /// </summary>
        /// <param name="CompanyModel">model</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public Task<CompanyModel> PrepareAccountDetailsAsync(CompanyModel model);

        #endregion

        #region Transactions

        /// <summary>
        /// Prepare account model
        /// </summary>
        /// <param name="model">Transaction model</param>
        /// <param name="account">Transaction</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>Transaction model</returns>
        public Task<TransactionModel> PrepareTransactionModelAsync(TransactionModel model, Transaction account, bool excludeProperties = false);

        /// <summary>
        /// Prepare account search model
        /// </summary>
        /// <param name="searchModel">Transaction search model</param>
        /// <returns>Transaction search model</returns>
        public Task<TransactionSearchModel> PrepareTransactionSearchModelAsync(TransactionSearchModel searchModel, Account account);

        /// <summary>
        /// Prepare paged account list model
        /// </summary>
        /// <param name="searchModel">Transaction search model</param>
        /// <returns>Transaction list model</returns>
        public Task<TransactionListModel> PrepareTransactionListModelAsync(TransactionSearchModel searchModel);

        #endregion

        #region Payments

        /// <summary>
        /// Prepare payment values for company
        /// </summary>
        /// <param name="PaymentModel">model</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public Task<PaymentModel> PreparePaymentDetailsAsync(PaymentModel model);

        #endregion

    }
}