using Nop.Web.Framework.Models;

namespace Nop.Plugin.Apollo.Manager.Models.Payments
{
    /// <summary>
    /// Represents an receipt list model
    /// </summary>
    public partial record ReceiptListModel : BasePagedListModel<ReceiptModel>
    {
    }
}