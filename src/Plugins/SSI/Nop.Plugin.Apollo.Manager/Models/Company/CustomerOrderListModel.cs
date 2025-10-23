using Nop.Plugin.Apollo.Manager.Models.Customers;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.Apollo.Manager.Models.Customers
{
    /// <summary>
    /// Represents a customer order list model
    /// </summary>
    public partial record CompanyOrderListModel : BasePagedListModel<CompanyOrderModel>
    {
    }
}