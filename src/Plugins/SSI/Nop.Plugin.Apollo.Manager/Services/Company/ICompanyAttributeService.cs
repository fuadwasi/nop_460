using System.Collections.Generic;
using System.Threading.Tasks;

using Nop.Plugin.Apollo.Manager.Domain.Company;

namespace Nop.Plugin.Apollo.Manager.Services
{
    /// <summary>
    /// Company attribute service
    /// </summary>
    public partial interface ICompanyAttributeService
    {
        /// <summary>
        /// Deletes a company attribute
        /// </summary>
        /// <param name="companyAttribute">Company attribute</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task DeleteCompanyAttributeAsync(CompanyAttribute companyAttribute);

        /// <summary>
        /// Gets all company attributes
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attributes
        /// </returns>
        Task<IList<CompanyAttribute>> GetAllCompanyAttributesAsync();

        /// <summary>
        /// Gets a company attribute 
        /// </summary>
        /// <param name="companyAttributeId">Company attribute identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attribute
        /// </returns>
        Task<CompanyAttribute> GetCompanyAttributeByIdAsync(int companyAttributeId);

        /// <summary>
        /// Inserts a company attribute
        /// </summary>
        /// <param name="companyAttribute">Company attribute</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task InsertCompanyAttributeAsync(CompanyAttribute companyAttribute);

        /// <summary>
        /// Updates the company attribute
        /// </summary>
        /// <param name="companyAttribute">Company attribute</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task UpdateCompanyAttributeAsync(CompanyAttribute companyAttribute);

        /// <summary>
        /// Deletes a company attribute value
        /// </summary>
        /// <param name="companyAttributeValue">Company attribute value</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task DeleteCompanyAttributeValueAsync(CompanyAttributeValue companyAttributeValue);

        /// <summary>
        /// Gets company attribute values by company attribute identifier
        /// </summary>
        /// <param name="companyAttributeId">The company attribute identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attribute values
        /// </returns>
        Task<IList<CompanyAttributeValue>> GetCompanyAttributeValuesAsync(int companyAttributeId);

        /// <summary>
        /// Gets a company attribute value
        /// </summary>
        /// <param name="companyAttributeValueId">Company attribute value identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attribute value
        /// </returns>
        Task<CompanyAttributeValue> GetCompanyAttributeValueByIdAsync(int companyAttributeValueId);

        /// <summary>
        /// Inserts a company attribute value
        /// </summary>
        /// <param name="companyAttributeValue">Company attribute value</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task InsertCompanyAttributeValueAsync(CompanyAttributeValue companyAttributeValue);

        /// <summary>
        /// Updates the company attribute value
        /// </summary>
        /// <param name="companyAttributeValue">Company attribute value</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task UpdateCompanyAttributeValueAsync(CompanyAttributeValue companyAttributeValue);
    }
}
