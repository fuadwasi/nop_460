using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Apollo.Manager.Models.Payments
{
    /// <summary>
    /// Represents a customer search model
    /// </summary>
    public partial record PaymentSearchModel : BaseSearchModel
    {
        #region Ctor

        public PaymentSearchModel()
        {
            SearchEmail = string.Empty;
            SearchUsername = string.Empty;
            SearchFirstName = string.Empty;
            SearchLastName = string.Empty;
            SearchCompany = string.Empty;
            SearchOrderId = string.Empty;
            SearchPaymentId = string.Empty;
        }

        #endregion

        #region Properties

        [DataType(DataType.EmailAddress)]
        [NopResourceDisplayName("Admin.Customers.Customers.List.SearchEmail")]
        public string SearchEmail { get; set; }

        [NopResourceDisplayName("Admin.Customers.Customers.List.SearchUsername")]
        public string SearchUsername { get; set; }

        public bool UsernamesEnabled { get; set; }

        [NopResourceDisplayName("Admin.Customers.Customers.List.SearchFirstName")]
        public string SearchFirstName { get; set; }
        public bool FirstNameEnabled { get; set; }

        [NopResourceDisplayName("Admin.Customers.Customers.List.SearchLastName")]
        public string SearchLastName { get; set; }
        public bool LastNameEnabled { get; set; }

        [NopResourceDisplayName("Admin.Customers.Customers.List.SearchCompany")]
        public string SearchCompany { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.PaymentList.SearchOrderId")]
        public string SearchOrderId { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.PaymentList.SearchPaymentId")]
        public string SearchPaymentId { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.PaymentList.HasCreditAccount")]
        public bool HasCreditAccount { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.PaymentList.HasAccountCredit")]
        public bool HasAccountCredit { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.PaymentList.CreditLimitExceeded")]
        public bool CreditLimitExceeded { get; set; }

        #endregion
    }

}