using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Services.Payments;
using Nop.Web.Framework.Components;
using Nop.Web.Framework.Infrastructure;
using Nop.Web.Areas.Admin.Models.Customers;

using Nop.Plugin.Apollo.Manager.Settings;

namespace Nop.Plugin.Apollo.Manager.Components
{
    /// <summary>
    /// Represents the view component to display buttons
    /// </summary>
    [ViewComponent(Name = ApolloManagerDefaults.CUSTOMER_MERGE_BUTTON_COMPONENT_NAME)]
    public class CustomerMergeButtonViewComponent : NopViewComponent
    {
        #region Fields

        private readonly IPaymentPluginManager _paymentPluginManager;
        private readonly IStoreContext _storeContext;
        private readonly IWorkContext _workContext;
        private readonly ApolloManagerSettings _apolloManagerSettings;

        #endregion

        #region Ctor

        public CustomerMergeButtonViewComponent(IPaymentPluginManager paymentPluginManager,
            IStoreContext storeContext,
            IWorkContext workContext,
            ApolloManagerSettings apolloManagerSettings)
        {
            _paymentPluginManager = paymentPluginManager;
            _storeContext = storeContext;
            _workContext = workContext;
            _apolloManagerSettings = apolloManagerSettings;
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

            if (!widgetZone.Equals(AdminWidgetZones.CustomerDetailsButtons))
                return Content(string.Empty);

            if (additionalData is not CustomerModel customerModel)
                return Content(string.Empty);

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Customer/_CreateOrUpdate.MergeButton.cshtml", additionalData);
        }

        #endregion
    }
}