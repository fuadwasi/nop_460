using System.Diagnostics;
using Nop.Core.Configuration;
using StackExchange.Redis;

namespace Nop.Plugin.Apollo.Manager.Settings
{
    public class ApolloManagerSettings : ISettings
    {
        /// <summary>
        /// Gets or sets the Enable flag
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// Gets or sets the system customer Id
        /// </summary>
        public int SystemCustomerId { get; set; }

        /// <summary>
        /// Gets or sets the delete customer on merge flag
        /// </summary>
        public bool DeleteCustomerOnMerge { get; set; }

        /// <summary>
        /// Gets or sets the create company orders flag
        /// </summary>
        public bool CreateCompanyOrders { get; set; }

        /// <summary>
        /// Gets or sets the allow quote orders option in checkout
        /// </summary>
        public bool AllowQuoteOrders { get; set; }

        /// <summary>
        /// Gets or sets the allow pay by credit option in checkout
        /// </summary>
        public bool AllowCreditOrders { get; set; }

        /// <summary>
        /// Gets or sets the supported themes
        /// </summary>
        public string SupportedStoreThemes { get; set; }

        /// <summary>
        /// Gets or sets the Security Public Key
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// Gets or sets the Security Private Key
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// Gets or sets the Enable flag
        /// </summary>
        public bool TestMode { get; set; }

        /// <summary>
        /// Gets or sets the delete tables on uninstall
        /// </summary>
        public bool DeleteTablesonUninstall { get; set; }

        /// <summary>
        /// Gets or sets the delete configuration data on uninstall
        /// </summary>
        public bool DeleteConfigurationDataonUninstall { get; set; }

        /// <summary>
        /// Gets or sets the sytstem email and customer for a store
        /// </summary>
        public string SystemEmail { get; set; }

        /// <summary>
        /// Gets or sets the sytstem company name for a store
        /// </summary>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the default credit account number - 1-1000
        /// </summary>
        public string DefaultCreditAccountNumber { get; set; }

        /// <summary>
        /// Gets or sets the trade debtors account number - 1-2000
        /// </summary>
        public string TradeDebtorsAccountNumber { get; set; }

        /// <summary>
        /// Gets or sets the trade creditors account number - 2-1000
        /// </summary>
        public string TradeCreditorsAccountNumber { get; set; }

        /// <summary>
        /// Gets or sets the default sales account number - 4-1000
        /// </summary>
        public string DefaultSalesAccountNumber { get; set; }

        /// <summary>
        /// Gets or sets the default expence account number - 6-1000
        /// </summary>
        public string DefaultExpencesAccountNumber { get; set; }

        /// <summary>
        /// Gets or sets the logo size for invocies
        /// </summary>
        public float LogoSize { get; set; }

        /// <summary>
        /// Gets or sets the color for the invocie font
        /// </summary>
        public string InvoiceFontColor { get; set; }

        /// <summary>
        /// Gets or sets the invoice forn filename
        /// </summary>
        public string FontFileName { get; set; }

        /// <summary>
        /// Gets or sets the report type
        /// </summary>
        public string ReportType { get; set; }

    }


    public class ApolloManagerOrderStatusColorSettings : ISettings
    {

        public ApolloManagerOrderStatusColorSettings()
        {
            CustomOrderStatusPending = "#f39b12";           // Yellow
            CustomOrderStatusProcessing = "#00c0ef";        // Blue
            CustomOrderStatusComplete = "#00a65a";          // Green
            CustomOrderStatusCancelled = "#FF0000";         // Red
            CustomOrderStatusQuote = "#7600bc";             // Purple,
            CustomOrderStatusPick = "#cd5c5c";              // IndianRed
            CustomOrderStatusPack = "#964B00";              // Brown;
            CustomOrderStatusPendingDispatch = "#8B0000";   // DarkRed
            CustomOrderStatusPendingPickup = "#dc143c";     // Crimson
            CustomOrderStatusDispatch = "#006400";          // DarkGreen
            CustomOrderStatusOnHold = "#808000";            // Olive
            CustomOrderStatusNewBackorder = "#00FFFF";      // Aqua
            CustomOrderStatusBackorder = "#008B8B"; // DarkCyan
        }

        public string CustomOrderStatusPending { get; set; }

        public string CustomOrderStatusProcessing { get; set; }

        public string CustomOrderStatusComplete { get; set; }

        public string CustomOrderStatusCancelled { get; set; }

        public string CustomOrderStatusQuote { get; set; }

        public string CustomOrderStatusPick { get; set; }

        public string CustomOrderStatusPack { get; set; }

        public string CustomOrderStatusPendingPickup { get; set; }

        public string CustomOrderStatusPendingDispatch { get; set; }

        public string CustomOrderStatusDispatch { get; set; }

        public string CustomOrderStatusOnHold { get; set; }

        public string CustomOrderStatusNewBackorder { get; set; }

        public string CustomOrderStatusBackorder { get; set; }

    }

    public class ApolloManagerTransactionStatusColorSettings : ISettings
    {

        public ApolloManagerTransactionStatusColorSettings()
        {
            Adjustment = "#f39b12";    // Yellow
            Cancel = "#00c0ef";        // Blue
            Credit = "#00a65a";        // Green
            Debit = "#FF0000";         // Red
            Discount = "#7600bc";      // Purple,
            Payment = "#cd5c5c";       // IndianRed
            Purchase = "#964B00";      // Brown;
            Receipt = "#8B0000";       // DarkRed
            Refund = "#dc143c";        // Crimson
            Sale = "#006400";          // DarkGreen
            Tax = "#808000";           // Olive
            Transfer = "#00FFFF";      // Aqua
            Void = "#008B8B";          // DarkCyan
        }

        public string Adjustment { get; set; }

        public string Cancel { get; set; }

        public string Credit { get; set; }

        public string Debit { get; set; }

        public string Discount { get; set; }

        public string Purchase { get; set; }

        public string Payment { get; set; }

        public string Receipt { get; set; }

        public string Refund { get; set; }

        public string Sale { get; set; }

        public string Tax { get; set; }

        public string Transfer { get; set; }

        public string Void { get; set; }


    }
}