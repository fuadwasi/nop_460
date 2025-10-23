using Nop.Web.Framework.Models;

namespace Nop.Plugin.Apollo.Manager.Models.Customers
{
    /// <summary>
    /// Represents a customer list model
    /// </summary>
    public partial record CompanyListModel : BasePagedListModel<CompanyModel>
    {
    }
}