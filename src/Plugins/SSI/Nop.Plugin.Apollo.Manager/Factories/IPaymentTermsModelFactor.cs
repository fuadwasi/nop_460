using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

using Nop.Plugin.Apollo.Manager.Domain.Customers;
using Nop.Plugin.Apollo.Manager.Models.PaymentTerms;

namespace Nop.Plugin.Apollo.Manager.Factories
{
    /// <summary>
    /// Represents the payment terms model factory
    /// </summary>
    public partial interface IPaymentTermsModelFactory
    {
        #region Utilities

        /// <summary>
        /// Prepare available payment terms
        /// </summary>
        /// <param name="items">PaymentTerms items</param>
        /// <param name="withSpecialDefaultItem">Whether to insert the first special item for the default value</param>
        /// <param name="defaultItemText">Default item text; pass null to use default value of the default item text</param>
        /// <returns>A task that represents the asynchronous operation</returns>

        public Task PreparePaymentTermsAsync(IList<SelectListItem> items, bool showAllCompany = false);

        #endregion

        /// <summary>
        /// Prepare payment terms model
        /// </summary>
        /// <param name="model">PaymentTerms model</param>
        /// <param name="paymentTerms">PaymentTerms</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>PaymentTerms model</returns>
        public PaymentTermsModel PreparePaymentTermsModelAsync(PaymentTermsModel model, PaymentTerms paymentTerms, bool excludeProperties = false);

        /// <summary>
        /// Prepare payment terms search model
        /// </summary>
        /// <param name="searchModel">PaymentTerms search model</param>
        /// <returns>PaymentTerms search model</returns>
        public Task<PaymentTermsSearchModel> PreparePaymentTermsSearchModelAsync(PaymentTermsSearchModel searchModel);

        /// <summary>
        /// Prepare paged payment terms list model
        /// </summary>
        /// <param name="searchModel">PaymentTerms search model</param>
        /// <returns>PaymentTerms list model</returns>
        public Task<PaymentTermsListModel> PreparePaymentTermsListModelAsync(PaymentTermsSearchModel searchModel);

    }
}