using Nop.Web.Framework.Models;

namespace Nop.Plugin.Apollo.Manager.Models.Accounts
{
    /// <summary>
    /// Represents a account list model
    /// </summary>
    public partial record AccountListModel : BasePagedListModel<AccountModel>
    {
    }
}