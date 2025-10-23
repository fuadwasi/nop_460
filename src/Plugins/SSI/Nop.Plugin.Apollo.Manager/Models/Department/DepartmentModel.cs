using Nop.Web.Framework.Mvc.ModelBinding;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.Apollo.Manager.Models.Departments
{
    /// <summary>
    /// Represents a department model
    /// </summary>
    public partial record DepartmentModel : BaseNopEntityModel
    {
        #region Ctor

        public DepartmentModel()
        {
            CompanyName = string.Empty;
            Name = string.Empty;
            Description = string.Empty;
        }

        #endregion

        #region Properties

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Company")]
        public string CompanyName { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Name")]
        public string Name { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Description")]
        public string Description { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Active")]
        public bool Active { get; set; }

        #endregion
    }
}