using System.Threading.Tasks;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Web.Areas.Admin.Models.Customers;

using Nop.Plugin.Apollo.Manager.Models.Customers;
using Nop.Plugin.Apollo.Manager.Domain.Accounts;
using Nop.Plugin.Apollo.Manager.Models.Payments;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using System;

namespace Nop.Plugin.Apollo.Manager.Factories
{
    /// <summary>
    /// Represents the company model factory
    /// </summary>
    public partial interface IPaymentModelFactory
    {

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

        /// <summary>
        /// Prepare order search model
        /// </summary>
        /// <param name="searchModel">Order search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the order search model
        /// </returns>
        public Task<ReceiptSearchModel> PrepareReceiptSearchModelAsync(ReceiptSearchModel searchModel);

        /// <summary>
        /// Prepare paged order list model
        /// </summary>
        /// <param name="searchModel">Order search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the order list model
        /// </returns>
        public Task<ReceiptListModel> PrepareReceiptListModelAsync(ReceiptSearchModel searchModel);

        #endregion

    }
}