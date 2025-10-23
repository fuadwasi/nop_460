using Nop.Plugin.Apollo.Manager.Domain.Orders;

namespace Nop.Plugin.Apollo.Manager.Models.Company
{
    /// <summary>
    /// Represents a company order average report line
    /// </summary>
    public partial class CompanyOrderAverageReportLine
    {
        /// <summary>
        /// Gets or sets the count
        /// </summary>
        public int CountOrders { get; set; }

        /// <summary>
        /// Gets or sets the shipping summary (excluding tax)
        /// </summary>
        public decimal SumShippingExclTax { get; set; }

        /// <summary>
        /// Gets or sets the payment fee summary (excluding tax)
        /// </summary>
        public decimal OrderPaymentFeeExclTaxSum { get; set; }

        /// <summary>
        /// Gets or sets the tax summary
        /// </summary>
        public decimal SumTax { get; set; }

        /// <summary>
        /// Gets or sets the order total summary
        /// </summary>
        public decimal SumOrders { get; set; }

        /// <summary>
        /// Gets or sets the refunded amount summary
        /// </summary>
        public decimal SumRefundedAmount { get; set; }
    }
}
