using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Apollo.Manager.Models.Accounts
{
    /// <summary>
    /// Represents a account search model
    /// </summary>
    public partial record AccountSearchModel : BaseSearchModel
    {
        public string Id { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.SearchName")]
        public string SearchName { get; set; }

        public int AccountId { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Active")]
        public bool Active { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Transaction.Reconciled")]
        public bool Reconciled { get; set; }

        public bool Deleted { get; set; }
    }
}