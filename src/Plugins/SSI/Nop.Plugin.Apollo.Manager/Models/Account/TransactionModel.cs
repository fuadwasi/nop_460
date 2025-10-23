using System;
using System.Collections.Generic;
using Nop.Web.Framework.Mvc.ModelBinding;
using Nop.Web.Framework.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Nop.Plugin.Apollo.Manager.Models.Accounts
{
    /// <summary>
    /// Represents a transaction model
    /// </summary>
    public partial record TransactionModel : BaseNopEntityModel
    {
        #region Ctor

        public TransactionModel()
        {
            AccountNumber = string.Empty;
            Description = string.Empty;
            PrimaryStoreCurrencyCode = string.Empty;
            AmountFormated = string.Empty;
            AvailableAccounts = new List<SelectListItem>();
            AvailableTransactionTypes = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Description")]
        public string Description { get; set; }


        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Amount")]
        public decimal Amount { get; set; }
        public string AmountFormated { get; set; }
        public string PrimaryStoreCurrencyCode { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.AccountNumber")]
        public string AccountNumber { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.TransactionTypeId")]
        public int TransactionTypeId { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.OrderId")]
        public int OrderId { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.PaymentId")]
        public int PaymentId  { get; set; }

        public IList<SelectListItem> AvailableTransactionTypes { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.TransactionDate")]
        public DateTime TransactionDate { get; set; }
        public string TransactionDateString { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.TransactionStatus")]
        public bool TransactionStatus { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.AccountName")]
        public int AccountId { get; set; }
        public IList<SelectListItem> AvailableAccounts { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Reconciled")]
        public bool Reconciled { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Deleted")]
        public bool Deleted { get; set; }

        #endregion
    }
}