using Nop.Web.Framework.Models;

namespace Nop.Plugin.Apollo.Manager.Models.Positions
{
    /// <summary>
    /// Represents a position list model
    /// </summary>
    public partial record PositionListModel : BasePagedListModel<PositionModel>
    {
    }
}