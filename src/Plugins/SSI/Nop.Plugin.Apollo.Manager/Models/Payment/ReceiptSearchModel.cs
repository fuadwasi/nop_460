using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Mvc.ModelBinding;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.Apollo.Manager.Models.Payments
{
    /// <summary>
    /// Represents an receipt search model
    /// </summary>
    public partial record ReceiptSearchModel : BaseSearchModel
    {
        #region Ctor

        public ReceiptSearchModel()
        {
            AvailablePaymentStatuses = new List<SelectListItem>();
            AvailablePaymentMethods = new List<SelectListItem>();
            PaymentStatusIds = new List<int>();
            OrderStatusIds = new List<int>();
            PaymentTerms = string.Empty;
        }

        #endregion

        #region Properties

        public int Id { get; set; }

        public int CustomerId { get; set; }

        [NopResourceDisplayName("Admin.Orders.List.StartDate")]
        [UIHint("DateNullable")]
        public DateTime? StartDate { get; set; }

        [NopResourceDisplayName("Admin.Orders.List.EndDate")]
        [UIHint("DateNullable")]
        public DateTime? EndDate { get; set; }

        [NopResourceDisplayName("Admin.Orders.List.OrderStatus")]
        public IList<int> OrderStatusIds { get; set; }

        [NopResourceDisplayName("Admin.Orders.List.PaymentStatus")]
        public IList<int> PaymentStatusIds { get; set; }

        [NopResourceDisplayName("Admin.Orders.List.PaymentMethod")]
        public string PaymentMethodSystemName { get; set; }

        [NopResourceDisplayName("Admin.Orders.List.GoDirectlyToNumber")]
        public string GoDirectlyToCustomOrderNumber { get; set; }

        public IList<SelectListItem> AvailablePaymentStatuses { get; set; }

        public IList<SelectListItem> AvailablePaymentMethods { get; set; }

        // Current Values

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.PaymentAmount")]
        public decimal PaymentAmount { get; set; }
        public string PaymentAmountFormated { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.CurrentBalance")]
        public string CurrentBalance { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.CreditLimit")]
        public string CreditLimit { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.PaymentTerms")]
        public string PaymentTerms { get; set; }
        public int PaymentTermsDays { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Orders.DueNow")]
        public bool DueNow { get; set; }

        public string PrimaryStoreCurrencyCode { get; set; }

        #endregion
    }
}