using Nop.Web.Framework.Models;

namespace Nop.Plugin.Apollo.Manager.Models.Payments
{
    /// <summary>
    /// Represents a payment list model
    /// </summary>
    public partial record PaymentListModel : BasePagedListModel<PaymentModel>
    {
    }
}