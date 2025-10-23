using Nop.Web.Framework.Models;

namespace Nop.Plugin.Apollo.Manager.Models.Company
{
    /// <summary>
    /// Represents a company attribute value list model
    /// </summary>
    public partial record CompanyAttributeValueListModel : BasePagedListModel<CompanyAttributeValueModel>
    {
    }
}