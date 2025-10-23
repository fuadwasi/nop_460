using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

using Nop.Web.Areas.Admin.Models.Common;
using Nop.Core.Domain.Common;

using Nop.Plugin.Apollo.Manager.Domain.Customers;
using Nop.Plugin.Apollo.Manager.Models.Departments;

namespace Nop.Plugin.Apollo.Manager.Factories
{
    /// <summary>
    /// Represents the shipping model factory
    /// </summary>
    public partial interface IDepartmentModelFactory
    {
        #region Utilities

        /// <summary>
        /// Prepare available departments
        /// </summary>
        /// <param name="items">Department items</param>
        /// <param name="withSpecialDefaultItem">Whether to insert the first special item for the default value</param>
        /// <param name="defaultItemText">Default item text; pass null to use default value of the default item text</param>
        /// <returns>A task that represents the asynchronous operation</returns>

        public Task PrepareDepartmentsAsync(IList<SelectListItem> items, bool showAllCompany = false);

        #endregion

        /// <summary>
        /// Prepare department model
        /// </summary>
        /// <param name="model">Department model</param>
        /// <param name="department">Department</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>Department model</returns>
        public DepartmentModel PrepareDepartmentModelAsync(DepartmentModel model, Department department, bool excludeProperties = false);

        /// <summary>
        /// Prepare department search model
        /// </summary>
        /// <param name="searchModel">Department search model</param>
        /// <returns>Department search model</returns>
        public Task<DepartmentSearchModel> PrepareDepartmentSearchModelAsync(DepartmentSearchModel searchModel);

        /// <summary>
        /// Prepare paged department list model
        /// </summary>
        /// <param name="searchModel">Department search model</param>
        /// <returns>Department list model</returns>
        public Task<DepartmentListModel> PrepareDepartmentListModelAsync(DepartmentSearchModel searchModel);

    }
}