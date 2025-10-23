using Nop.Web.Framework.Models;

namespace Nop.Plugin.Apollo.Manager.Models.Company
{
    /// <summary>
    /// Represents a company attribute list model
    /// </summary>
    public partial record CompanyAttributeListModel : BasePagedListModel<CompanyAttributeModel>
    {
    }
}