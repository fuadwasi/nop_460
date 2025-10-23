using Nop.Web.Framework.Models;

namespace Nop.Plugin.Apollo.Manager.Models.Accounts
{
    /// <summary>
    /// Represents a transaction list model
    /// </summary>
    public partial record TransactionListModel : BasePagedListModel<TransactionModel>
    {
    }
}