using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

using Nop.Plugin.Apollo.Manager.Domain.Customers;
using Nop.Plugin.Apollo.Manager.Models.Positions;

namespace Nop.Plugin.Apollo.Manager.Factories
{
    /// <summary>
    /// Represents the shipping model factory
    /// </summary>
    public partial interface IPositionModelFactory
    {
        #region Utilities

        /// <summary>
        /// Prepare available positions
        /// </summary>
        /// <param name="items">Position items</param>
        /// <param name="withSpecialDefaultItem">Whether to insert the first special item for the default value</param>
        /// <param name="defaultItemText">Default item text; pass null to use default value of the default item text</param>
        /// <returns>A task that represents the asynchronous operation</returns>

        public Task PreparePositionsAsync(IList<SelectListItem> items, bool showAllCompany = false);

        #endregion

        /// <summary>
        /// Prepare position model
        /// </summary>
        /// <param name="model">Position model</param>
        /// <param name="position">Position</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>Position model</returns>
        public PositionModel PreparePositionModelAsync(PositionModel model, Position position, bool excludeProperties = false);

        /// <summary>
        /// Prepare position search model
        /// </summary>
        /// <param name="searchModel">Position search model</param>
        /// <returns>Position search model</returns>
        public Task<PositionSearchModel> PreparePositionSearchModelAsync(PositionSearchModel searchModel);

        /// <summary>
        /// Prepare paged position list model
        /// </summary>
        /// <param name="searchModel">Position search model</param>
        /// <returns>Position list model</returns>
        public Task<PositionListModel> PreparePositionListModelAsync(PositionSearchModel searchModel);

    }
}