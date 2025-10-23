using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Apollo.Manager.Models.Accounts
{
    /// <summary>
    /// Represents a transaction search model
    /// </summary>
    public partial record TransactionSearchModel : BaseSearchModel
    {
        public TransactionSearchModel()
        {
            SearchName = string.Empty;
            AvailableReconcileTypes = new List<SelectListItem>();
            AvailableTransactionTypes = new List<SelectListItem>();
            AvailableAccounts = new List<SelectListItem>();
        }

        [NopResourceDisplayName("Plugins.Apollo.Manager.SearchName")]
        public string SearchName { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Transaction.AccountId")]
        public int AccountId { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Transaction.SearchOrderId")]
        public int SearchOrderId { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Transaction.SearchTransactionTypeId")]
        public int TransactionTypeId { get; set; }
        public IList<SelectListItem> AvailableTransactionTypes { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Transaction.SearchReconcileTypeId")]
        public int ReconcileTypeId { get; set; }
        public IList<SelectListItem> AvailableReconcileTypes { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Transaction.SearchTransactionDate")]
        public DateTime SearchTransactionDate { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Transaction.SearchAmountRange")]
        public Decimal SearchMin { get; set; }
        public Decimal SearchMax { get; set; }
        public Decimal SearchTotal { get; set; }

        public bool Deleted { get; set; }

        public string PrimaryStoreCurrencyCode { get; set; }

        public IList<SelectListItem> AvailableAccounts { get; set; }

    }
}