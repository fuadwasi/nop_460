using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Apollo.Manager.Models.PaymentTerms
{
    /// <summary>
    /// Represents a position search model
    /// </summary>
    public partial record PaymentTermsSearchModel : BaseSearchModel
    {
        [NopResourceDisplayName("Plugins.Apollo.Manager.SearchName")]
        public string SearchName { get; set; }

        public int CustomerId { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Active")]
        public bool Active { get; set; }
    }
}