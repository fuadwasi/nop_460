using Nop.Core;

namespace Nop.Plugin.Apollo.Manager.Domain.Customers
{
    /// <summary>
    /// Represents a department record
    /// </summary>
    public partial class Department : BaseEntity
    {

        /// <summary>
        /// Gets or sets the department name
        /// </summary>
        public string Name { get; set; }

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