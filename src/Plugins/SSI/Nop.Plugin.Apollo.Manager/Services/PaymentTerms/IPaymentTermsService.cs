using System.Collections.Generic;
using System.Threading.Tasks;
using Nop.Core;

using Nop.Plugin.Apollo.Manager.Domain.Customers;
using Nop.Plugin.Apollo.Manager.Models.PaymentTerms;

namespace Nop.Plugin.Apollo.Manager.Services
{
    /// <summary>
    /// Shipping service interface
    /// </summary>
    public partial interface IPaymentTermsService
    {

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
        public Task<PaymentTerms> GetPaymentTermsByIdAsync(int paymentTermsId);

        /// <summary>
        /// Gets a paymentTerms
        /// </summary>
        /// <param name="paymentTermsId">The paymentTerms identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the paymentTerms
        /// </returns>
        public Task<PaymentTerms> GetPaymentTermsByNameAsync(string name);

        /// <summary>
        /// Gets all PaymentTerms
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of PaymentTerms
        /// </returns>
        public Task<IList<PaymentTerms>> GetAllPaymentTermsAsync(bool showHidden = false, bool showAllCompany = false);

        /// <summary>
        /// Gets all PaymentTerms
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of PaymentTerms
        /// </returns>
        public Task<IList<PaymentTerms>> GetAllPaymentTermsAsync(PaymentTermsSearchModel searchModel);

        /// <summary>
        /// Inserts a payment terms
        /// </summary>
        /// <param name="paymentTerms">PaymentTerms</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public Task InsertPaymentTermsAsync(PaymentTerms paymentTerms);

        /// <summary>
        /// Updates the payment terms
        /// </summary>
        /// <param name="paymentTerms">PaymentTerms</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns>  
        public Task UpdatePaymentTermsAsync(PaymentTerms paymentTerms);

        /// <summary> 
        /// Deletes a payment terms
        /// </summary>
        /// <param name="paymentTerms">The paymentTerms</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public Task DeletePaymentTermsAsync(PaymentTerms paymentTerms);

        #endregion

        #endregion
    }
}