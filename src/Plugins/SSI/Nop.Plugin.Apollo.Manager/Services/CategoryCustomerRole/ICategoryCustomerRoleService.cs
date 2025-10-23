using System.Collections.Generic;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Discounts;
using Nop.Plugin.Apollo.Manager.Data;
using Nop.Plugin.Apollo.Manager.Models.CategoryCustomerRole;

namespace Nop.Plugin.Apollo.Manager.Services
{
    /// <summary>
    /// Category service interface
    /// </summary>
    public partial interface ICategoryCustomerRoleService
    {
        #region Utilities

        #endregion

        #region Methods

        /// <summary>
        /// Gets all category customer roles
        /// </summary>
        /// <param name="searchModel">CategoryCustomerRole search model</param>
        /// <param name="categories">Categories list</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of category customer roles
        /// </returns>
        public Task<IList<CategoryCustomerRole>> GetAllCategoryCustomerRolesAsync(CategoryCustomerRoleSearchModel searchModel, IList<Category> categories);

        /// <summary>
        /// Gets all category customer roles list
        /// </summary>
        /// <param name="categoryId">Category identifier</param>
        /// <param name="customerId">Customer identifier</param>
        /// <param name="customerRoleId">CustomerRole identifier</param>
        /// <param name="showHidden">A value indicating whether to show hidden records</param>
        /// <param name="overridePublished">
        /// null - process "Published" property according to "showHidden" parameter
        /// true - load only "Published" products
        /// false - load only "Unpublished" products
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the category customer roles
        /// </returns>
        public IList<CategoryCustomerRole> GetAllCategoryCustomerRoles(int categoryId = 0,
            int customerId = 0, int customerRoleId = 0,
            bool showHidden = false, bool? overridePublished = null);

        /// <summary>
        /// Gets all category customer roles as a paged list
        /// </summary>
        /// <param name="categoryId">Category identifier</param>
        /// <param name="customerId">Customer identifier</param>
        /// <param name="customerRoleId">CustomerRole identifier</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="showHidden">A value indicating whether to show hidden records</param>
        /// <param name="overridePublished">
        /// null - process "Published" property according to "showHidden" parameter
        /// true - load only "Published" products
        /// false - load only "Unpublished" products
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the category customer roles
        /// </returns>
        public Task<IPagedList<CategoryCustomerRole>> GetAllCategoryCustomerRolesAsync(int categoryId, int customerId, int customerRoleId,
            int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false, bool? overridePublished = null);

        /// <summary>
        /// Delete category customer role
        /// </summary>
        /// <param name="categoryCustomerRole">CategoryCustomerRole</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public Task DeleteCategoryCustomerRoleAsync(CategoryCustomerRole categoryCustomerRole);

        /// <summary>
        /// Delete category customer roles
        /// </summary>
        /// <param name="categoryCustomerRoles">CategoryCustomerRoles</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public Task DeleteCategoryCustomerRolesAsync(IList<CategoryCustomerRole> categoryCustomerRoles);

        /// <summary>
        /// Gets a categoryCustomerRole
        /// </summary>
        /// <param name="categoryCustomerRoleId">CategoryCustomerRole identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the categoryCustomerRole
        /// </returns>
        public Task<CategoryCustomerRole> GetCategoryCustomerRoleByIdAsync(int categoryCustomerRoleId);

        /// <summary>
        /// Inserts categoryCustomerRole
        /// </summary>
        /// <param name="categoryCustomerRole">CategoryCustomerRole</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public  Task InsertCategoryCustomerRoleAsync(CategoryCustomerRole categoryCustomerRole);

        /// <summary>
        /// Updates the categoryCustomerRole
        /// </summary>
        /// <param name="categoryCustomerRole">CategoryCustomerRole</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public Task UpdateCategoryCustomerRoleAsync(CategoryCustomerRole categoryCustomerRole);
        /// <summary>
        /// Gets categories by identifier
        /// </summary>
        /// <param name="categoryCustomerRoleIds">CategoryCustomerRole identifiers</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the categories
        /// </returns>
        public Task<IList<CategoryCustomerRole>> GetCategoryCustomerRoleByIdsAsync(int[] categoryCustomerRoleIds);

        #endregion

    }
}