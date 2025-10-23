using Nop.Web.Framework.Models;

namespace Nop.Plugin.Apollo.Manager.Models.Departments
{
    /// <summary>
    /// Represents a department list model
    /// </summary>
    public partial record DepartmentListModel : BasePagedListModel<DepartmentModel>
    {
    }
}