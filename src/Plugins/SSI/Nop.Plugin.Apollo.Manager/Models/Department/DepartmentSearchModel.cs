using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Apollo.Manager.Models.Departments
{
    /// <summary>
    /// Represents a department search model
    /// </summary>
    public partial record DepartmentSearchModel : BaseSearchModel
    {
        [NopResourceDisplayName("Plugins.Apollo.Manager.SearchName")]
        public string SearchName { get; set; }

        public int CustomerId { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Active")]
        public bool Active { get; set; }
    }
}