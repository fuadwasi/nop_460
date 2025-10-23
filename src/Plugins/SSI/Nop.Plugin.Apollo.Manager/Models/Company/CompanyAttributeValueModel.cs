using System.Collections.Generic;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Apollo.Manager.Models.Company
{
    /// <summary>
    /// Represents a company attribute value model
    /// </summary>
    public partial record CompanyAttributeValueModel : BaseNopEntityModel, ILocalizedModel<CompanyAttributeValueLocalizedModel>
    {
        #region Ctor

        public CompanyAttributeValueModel()
        {
            Locales = new List<CompanyAttributeValueLocalizedModel>();
        }

        #endregion

        #region Properties

        public int CompanyAttributeId { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.CompanyAttributes.Values.Fields.Name")]
        public string Name { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.CompanyAttributes.Values.Fields.IsPreSelected")]
        public bool IsPreSelected { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.CompanyAttributes.Values.Fields.DisplayOrder")]
        public int DisplayOrder {get;set;}

        public IList<CompanyAttributeValueLocalizedModel> Locales { get; set; }

        #endregion
    }

    public partial record CompanyAttributeValueLocalizedModel : ILocalizedLocaleModel
    {
        public int LanguageId { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.CompanyAttributes.Values.Fields.Name")]
        public string Name { get; set; }
    }
}