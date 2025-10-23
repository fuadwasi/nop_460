using System.Collections.Generic;
using System.Threading.Tasks;

using Nop.Plugin.Apollo.Manager.Domain.Company;

namespace Nop.Plugin.Apollo.Manager.Services
{
    /// <summary>
    /// Company attribute parser interface
    /// </summary>
    public partial interface ICompanyAttributeParser
    {
        /// <summary>
        /// Gets selected company attributes
        /// </summary>
        /// <param name="attributesXml">Attributes in XML format</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the selected company attributes
        /// </returns>
        Task<IList<CompanyAttribute>> ParseCompanyAttributesAsync(string attributesXml);

        /// <summary>
        /// Get company attribute values
        /// </summary>
        /// <param name="attributesXml">Attributes in XML format</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the company attribute values
        /// </returns>
        Task<IList<CompanyAttributeValue>> ParseCompanyAttributeValuesAsync(string attributesXml);

        /// <summary>
        /// Gets selected company attribute value
        /// </summary>
        /// <param name="attributesXml">Attributes in XML format</param>
        /// <param name="companyAttributeId">Company attribute identifier</param>
        /// <returns>Company attribute value</returns>
        IList<string> ParseValues(string attributesXml, int companyAttributeId);

        /// <summary>
        /// Adds an attribute
        /// </summary>
        /// <param name="attributesXml">Attributes in XML format</param>
        /// <param name="ca">Company attribute</param>
        /// <param name="value">Value</param>
        /// <returns>Attributes</returns>
        string AddCompanyAttribute(string attributesXml, CompanyAttribute ca, string value);

        /// <summary>
        /// Validates company attributes
        /// </summary>
        /// <param name="attributesXml">Attributes in XML format</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the warnings
        /// </returns>
        Task<IList<string>> GetAttributeWarningsAsync(string attributesXml);
    }
}
