using System;
using System.Collections.Generic;
using Nop.Web.Framework.Mvc.ModelBinding;
using Nop.Web.Framework.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Areas.Admin.Models.Customers;

namespace Nop.Plugin.Apollo.Manager.Models.Accounts
{
    /// <summary>
    /// Represents a order totals model
    /// </summary>
    public partial record OrderTotalsModel : BaseNopModel
    {
        public OrderTotalsModel()
        {
            TaxRates = new List<TaxRate>();
            GiftCards = new List<GiftCard>();
        }
        public bool IsEditable { get; set; }

        public decimal SubTotal { get; set; }

        public decimal SubTotalDiscount { get; set; }

        public decimal Shipping { get; set; }

        public bool RequiresShipping { get; set; }
        public string SelectedShippingMethod { get; set; }

        public bool HideShippingTotal { get; set; }

        public decimal PaymentMethodAdditionalFee { get; set; }

        public decimal Tax { get; set; }
        public IList<TaxRate> TaxRates { get; set; }
        public bool DisplayTax { get; set; }
        public bool DisplayTaxRates { get; set; }

        public IList<GiftCard> GiftCards { get; set; }

        public decimal OrderTotalDiscount { get; set; }
        public int RedeemedRewardPoints { get; set; }
        public decimal RedeemedRewardPointsAmount { get; set; }

        public int WillEarnRewardPoints { get; set; }

        public decimal OrderTotal { get; set; }

        #region Nested classes

        public partial record TaxRate : BaseNopModel
        {
            public decimal Rate { get; set; }
            public decimal Value { get; set; }
        }

        public partial record GiftCard : BaseNopEntityModel
        {
            public string CouponCode { get; set; }
            public decimal Amount { get; set; }
            public decimal Remaining { get; set; }
        }

        #endregion
    }
}
