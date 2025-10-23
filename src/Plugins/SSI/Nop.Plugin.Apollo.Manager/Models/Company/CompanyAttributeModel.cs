using System.Collections.Generic;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Apollo.Manager.Models.Company
{
    /// <summary>
    /// Represents a company attribute model
    /// </summary>
    public partial record CompanyAttributeModel : BaseNopEntityModel, ILocalizedModel<CompanyAttributeLocalizedModel>
    {
        #region Ctor

        public CompanyAttributeModel()
        {
            Locales = new List<CompanyAttributeLocalizedModel>();
            CompanyAttributeValueSearchModel = new CompanyAttributeValueSearchModel();
        }

        #endregion

        #region Properties

        [NopResourceDisplayName("Plugins.Apollo.Manager.CompanyAttributes.Fields.Name")]
        public string Name { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.CompanyAttributes.Fields.IsRequired")]
        public bool IsRequired { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.CompanyAttributes.Fields.AttributeControlType")]
        public int AttributeControlTypeId { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.CompanyAttributes.Fields.AttributeControlType")]
        public string AttributeControlTypeName { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.CompanyAttributes.Fields.DisplayOrder")]
        public int DisplayOrder { get; set; }

        public IList<CompanyAttributeLocalizedModel> Locales { get; set; }

        public CompanyAttributeValueSearchModel CompanyAttributeValueSearchModel { get; set; }

        #endregion
    }

    public partial record CompanyAttributeLocalizedModel : ILocalizedLocaleModel
    {
        public int LanguageId { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.CompanyAttributes.Fields.Name")]
        public string Name { get; set; }
    }
}