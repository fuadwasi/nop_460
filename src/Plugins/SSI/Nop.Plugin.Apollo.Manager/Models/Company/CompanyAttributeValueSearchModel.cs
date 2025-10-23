using Nop.Web.Framework.Models;

namespace Nop.Plugin.Apollo.Manager.Models.Company
{
    /// <summary>
    /// Represents a company attribute value search model
    /// </summary>
    public partial record CompanyAttributeValueSearchModel : BaseSearchModel
    {
        #region Properties

        public int CompanyAttributeId { get; set; }

        #endregion
    }
}