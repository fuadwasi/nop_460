using System.Collections.Generic;
using Nop.Core.Domain.Catalog;
using Nop.Web.Framework.Models;

namespace Nop.Web.Models.Customer
{
    public partial record CompanyWebAttributeModel : BaseNopEntityModel
    {
        public CompanyWebAttributeModel()
        {
            Values = new List<CompanyWebAttributeValueModel>();
        }

        public string Name { get; set; }

        public bool IsRequired { get; set; }

        /// <summary>
        /// Default value for textboxes
        /// </summary>
        public string DefaultValue { get; set; }

        public AttributeControlType AttributeControlType { get; set; }

        public IList<CompanyWebAttributeValueModel> Values { get; set; }

    }

    public partial record CompanyWebAttributeValueModel : BaseNopEntityModel
    {
        public string Name { get; set; }

        public bool IsPreSelected { get; set; }
    }
}