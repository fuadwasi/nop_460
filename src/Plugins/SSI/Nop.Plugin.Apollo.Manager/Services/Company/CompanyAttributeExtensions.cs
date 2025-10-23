using Nop.Core.Domain.Catalog;

using Nop.Plugin.Apollo.Manager.Domain.Company;

namespace Nop.Plugin.Apollo.Manager.Services
{
    /// <summary>
    /// Extensions
    /// </summary>
    public static class CompanyAttributeExtensions
    {
        /// <summary>
        /// A value indicating whether this company attribute should have values
        /// </summary>
        /// <param name="companyAttribute">Company attribute</param>
        /// <returns>Result</returns>
        public static bool ShouldHaveValues(this CompanyAttribute companyAttribute)
        {
            if (companyAttribute == null)
                return false;

            if (companyAttribute.AttributeControlType == AttributeControlType.TextBox ||
                companyAttribute.AttributeControlType == AttributeControlType.MultilineTextbox ||
                companyAttribute.AttributeControlType == AttributeControlType.Datepicker ||
                companyAttribute.AttributeControlType == AttributeControlType.FileUpload)
                return false;

            //other attribute control types support values
            return true;
        }
    }
}
