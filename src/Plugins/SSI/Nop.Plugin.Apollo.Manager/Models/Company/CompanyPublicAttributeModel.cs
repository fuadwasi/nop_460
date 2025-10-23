using System.Collections.Generic;
using Nop.Core.Domain.Catalog;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.Apollo.Manager.Models.Customers
{
    public partial record CompanyPublicAttributeModel : BaseNopEntityModel
    {
        public CompanyPublicAttributeModel()
        {
            Values = new List<CompanyPublicAttributeValueModel>();
        }

        public string Name { get; set; }

        public bool IsRequired { get; set; }

        /// <summary>
        /// Default value for textboxes
        /// </summary>
        public string DefaultValue { get; set; }

        public AttributeControlType AttributeControlType { get; set; }

        public IList<CompanyPublicAttributeValueModel> Values { get; set; }

    }

    public partial record CompanyPublicAttributeValueModel : BaseNopEntityModel
    {
        public string Name { get; set; }

        public bool IsPreSelected { get; set; }
    }
}