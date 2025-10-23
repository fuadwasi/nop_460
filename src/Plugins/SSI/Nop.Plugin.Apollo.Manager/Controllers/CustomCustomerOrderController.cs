using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Plugin.Apollo.Manager.Factories;
using Nop.Plugin.Apollo.Manager.Settings;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Services.Shipping;
using Nop.Web.Factories;
using Nop.Web.Framework.Mvc.Filters;
using Nop.Web.Controllers;

using Nop.Plugin.Apollo.Manager.Services;

namespace Nop.Plugin.Apollo.Manager.Controllers
{
    [AutoValidateAntiforgeryToken]
    public partial class CustomCustomerOrderController : OrderController
    {

        #region Fields

        private readonly ICustomerService _customerService;
        private readonly IOrderModelFactory _orderModelFactory;
        private readonly IOrderProcessingService _orderProcessingService;
        private readonly IOrderService _orderService;
        private readonly IPaymentService _paymentService;
        private readonly IPdfService _pdfService;
        private readonly IShipmentService _shipmentService;
        private readonly IWebHelper _webHelper;
        private readonly IWorkContext _workContext;
        private readonly RewardPointsSettings _rewardPointsSettings;
        private readonly OrderSettings _orderSettings;
        private readonly ApolloManagerSettings _apolloManagerSettings;
        private readonly IEntityGroupService _entityGroupService;

        #endregion

        #region Ctor

        public CustomCustomerOrderController(ICustomerService customerService,
            IOrderModelFactory orderModelFactory,
            IOrderProcessingService orderProcessingService, 
            IOrderService orderService, 
            IPaymentService paymentService, 
            IPdfService pdfService,
            IShipmentService shipmentService, 
            IWebHelper webHelper,
            IWorkContext workContext,
            RewardPointsSettings rewardPointsSettings,
            OrderSettings orderSettings,
            ApolloManagerSettings apolloManagerSettings,
            IEntityGroupService entityGroupService) : base(customerService,
                orderModelFactory,
                orderProcessingService,
                orderService,
                paymentService,
                pdfService,
                shipmentService,
                webHelper,
                workContext,
                rewardPointsSettings)
        {
            _customerService = customerService;
            _orderModelFactory = orderModelFactory;
            _orderProcessingService = orderProcessingService;
            _orderService = orderService;
            _paymentService = paymentService;
            _pdfService = pdfService;
            _shipmentService = shipmentService;
            _webHelper = webHelper;
            _workContext = workContext;
            _rewardPointsSettings = rewardPointsSettings;
            _orderSettings = orderSettings;
            _apolloManagerSettings = apolloManagerSettings;
            _entityGroupService = entityGroupService;
        }

        #endregion

        #region Methods

        //My account / Orders
        public override async Task<IActionResult> CustomerOrders()
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            var model = await _orderModelFactory.PrepareCustomerOrderListModelAsync();
            return View(model);
        }

        //My account / Reward points
        public override async Task<IActionResult> CustomerRewardPoints(int? pageNumber)
        {
            if (!await _customerService.IsRegisteredAsync(await _workContext.GetCurrentCustomerAsync()))
                return Challenge();

            if (!_rewardPointsSettings.Enabled)
                return RedirectToRoute("CustomerInfo");

            var model = await _orderModelFactory.PrepareCustomerRewardPointsAsync(pageNumber);
            return View(model);
        }

        //My account / Order details page
        public override async Task<IActionResult> Details(int orderId)
        {
            var order = await _orderService.GetOrderByIdAsync(orderId);
            var customer = await _workContext.GetCurrentCustomerAsync();

            if (_apolloManagerSettings.CreateCompanyOrders)
            {
                var companyId = await _entityGroupService.GetActiveCompanyScopeAsync(customer.Id);
                if (order == null || order.Deleted || companyId != order.CustomerId)
                    return Challenge();
            }
            else
            {
                if (order == null || order.Deleted || customer.Id != order.CustomerId)
                    return Challenge();
            }

            var model = await _orderModelFactory.PrepareOrderDetailsModelAsync(order);
            return View(model);
        }

        //My account / Order details page / Print
        public override async Task<IActionResult> PrintOrderDetails(int orderId)
        {
            var order = await _orderService.GetOrderByIdAsync(orderId);
            var customer = await _workContext.GetCurrentCustomerAsync();

            if (_apolloManagerSettings.CreateCompanyOrders)
            {
                var companyId = await _entityGroupService.GetActiveCompanyScopeAsync(customer.Id);
                if (order == null || order.Deleted || companyId != order.CustomerId)
                    return Challenge();
            }
            else
            {
                if (order == null || order.Deleted || customer.Id != order.CustomerId)
                    return Challenge();
            }

            var model = await _orderModelFactory.PrepareOrderDetailsModelAsync(order);
            model.PrintMode = true;

            return View("Details", model);
        }

        //My account / Order details page / PDF invoice
        [CheckLanguageSeoCode(true)]
        public override async Task<IActionResult> GetPdfInvoice(int orderId)
        {
            var order = await _orderService.GetOrderByIdAsync(orderId);
            var customer = await _workContext.GetCurrentCustomerAsync();

            if (_apolloManagerSettings.CreateCompanyOrders)
            {
                var companyId = await _entityGroupService.GetActiveCompanyScopeAsync(customer.Id);
                if (order == null || order.Deleted || companyId != order.CustomerId)
                    return Challenge();
            }
            else
            {
                if (order == null || order.Deleted || customer.Id != order.CustomerId)
                    return Challenge();
            }

            var orders = new List<Order>
            {
                order
            };
            byte[] bytes;
            await using (var stream = new MemoryStream())
            {
                await _pdfService.PrintOrderToPdfAsync(stream, order, _orderSettings.GeneratePdfInvoiceInCustomerLanguage ? null : await _workContext.GetWorkingLanguageAsync(), store: null);
                bytes = stream.ToArray();
            }
            return File(bytes, MimeTypes.ApplicationPdf, $"order_{order.CustomOrderNumber}.pdf");
        }

        //My account / Order details page / re-order
        public override async Task<IActionResult> ReOrder(int orderId)
        {
            var order = await _orderService.GetOrderByIdAsync(orderId);
            var customer = await _workContext.GetCurrentCustomerAsync();

            if (_apolloManagerSettings.CreateCompanyOrders)
            {
                var companyId = await _entityGroupService.GetActiveCompanyScopeAsync(customer.Id);
                if (order == null || order.Deleted || companyId != order.CustomerId)
                    return Challenge();
            }
            else
            {
                if (order == null || order.Deleted || customer.Id != order.CustomerId)
                    return Challenge();
            }

            await _orderProcessingService.ReOrderAsync(order);
            return RedirectToRoute("ShoppingCart");
        }
        
        #endregion
    }
}