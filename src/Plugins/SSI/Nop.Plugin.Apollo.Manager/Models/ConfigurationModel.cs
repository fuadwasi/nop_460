using System.ComponentModel.DataAnnotations;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Apollo.Manager.Models
{
    public record ConfigurationModel : BaseNopModel
    {
        public ConfigurationModel()
        {
            PublicKey = string.Empty;
            PrivateKey = string.Empty;
            SystemEmail = string.Empty;
            CompanyName = string.Empty;
        }

        [NopResourceDisplayName("Plugins.Apollo.Manager.PublicKey")]
        public string PublicKey { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.PrivateKey")]
        public string PrivateKey { get; set; }

        public int ActiveStoreScopeConfiguration { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.Enabled")]
        public bool Enabled { get; set; }
        public bool Enabled_OverrideForStore { get; set; }

        [DataType(DataType.EmailAddress)]
        [NopResourceDisplayName("Plugins.Apollo.Manager.SystemEmail")]
        public string SystemEmail { get; set; }
        public bool SystemEmail_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.CompanyName")]
        public string CompanyName { get; set; }
        public bool CompanyName_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.DeleteCustomerOnMerge")]
        public bool DeleteCustomerOnMerge { get; set; }
        public bool DeleteCustomerOnMerge_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.CreateCompanyOrders")]
        public bool CreateCompanyOrders { get; set; }
        public bool CreateCompanyOrders_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.AllowQuoteOrders")]
        public bool AllowQuoteOrders { get; set; }
        public bool AllowQuoteOrders_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.AllowCreditOrders")]
        public bool AllowCreditOrders { get; set; }
        public bool AllowCreditOrders_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.DefaultCreditAccountNumber")]
        public string DefaultCreditAccountNumber { get; set; }
        public bool DefaultCreditAccountNumber_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.TradeDebtorsAccountNumber")]
        public string TradeDebtorsAccountNumber { get; set; }
        public bool TradeDebtorsAccountNumber_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.TradeCreditorsAccountNumber")]
        public string TradeCreditorsAccountNumber { get; set; }
        public bool TradeCreditorsAccountNumber_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.DefaultSalesAccountNumber")]
        public string DefaultSalesAccountNumber { get; set; }
        public bool DefaultSalesAccountNumber_OverrideForStore { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.DefaultExpencesAccountNumber")]
        public string DefaultExpencesAccountNumber { get; set; }
        public bool DefaultExpencesAccountNumber_OverrideForStore { get; set; }

        // System 

        [NopResourceDisplayName("Plugins.Apollo.Manager.TestMode")]
        public bool TestMode { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.DeleteTablesonUninstall")]
        public bool DeleteTablesonUninstall { get; set; }

        [NopResourceDisplayName("Plugins.Apollo.Manager.DeleteConfigurationDataonUninstall")]
        public bool DeleteConfigurationDataonUninstall { get; set; }


    }
}
