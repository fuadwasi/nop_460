using Nop.Web.Framework.Models;

namespace Nop.Plugin.Apollo.Manager.Models
{
    public partial record ApolloManagerCheckoutCompletedModel : BaseNopModel
    {

        public ApolloManagerCheckoutCompletedModel()
        {
            CustomOrderNumber = "";
        }

        public int OrderId { get; set; }

        public string CustomOrderNumber { get; set; }

        public string Message { get; set; }

        public bool OnePageCheckoutEnabled { get; set; }

        public bool IsQuote { get; set; }
    }
}