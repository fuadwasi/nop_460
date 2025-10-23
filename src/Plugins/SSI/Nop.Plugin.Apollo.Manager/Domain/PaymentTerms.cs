using Nop.Core;

namespace Nop.Plugin.Apollo.Manager.Domain.Customers
{
    /// <summary>
    /// Represents a position record
    /// </summary>
    public partial class PaymentTerms : BaseEntity
    {

        /// <summary>
        /// Gets or sets the payment terms name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the period in days
        /// </summary>
        public int Period { get; set; }

        /// <summary>
        /// Gets or sets the addmininstration comment
        /// </summary>
        public string Description { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether the entity is active
        /// </summary>
        public bool Active { get; set; }

    }
}