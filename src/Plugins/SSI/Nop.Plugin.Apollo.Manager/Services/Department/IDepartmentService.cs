using System.Collections.Generic;
using System.Threading.Tasks;
using Nop.Core;

using Nop.Plugin.Apollo.Manager.Domain.Customers;
using Nop.Plugin.Apollo.Manager.Models.Departments;

namespace Nop.Plugin.Apollo.Manager.Services
{
    /// <summary>
    /// Shipping service interface
    /// </summary>
    public partial interface IDepartmentService
    {

        #region Utilities

        #endregion

        #region Methods

        #region Departments

        /// <summary>
        /// Gets a department
        /// </summary>
        /// <param name="departmentId">The department identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the department
        /// </returns>
        public Task<Department> GetDepartmentByIdAsync(int departmentId);

        /// <summary>
        /// Gets a department
        /// </summary>
        /// <param name="departmentId">The department identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the department
        /// </returns>
        public Task<Department> GetDepartmentByNameAsync(string name);

        /// <summary>
        /// Gets all departments
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of departments
        /// </returns>
        public Task<IList<Department>> GetAllDepartmentsAsync(bool showHidden = false, bool showAllCompany = false);

        /// <summary>
        /// Gets all departments
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of departments
        /// </returns>
        public Task<IList<Department>> GetAllDepartmentsAsync(DepartmentSearchModel searchModel);

        /// <summary>
        /// Inserts a department
        /// </summary>
        /// <param name="department">Department</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public Task InsertDepartmentAsync(Department department);

        /// <summary>
        /// Updates the department
        /// </summary>
        /// <param name="department">Department</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns>  
        public Task UpdateDepartmentAsync(Department department);

        /// <summary>
        /// Deletes a department
        /// </summary>
        /// <param name="department">The department</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public Task DeleteDepartmentAsync(Department department);

        #endregion

        #endregion
    }
}