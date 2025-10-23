using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using Nop.Core;
using Nop.Services.Payments;
using Nop.Services.Customers;
using Nop.Web.Framework.Components;
using Nop.Web.Models.Customer;

using Nop.Plugin.Apollo.Manager.Settings;
using Nop.Plugin.Apollo.Manager.Factories;
using Nop.Plugin.Apollo.Manager.Models.Company;

namespace Nop.Plugin.Apollo.Manager.Components
{
    /// <summary>
    /// Represents the view component to display buttons
    /// </summary>
    [ViewComponent(Name = ApolloManagerDefaults.COMPANY_ATTRIBUTES_COMPONENT_NAME)]
    public class CompanyAttributesViewComponent : NopViewComponent
    {
        #region Fields

        private readonly IPaymentPluginManager _paymentPluginManager;
        private readonly IStoreContext _storeContext;
        private readonly IWorkContext _workContext;
        private readonly ICustomerService _customerService;
        private readonly ApolloManagerSettings _apolloManagerSettings;
        private readonly ICompanyAttributeModelFactory _companyAttributeModelFactory;

        #endregion

        #region Ctor

        public CompanyAttributesViewComponent(IPaymentPluginManager paymentPluginManager,
            IStoreContext storeContext,
            IWorkContext workContext,
            ICustomerService customerService,
            ApolloManagerSettings apolloManagerSettings,
            ICompanyAttributeModelFactory companyAttributeModelFactory)
        {
            _paymentPluginManager = paymentPluginManager;
            _storeContext = storeContext;
            _workContext = workContext;
            _customerService = customerService;
            _apolloManagerSettings = apolloManagerSettings;
            _companyAttributeModelFactory = companyAttributeModelFactory;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Invoke the widget view component
        /// </summary>
        /// <param name="widgetZone">Widget zone</param>
        /// <param name="additionalData">Additional parameters</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the view component result
        /// </returns>
        public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
        {
            if (!_apolloManagerSettings.Enabled)
                return Content(string.Empty);

            if (additionalData is not string email)
                return Content(string.Empty);

            //CompanyInfoModel companyInfoModel = MyExtensions.MapProperties<CompanyInfoModel>(customerInfoModel);

            var customer = await _customerService.GetCustomerByEmailAsync(email);
            var companyAttributeModel = await _companyAttributeModelFactory.PrepareCustomCompanyAttributesAsync(customer);

            return View("~/Plugins/SSI.Apollo.Manager/Views/FrontView/Customer/_CompanyAttributes.cshtml", companyAttributeModel);
        }

        #endregion
    }

    //namespace Faisal_Example.Extention
    //{
    //    public static class MyExtensions
    //    {
    //        public static void MatchAndMap<TSource, TDestination>(this TSource source, TDestination destination)
    //            where TSource : class, new()
    //            where TDestination : class, new()
    //        {
    //            if (source != null && destination != null)
    //            {
    //                List<PropertyInfo> sourceProperties = source.GetType().GetProperties().ToList<PropertyInfo>();
    //                List<PropertyInfo> destinationProperties = destination.GetType().GetProperties().ToList<PropertyInfo>();

    //                foreach (PropertyInfo sourceProperty in sourceProperties)
    //                {
    //                    PropertyInfo destinationProperty = destinationProperties.Find(item => item.Name == sourceProperty.Name);

    //                    if (destinationProperty != null)
    //                    {
    //                        try
    //                        {
    //                            destinationProperty.SetValue(destination, sourceProperty.GetValue(source, null), null);
    //                        }
    //                        catch (Exception ex)
    //                        {

    //                        }
    //                    }
    //                }
    //            }

    //        }

    //        public static TDestination MapProperties<TDestination>(this object source)
    //            where TDestination : class, new()
    //        {
    //            var destination = Activator.CreateInstance<TDestination>();
    //            MatchAndMap(source, destination);

    //            return destination;
    //        }

    //    }
    //}
}