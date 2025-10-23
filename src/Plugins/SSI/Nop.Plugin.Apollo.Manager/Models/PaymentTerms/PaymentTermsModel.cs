using System.Collections.Generic;
using Nop.Web.Areas.Admin.Models.Common;
using Nop.Web.Framework.Mvc.ModelBinding;
using Nop.Web.Framework.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Nop.Plugin.Apollo.Manager.Models.PaymentTerms
{
    /// <summary>
    /// Represents a position model
    /// </summary>
    public partial record PaymentTermsModel : BaseNopEntityModel
    {
        #region Ctor

        public PaymentTermsModel()
        {
            CompanyName = string.Empty;
            Name = string.Empty;
            Description = string.Empty;
        }

        #endregion

        #region Properties

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Company")]
        public string CompanyName { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Name")]
        public string Name { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Period")]
        public int Period { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Description")]
        public string Description { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Fields.Active")]
        public bool Active { get; set; }

        #endregion
    }
}