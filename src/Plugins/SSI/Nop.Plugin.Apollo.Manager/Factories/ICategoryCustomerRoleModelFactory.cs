using System.Threading.Tasks;
using Nop.Core.Domain.Catalog;
using Nop.Plugin.Apollo.Manager.Models.CategoryCustomerRole;
using Nop.Web.Areas.Admin.Models.Catalog;

namespace Nop.Plugin.Apollo.Manager.Factories
{
    /// <summary>
    /// Represents the category customer role model factory
    /// </summary>
    public partial interface ICategoryCustomerRoleModelFactory
    {

        /// <summary>
        /// Prepare category customer role search model
        /// </summary>
        /// <param name="searchModel">Category Customer Role search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the category search model
        /// </returns>
        public Task<CategoryCustomerRoleSearchModel> PrepareCategoryCustomerRoleSearchModelAsync(CategoryCustomerRoleSearchModel searchModel);

        /// <summary>
        /// Prepare paged category customer role list model
        /// </summary>
        /// <param name="searchModel">Category Customer Role search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the category list model
        /// </returns>
        public Task<CategoryCustomerRoleListModel> PrepareCategoryCustomerRoleListModelAsync(CategoryCustomerRoleSearchModel searchModel);

        /// <summary>
        /// Prepare category customer role model
        /// </summary>
        /// <param name="model">Category Customer Role model</param>
        /// <param name="category">Category</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the category model
        /// </returns>
        public Task<CategoryCustomerRoleModel> PrepareCategoryCustomerRoleModelAsync(CategoryCustomerRoleModel model, Category category, bool excludeProperties = false);

    }
}