using System;
using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Nop.Core.Infrastructure;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Orders;

using Nop.Web.Areas.Admin.Factories;

using Nop.Plugin.Apollo.Manager.Controllers;
using Nop.Plugin.Apollo.Manager.Services;
using Nop.Plugin.Apollo.Manager.Factories;

namespace Nop.Plugin.Apollo.Manager.Infrastructure
{
    /// <summary>
    /// Represents object for the configuring services on application startup
    /// </summary>
    public class NopStartup : INopStartup
    {
        /// <summary>
        /// Add and configure any of the middleware
        /// </summary>
        /// <param name="services">Collection of service descriptors</param>
        /// <param name="configuration">Configuration of the application</param>
        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IApolloManagerService, ApolloManagerService>();
            services.AddScoped<IManagerModelFactory, ManagerModelFactory>();

            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IDepartmentModelFactory, DepartmentModelFactory>();

            services.AddScoped<IPositionService, PositionService>();
            services.AddScoped<IPositionModelFactory, PositionModelFactory>();

            services.AddScoped<IPaymentTermsService, PaymentTermsService>();
            services.AddScoped<IPaymentTermsModelFactory, PaymentTermsModelFactory>();

            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IAccountModelFactory, AccountModelFactory>();
            services.AddScoped<Nop.Plugin.Apollo.Manager.Factories.IPaymentModelFactory, 
                Nop.Plugin.Apollo.Manager.Factories.PaymentModelFactory>();

            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<ICompanyModelFactory, CompanyModelFactory>();

            services.AddScoped<IApolloManagerModelFactory, ApolloManagerModelFactory>();

            services.AddScoped<IApolloManagerInstallService, ApolloManagerInstallService>();

            services.AddScoped<IManagerOrderReportService, ManagerOrderReportService>();

            services.AddScoped<IEntityGroupService, EntityGroupService>();

            services.AddScoped<IOrderModelFactory, CustomOrderModelFactory>();

            services.AddScoped<ICustomerService, CustomCustomerService>();

            services.AddScoped<ICustomOrderService, CustomOrderService>();

            services.AddScoped<IPdfService, CustomPdfService>();
            services.AddScoped<IApolloManagerPdfService, ApolloManagerPdfService>();

            services.AddScoped<IOrderProcessingService, ApolloManagerOrderProcessingService>();

            services.AddScoped<ICompanyAttributeFormatter, CompanyAttributeFormatter>();
            services.AddScoped<ICompanyAttributeParser, CompanyAttributeParser>();
            services.AddScoped<ICompanyAttributeService, CompanyAttributeService>();
            services.AddScoped<ICompanyAttributeModelFactory, CompanyAttributeModelFactory>();

            services.AddScoped<Nop.Web.Areas.Admin.Controllers.OrderController, CustomOrderController>();
            services.AddScoped<Nop.Web.Areas.Admin.Factories.ICustomerModelFactory, CustomAdminCustomerModelFactory>();

            services.AddScoped<Nop.Web.Controllers.CustomerController, CustomCustomerController>();
            services.AddScoped<Nop.Web.Controllers.OrderController, CustomCustomerOrderController>();
            services.AddScoped<Nop.Web.Factories.IOrderModelFactory, CustomCustomerOrderModelFactory>();

            //services.AddScoped<ICategoryCustomerRoleModelFactory, CategoryCustomerRoleModelFactory>();
            //services.AddScoped<ICategoryCustomerRoleService, CategoryCustomerRoleService>();    

        }

        /// <summary>
        /// Configure the using of added middleware
        /// </summary>
        /// <param name="application">Builder for configuring an application's request pipeline</param>
        public void Configure(IApplicationBuilder application)
        {
        }

        /// <summary>
        /// Gets order of this startup configuration implementation
        /// </summary>
        public int Order => 4000;
    }
}
