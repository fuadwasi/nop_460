using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc.Routing;
using Nop.Web.Infrastructure;

namespace Nop.Plugin.Apollo.Manager
{
    public partial class RouteProvider : BaseRouteProvider, IRouteProvider
    {
        /// <summary>
        /// Register routes
        /// </summary>
        /// <param name="routeBuilder">Route builder</param>
        /// 
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            var lang = GetLanguageRoutePattern();

            endpointRouteBuilder.MapControllerRoute("Manager.CreateQuote",
                pattern: $"{lang}/Manager/CreateQuote",
                new { controller = "ApolloManager", action = "ManagerCreateQuote" });

            endpointRouteBuilder.MapControllerRoute("Manager.CreateCreditOrder",
                pattern: $"{lang}/Manager/CreateCreditOrder",
                new { controller = "ApolloManager", action = "ManagerCreateCreditOrder" });

            endpointRouteBuilder.MapControllerRoute(name: "Manager.Completed",
                pattern: $"{lang}/Manager/Completed/{{orderId:int?}}",
                defaults: new { controller = "ApolloManager", action = "CheckoutCompleted" });

            //customer account links
            endpointRouteBuilder.MapControllerRoute(name: "Manager.CreateOrder",
                pattern: $"{lang}/Manager/CreateOrder",
                defaults: new { controller = "ApolloManager", action = "ManagerCreateOrder" });

            endpointRouteBuilder.MapControllerRoute(name: ApolloManagerDefaults.CustomerMergeRouteName,
                pattern: "Admin/Manager/MergeCustomer",
                defaults: new { controller = "ApolloManager", action = "MergeCustomer" });

            endpointRouteBuilder.MapControllerRoute(name: ApolloManagerDefaults.SelectCustomerRouteName,
                pattern: "Admin/Manager/SelectCustomer",
                new { controller = "ApolloManager", action = "MergeSearchCustomer" });

            endpointRouteBuilder.MapControllerRoute("Nop.Plugin.Apollo.Manager.TransactionCreateOrUpdate",
                "Plugins/Transaction/TransactionCreateOrUpdate",
                new { controller = "Transaction", action = "TransactionCreateOrUpdate" });

            endpointRouteBuilder.MapControllerRoute("Nop.Plugin.Apollo.Manager.AccountTransactionCreate",
                "Plugins/AccountTransaction/AccountTransactionCreate",
                new { controller = "AccountTransaction", action = "AccountTransactionCreate" });

            endpointRouteBuilder.MapControllerRoute("Nop.Plugin.Apollo.Manager.AccountTransactionUpdate",
                "Plugins/AccountTransaction/AccountTransactionUpdate",
                new { controller = "AccountTransaction", action = "AccountTransactionUpdate" });

            endpointRouteBuilder.MapControllerRoute("Nop.Plugin.Apollo.Manager.CalculateBalance",
                "CalculateAccountBalance",
                new { controller = "AccountTransaction", action = "CalculateAccountBalance" });

            endpointRouteBuilder.MapControllerRoute("Nop.Plugin.Apollo.Manager.CalculatePayment",
                "CalculatePaymentAmount",
                new { controller = "AccountTransaction", action = "CalculatePaymentAmount" });
        }

        /// <summary>
        /// Gets a priority of route provider
        /// </summary>
        public int Priority
        {
            get { return 100; }
        }
    }
}
