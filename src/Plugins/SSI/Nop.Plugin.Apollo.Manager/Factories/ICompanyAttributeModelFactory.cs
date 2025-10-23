using System.Collections.Generic;
using System.Threading.Tasks;

using Nop.Core.Domain.Customers;

using Nop.Plugin.Apollo.Manager.Domain.Company;
using Nop.Plugin.Apollo.Manager.Models.Company;
using Nop.Web.Models.Customer;

namespace Nop.Plugin.Apollo.Manager.Factories
{
    /// <summary>
    /// Represents the company attribute model factory
    /// </summary>
    public partial interface ICompanyAttributeModelFactory
    {
        /// <summary>
        /// Prepare company attribute search model
        /// </summary>
        /// <param name="searchModel">Company attribute search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attribute search model
        /// </returns>
        Task<CompanyAttributeSearchModel> PrepareCompanyAttributeSearchModelAsync(CompanyAttributeSearchModel searchModel);

        /// <summary>
        /// Prepare paged company attribute list model
        /// </summary>
        /// <param name="searchModel">Company attribute search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attribute list model
        /// </returns>
        Task<CompanyAttributeListModel> PrepareCompanyAttributeListModelAsync(CompanyAttributeSearchModel searchModel);

        /// <summary>
        /// Prepare company attribute model
        /// </summary>
        /// <param name="model">Company attribute model</param>
        /// <param name="companyAttribute">Company attribute</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attribute model
        /// </returns>
        Task<CompanyAttributeModel> PrepareCompanyAttributeModelAsync(CompanyAttributeModel model,
            CompanyAttribute companyAttribute, bool excludeProperties = false);

        /// <summary>
        /// Prepare paged company attribute value list model
        /// </summary>
        /// <param name="searchModel">Company attribute value search model</param>
        /// <param name="companyAttribute">Company attribute</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attribute value list model
        /// </returns>
        Task<CompanyAttributeValueListModel> PrepareCompanyAttributeValueListModelAsync(CompanyAttributeValueSearchModel searchModel,
            CompanyAttribute companyAttribute);

        /// <summary>
        /// Prepare company attribute value model
        /// </summary>
        /// <param name="model">Company attribute value model</param>
        /// <param name="companyAttribute">Company attribute</param>
        /// <param name="companyAttributeValue">Company attribute value</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attribute value model
        /// </returns>
        Task<CompanyAttributeValueModel> PrepareCompanyAttributeValueModelAsync(CompanyAttributeValueModel model,
            CompanyAttribute companyAttribute, CompanyAttributeValue companyAttributeValue, bool excludeProperties = false);

        /// <summary>
        /// Prepare the custom company attribute models
        /// </summary>
        /// <param name="customer">Customer</param>
        /// <param name="overrideAttributesXml">Overridden customer attributes in XML format; pass null to use CustomCompanyAttributes of customer</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of the customer attribute model
        /// </returns>
        public Task<IList<CompanyWebAttributeModel>> PrepareCustomCompanyAttributesAsync(Customer customer, string overrideAttributesXml = "");
    }
}