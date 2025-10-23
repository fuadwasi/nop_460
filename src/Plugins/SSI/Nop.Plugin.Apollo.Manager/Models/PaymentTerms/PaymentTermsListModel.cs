using Nop.Web.Framework.Models;

namespace Nop.Plugin.Apollo.Manager.Models.PaymentTerms
{
    /// <summary>
    /// Represents a payment terms list model
    /// </summary>
    public partial record PaymentTermsListModel : BasePagedListModel<PaymentTermsModel>
    {
    }
}