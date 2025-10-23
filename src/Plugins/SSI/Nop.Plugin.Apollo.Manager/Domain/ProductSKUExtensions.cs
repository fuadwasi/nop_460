using System;
using Nop.Core;

namespace Nop.Plugin.Apollo.Manager.Data
{

    public class ProductSKUExtension : BaseEntity
    {
        public ProductSKUExtension()
        {
            Sku = string.Empty;
        }

        #region Properties

        /// <summary>
        /// Gets or sets the ProductId for the product these settings extend
        /// </summary>

        public string Sku { get; set; }

        /// <summary>
        /// Gets or sets the Link to Category Customer Role 
        /// </summary>

        public int CategoryCustomerRoleId { get; set; }

        /// <summary>
        /// Gets or sets the default purchase price of the item. Used with third party accounting systems.
        /// </summary>

        public decimal DefaultPurchasePrice { get; set; }

        /// <summary>
        /// Retail price for this Price Group
        /// </summary>

        public decimal Price { get; set; }

        /// <summary>
        /// Gets or sets the Promotion Price available between Dates 
        /// </summary>
        /// 
        public decimal PromoPrice { get; set; }

        /// <summary>
        /// Gets or sets the minimum order quantity requirement for this item. Customers will need to order at least this quantity to checkout
        /// </summary>
        public int Min { get; set; }

        /// <summary>
        /// Gets or sets the maximum order quantity for this item. Customers cannot order more than this quantity in checkout
        /// </summary>
        public int Max { get; set; }

        /// <summary>
        /// Gets or sets the quanaity this item can only be sold in multiples of this amount
        /// </summary>
        public int Multi { get; set; }

        /// <summary>
        /// Gets or sets the value when ordering a qty above this amount, customers will need to order in the multiplier qty specified.
        /// </summary>
        public int StartMulti { get; set; }

        /// <summary>
        /// Gets or sets the number of units contained in a standard pack
        /// </summary>
        public int UnitsPerPack { get; set; }

        /// <summary>
        ///     The maximum quantity in any one order
        /// </summary>
        public int MaximumQuantity { get; set; }

        /// <summary>
        ///  Gets or sets the Price on Appliation Flag - only displays price if stock available otherwise price is to be provided on application 
        /// </summary>
        public int PriceOnApplication { get; set; }

        /// <summary>
        /// Gets or sets the date that the promotion starts
        /// </summary>
        public DateTime? PromoStart { get; set; }

        /// <summary>
        /// Gets or sets the  date that the promotion ends
        /// </summary>
        public DateTime? PromoEnd { get; set; }

        /// <summary>
        /// Gets or sets the key for internal tagging of promotions. Used reporting and tracking purposes.
        /// </summary>
        public string PromotionTag { get; set; }

        #endregion

    }
}