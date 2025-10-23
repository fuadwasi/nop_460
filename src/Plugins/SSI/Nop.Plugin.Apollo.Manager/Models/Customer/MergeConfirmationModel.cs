using Nop.Web.Framework.Models;

namespace Nop.Plugin.Apollo.Manager.Models.Customers
{
    /// <summary>
    /// Delete confirmation model
    /// </summary>
    public record MergeConfirmationModel : BaseNopModel
    {
        /// <summary>
        /// Identifier
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Controller name
        /// </summary>
        public string ControllerName { get; set; }

        /// <summary>
        /// Action name
        /// </summary>
        public string ActionName { get; set; }

        /// <summary>
        /// Window ID
        /// </summary>
        public string WindowId { get; set; }
    }
}