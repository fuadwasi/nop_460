using System;
using System.Collections.Generic;
using Nop.Web.Framework.Mvc.ModelBinding;
using Nop.Web.Framework.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Nop.Plugin.Apollo.Manager.Models.Accounts
{
    /// <summary>
    /// Represents a account model
    /// </summary>
    public partial record AccountModel : BaseNopEntityModel
    {
        #region Ctor

        public AccountModel()
        {
            Name = string.Empty;
            Description = string.Empty;
            AvailableAccounts = new List<SelectListItem>();
            TransactionSearchModel = new TransactionSearchModel();
        }

        #endregion

        #region Properties

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Company")]
        public string CompanyName { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Name")]
        public string Name { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Description")]
        public string Description { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Active")]
        public bool Active { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.InitialBalance")]
        public decimal InitialBalance { get; set; }
        public string InitialBalanceFormated { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.OpeningBalance")]
        public decimal OpeningBalance { get; set; }
        public string OpeningBalanceFormated { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.CurrentBalance")]
        public decimal CurrentBalance { get; set; }

        public string CurrentBalanceFormated { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.CreditLimit")]
        public decimal CreditLimit { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Rate")]
        public decimal Rate { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.StatementBalance")]
        public decimal StatementBalance { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.LastReconciled")]
        public DateTime LastReconciled { get; set; }

        public string PrimaryStoreCurrencyCode { get; set; }


        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.AccountNumber")]
        public string AccountNumber { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.AccountTypeId")]
        public int AccountTypeId { get; set; }
        public IList<SelectListItem> AvailableAccounts { get; set; }

        public SelectList AvailableAccountTypes { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.ParentId")]
        public int ParentId { get; set; }

        public TransactionSearchModel TransactionSearchModel { get; set; }

        #endregion
    }
}