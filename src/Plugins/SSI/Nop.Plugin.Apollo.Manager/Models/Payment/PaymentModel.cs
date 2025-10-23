using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core.Domain.Catalog;
using Nop.Web.Framework.Mvc.ModelBinding;
using Nop.Web.Framework.Models;
using Nop.Web.Areas.Admin.Models.Customers;

namespace Nop.Plugin.Apollo.Manager.Models.Payments
{
    /// <summary>
    /// Represents a customer model
    /// </summary>
    public partial record PaymentModel : BaseNopEntityModel
    {
        #region Ctor

        public PaymentModel()
        {
            AddRewardPoints = new AddRewardPointsToCustomerModel();
            CustomerRewardPointsSearchModel = new CustomerRewardPointsSearchModel();
        }

        #endregion

        #region Properties

        public bool CompanyEnabled { get; set; }

        public bool UsernamesEnabled { get; set; }

        [NopResourceDisplayName("Admin.Customers.Customers.Fields.Username")]
        public string Username { get; set; }

        [DataType(DataType.EmailAddress)]
        [NopResourceDisplayName("Admin.Customers.Customers.Fields.Email")]
        public string Email { get; set; }

        [NopResourceDisplayName("Admin.Customers.Customers.Fields.Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool FirstNameEnabled { get; set; }
        [NopResourceDisplayName("Admin.Customers.Customers.Fields.FirstName")]
        public string FirstName { get; set; }

        public bool LastNameEnabled { get; set; }
        [NopResourceDisplayName("Admin.Customers.Customers.Fields.LastName")]
        public string LastName { get; set; }

        [NopResourceDisplayName("Admin.Customers.Customers.Fields.FullName")]
        public string FullName { get; set; }

        [NopResourceDisplayName("Admin.Customers.Customers.Fields.Company")]
        public string Company { get; set; }

        [NopResourceDisplayName("Admin.Customers.Customers.Fields.IsTaxExempt")]
        public bool IsTaxExempt { get; set; }

        [NopResourceDisplayName("Admin.Customers.Customers.Fields.Active")]
        public bool Active { get; set; }

        //reward points history
        public bool DisplayRewardPointsHistory { get; set; }

        public AddRewardPointsToCustomerModel AddRewardPoints { get; set; }

        public CustomerRewardPointsSearchModel CustomerRewardPointsSearchModel { get; set; }

        #endregion

        #region Company 

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Company")]
        public string CompanyName { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Name")]
        public string Name { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Customers.Fields.PaymentTerms")]
        public string PaymentTerms { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Company.CreditLimit")]
        public string CreditLimit { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Company.BalanceUnpaid")]
        public string BalanceUnpaid { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Company.AvailableCredit")]
        public string AvailableCredit { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Company.LastYearSales")]
        public string LastYearSales { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Company.YearToDateSales")]
        public string YearToDateSales { get; set; }

        public bool HasCreditAccount { get; set; }

        public bool HasAccountCredit { get; set; }

        public bool CreditLimitExceeded { get; set; }

        #endregion
    }
}