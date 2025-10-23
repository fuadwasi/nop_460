using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Shipping;
using Nop.Services;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.ExportImport;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Media;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Services.Security;
using Nop.Services.Shipping;
using Nop.Web.Areas.Admin.Factories;
using Nop.Web.Areas.Admin.Infrastructure.Mapper.Extensions;
using Nop.Web.Areas.Admin.Models.Orders;
using Nop.Web.Areas.Admin.Models.Reports;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc;
using Nop.Web.Framework.Mvc.Filters;
using Nop.Web.Areas.Admin.Controllers;

using Nop.Plugin.Apollo.Manager.Factories;
using Nop.Plugin.Apollo.Manager.Services;
using Nop.Plugin.Apollo.Manager.Settings;
using Nop.Core.Events;
using Nop.Services.Events;
using Nop.Plugin.Apollo.Manager.Domain.Orders;
using Nop.Core.Domain.Payments;

namespace Nop.Plugin.Apollo.Manager.Controllers
{
    public partial class CustomOrderController : OrderController
    {

        #region Fields

        private readonly IAddressAttributeParser _addressAttributeParser;
        private readonly IAddressService _addressService;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly ICustomerService _customerService;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IDownloadService _downloadService;
        private readonly IEncryptionService _encryptionService;
        private readonly IExportManager _exportManager;
        private readonly IEventPublisher _eventPublisher;
        private readonly IGiftCardService _giftCardService;
        private readonly IImportManager _importManager;
        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly IOrderModelFactory _orderModelFactory;
        private readonly IOrderProcessingService _orderProcessingService;
        private readonly IOrderService _orderService;
        private readonly IPaymentService _paymentService;
        private readonly IPdfService _pdfService;
        private readonly IPermissionService _permissionService;
        private readonly IPriceCalculationService _priceCalculationService;
        private readonly IProductAttributeFormatter _productAttributeFormatter;
        private readonly IProductAttributeParser _productAttributeParser;
        private readonly IProductAttributeService _productAttributeService;
        private readonly IProductService _productService;
        private readonly IShipmentService _shipmentService;
        private readonly IShippingService _shippingService;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IStoreContext _storeContext;
        private readonly IWorkContext _workContext;
        private readonly IWorkflowMessageService _workflowMessageService;
        private readonly OrderSettings _orderSettings;
        private readonly ICustomNumberFormatter _customNumberFormatter;
        private readonly IManagerModelFactory _managerModelFactory;
        private readonly IApolloManagerService _apolloManagerService;
        private readonly ApolloManagerSettings _apolloManagerSettings;

        #endregion

        #region Ctor

        public CustomOrderController(IAddressAttributeParser addressAttributeParser,
            IAddressService addressService,
            ICustomerActivityService customerActivityService,
            ICustomerService customerService,
            IDateTimeHelper dateTimeHelper,
            IDownloadService downloadService,
            IEncryptionService encryptionService,
            IExportManager exportManager,
            IEventPublisher eventPublisher,
            IGiftCardService giftCardService,
            IImportManager importManager,
            ILocalizationService localizationService,
            INotificationService notificationService,
            IOrderModelFactory orderModelFactory,
            IOrderProcessingService orderProcessingService,
            IOrderService orderService,
            IPaymentService paymentService,
            IPdfService pdfService,
            IPermissionService permissionService,
            IPriceCalculationService priceCalculationService,
            IProductAttributeFormatter productAttributeFormatter,
            IProductAttributeParser productAttributeParser,
            IProductAttributeService productAttributeService,
            IProductService productService,
            IShipmentService shipmentService,
            IShippingService shippingService,
            IShoppingCartService shoppingCartService,
            IWorkContext workContext,
            IStoreContext storeContext,
            IWorkflowMessageService workflowMessageService,
            OrderSettings orderSettings,
            ICustomNumberFormatter customNumberFormatter,
            IManagerModelFactory managerModelFactory,
            IApolloManagerService apolloManagerService,
            ApolloManagerSettings apolloManagerSettings) : base(addressAttributeParser,
                addressService,
                customerActivityService,
                customerService,
                dateTimeHelper,
                downloadService,
                encryptionService,
                eventPublisher,
                exportManager,
                giftCardService,
                importManager,
                localizationService,
                notificationService,
                orderModelFactory,
                orderProcessingService,
                orderService,
                paymentService,
                pdfService,
                permissionService,
                priceCalculationService,
                productAttributeFormatter,
                productAttributeParser,
                productAttributeService,
                productService,
                shipmentService,
                shippingService,
                shoppingCartService,
                storeContext,
                workContext,
                workflowMessageService,
                orderSettings)
        {
            _addressAttributeParser = addressAttributeParser;
            _addressService = addressService;
            _customerActivityService = customerActivityService;
            _customerService = customerService;
            _dateTimeHelper = dateTimeHelper;
            _downloadService = downloadService;
            _encryptionService = encryptionService;
            _eventPublisher = eventPublisher;
            _exportManager = exportManager;
            _giftCardService = giftCardService;
            _importManager = importManager;
            _localizationService = localizationService;
            _notificationService = notificationService;
            _orderModelFactory = orderModelFactory;
            _orderProcessingService = orderProcessingService;
            _orderService = orderService;
            _paymentService = paymentService;
            _pdfService = pdfService;
            _permissionService = permissionService;
            _priceCalculationService = priceCalculationService;
            _productAttributeFormatter = productAttributeFormatter;
            _productAttributeParser = productAttributeParser;
            _productAttributeService = productAttributeService;
            _productService = productService;
            _shipmentService = shipmentService;
            _shippingService = shippingService;
            _shoppingCartService = shoppingCartService;
            _workContext = workContext;
            _storeContext = storeContext;
            _workflowMessageService = workflowMessageService;
            _orderSettings = orderSettings;
            _customNumberFormatter = customNumberFormatter;
            _managerModelFactory = managerModelFactory;
            _apolloManagerService = apolloManagerService;
            _apolloManagerSettings = apolloManagerSettings;
        }

        #endregion

        #region Utilities

        #endregion

        #region Order list

        /// <returns>A task that represents the asynchronous operation</returns>
        public override async Task<IActionResult> List(List<int> orderStatuses = null, List<int> paymentStatuses = null, List<int> shippingStatuses = null)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Operate))
                return AccessDeniedView();

            //prepare model
            var model = await _orderModelFactory.PrepareOrderSearchModelAsync(new OrderSearchModel
            {
                OrderStatusIds = orderStatuses,
                PaymentStatusIds = paymentStatuses,
                ShippingStatusIds = shippingStatuses
            });

            return View(model);
        }

        #endregion

        #region Export / Import

        #endregion

        #region Order details

        [HttpPost, ActionName("Edit")]
        [FormValueRequired(FormValueRequirement.StartsWith, "btnBackorder")]
        public virtual async Task<IActionResult> EditBackorder(int id, IFormCollection form)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            var order = await _orderService.GetOrderByIdAsync(id);
            if (order != null)
            {

                if (order.PaymentStatus == PaymentStatus.Paid)
                {
                    _notificationService.WarningNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Orders.Backorder.Paid"));
                    return RedirectToAction("Edit", new { id = id });
                }

                //get order item identifier
                var orderItemId = 0;
                bool createBackOrder = false;

                var newOrder = CopyOrder(order);

                var orderitems = await _orderService.GetOrderItemsAsync(id);
                foreach (var orderItem in orderitems)
                {
                    orderItemId = orderItem.Id;

                    if (!int.TryParse(form["pvBackorder" + orderItemId], out var backorderQuantity))
                        backorderQuantity = 0;

                    if (backorderQuantity != 0)
                        createBackOrder = true;
                }

                if (createBackOrder)
                {
                    await _orderService.InsertOrderAsync(newOrder);

                    newOrder.CustomOrderNumber = _customNumberFormatter.GenerateOrderCustomNumber(newOrder);
                    newOrder.OrderStatusId = (int)CustomOrderStatus.NewBackorder;
                    newOrder.ShippingStatusId = (int)ShippingStatus.NotYetShipped;
                    newOrder.PaymentStatusId = (int)PaymentStatus.Pending;
                    newOrder.CreatedOnUtc = DateTime.UtcNow;

                    await _orderService.UpdateOrderAsync(newOrder);

                    foreach (var orderItem in orderitems)
                    {
                        if (!int.TryParse(form["pvQuantity" + orderItem.Id], out var quantity))
                            quantity = orderItem.Quantity;

                        if (!int.TryParse(form["pvBackorder" + orderItem.Id], out var backorderQuantity))
                            backorderQuantity = 0;

                        var product = await _productService.GetProductByIdAsync(orderItem.ProductId);

                        var orderQuantity = orderItem.Quantity;

                        decimal backorderUnitPriceInclTax = orderItem.UnitPriceInclTax;
                        decimal backorderUnitPriceExclTax = orderItem.UnitPriceExclTax;
                        decimal backorderDiscountAmountInclTax = orderItem.DiscountAmountInclTax;
                        decimal backorderDiscountAmountExclTax = orderItem.DiscountAmountExclTax;
                        decimal backorderPriceInclTax = orderItem.PriceInclTax;
                        decimal backorderPriceExclTax = orderItem.PriceExclTax;

                        int orderItemQuantity = orderQuantity - backorderQuantity;

                        if (orderItemQuantity > 0)
                        {
                            decimal ratio = (decimal)orderItemQuantity / (decimal)orderQuantity;

                            decimal orderUnitPriceInclTax = orderItem.UnitPriceInclTax;
                            backorderUnitPriceInclTax = orderItem.UnitPriceInclTax;

                            decimal orderUnitPriceExclTax = orderItem.UnitPriceExclTax;
                            backorderUnitPriceExclTax = orderItem.UnitPriceExclTax;

                            decimal orderDiscountAmountInclTax = orderItem.DiscountAmountInclTax * ratio;
                            backorderDiscountAmountInclTax = orderItem.DiscountAmountInclTax - orderDiscountAmountInclTax;

                            decimal orderDiscountAmountExclTax = orderItem.DiscountAmountExclTax * ratio;
                            backorderDiscountAmountExclTax = orderItem.DiscountAmountExclTax - orderDiscountAmountExclTax;

                            decimal orderPriceInclTax = orderItem.PriceInclTax * ratio;
                            backorderPriceInclTax = orderItem.PriceInclTax - orderPriceInclTax;

                            decimal orderPriceExclTax = orderItem.PriceExclTax * ratio;                        
                            backorderPriceExclTax = orderItem.PriceExclTax - orderPriceExclTax;

                            orderItem.Quantity = orderItemQuantity;
                            orderItem.UnitPriceInclTax = orderUnitPriceInclTax;
                            orderItem.UnitPriceExclTax = orderUnitPriceExclTax;
                            orderItem.DiscountAmountInclTax = orderDiscountAmountInclTax;
                            orderItem.DiscountAmountExclTax = orderDiscountAmountExclTax;
                            orderItem.PriceInclTax = orderPriceInclTax;
                            orderItem.PriceExclTax = orderPriceExclTax;

                            await _orderService.UpdateOrderItemAsync(orderItem);

                            //adjust inventory
                            await _productService.AdjustInventoryAsync(product, backorderQuantity, orderItem.AttributesXml,
                                string.Format(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Orders.Backorder.InventoryNote"), order.Id));

                            //update order totals
                            var updateOrderParameters = new UpdateOrderParameters(order, orderItem)
                            {
                                PriceInclTax = orderItem.PriceInclTax,
                                PriceExclTax = orderItem.PriceExclTax,
                                DiscountAmountInclTax = orderItem.DiscountAmountInclTax,
                                DiscountAmountExclTax = orderItem.DiscountAmountExclTax,
                                SubTotalInclTax = orderItem.PriceInclTax,
                                SubTotalExclTax = orderItem.PriceExclTax,
                                Quantity = quantity
                            };

                            await _orderProcessingService.UpdateOrderTotalsAsync(updateOrderParameters);
                        }
                        else
                        {
                            // All on back order 

                            //adjust inventory
                            await _productService.AdjustInventoryAsync(product, orderItem.Quantity, orderItem.AttributesXml,
                                string.Format(await _localizationService.GetResourceAsync("Admin.StockQuantityHistory.Messages.DeleteOrderItem"), order.Id));

                            //delete item
                            await _orderService.DeleteOrderItemAsync(orderItem);
                        }

                        if (backorderQuantity > 0)
                        {
                            var newOrderItem = CopyOrderItem(orderItem);

                            newOrderItem.OrderId = newOrder.Id;
                            newOrderItem.Quantity = backorderQuantity;
                            newOrderItem.UnitPriceInclTax = backorderUnitPriceInclTax;
                            newOrderItem.UnitPriceExclTax = backorderUnitPriceExclTax;
                            newOrderItem.DiscountAmountInclTax = backorderDiscountAmountInclTax;
                            newOrderItem.DiscountAmountExclTax = backorderDiscountAmountExclTax;
                            newOrderItem.PriceInclTax = backorderPriceInclTax;
                            newOrderItem.PriceExclTax = backorderPriceExclTax;

                            await _orderService.InsertOrderItemAsync(newOrderItem);

                            //adjust inventory
                            await _productService.AdjustInventoryAsync(product, -backorderQuantity, orderItem.AttributesXml,
                                string.Format(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Orders.Backorder.InventoryNote"), newOrder.Id));

                            //update order totals
                            var updateBackorderParameters = new UpdateOrderParameters(newOrder, newOrderItem)
                            {
                                PriceInclTax = orderItem.PriceInclTax,
                                PriceExclTax = orderItem.PriceExclTax,
                                DiscountAmountInclTax = orderItem.DiscountAmountInclTax,
                                DiscountAmountExclTax = orderItem.DiscountAmountExclTax,
                                SubTotalInclTax = orderItem.PriceInclTax,
                                SubTotalExclTax = orderItem.PriceExclTax,
                                Quantity = quantity
                            };

                            await _orderProcessingService.UpdateOrderTotalsAsync(updateBackorderParameters);

                            string note = string.Format(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Orders.Backorder.ToNote"),
                                product.Name, backorderQuantity, newOrder.Id);

                            //add a note
                            await _orderService.InsertOrderNoteAsync(new OrderNote
                            {
                                OrderId = order.Id,
                                Note = note,
                                DisplayToCustomer = false,
                                CreatedOnUtc = DateTime.UtcNow
                            });

                            await LogEditOrderAsync(order.Id);

                            note = string.Format(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Orders.Backorder.FromNote"),
                                product.Name, backorderQuantity, order.Id);

                            //add a note
                            await _orderService.InsertOrderNoteAsync(new OrderNote
                            {
                                OrderId = newOrder.Id,
                                Note = note,
                                DisplayToCustomer = false,
                                CreatedOnUtc = DateTime.UtcNow
                            });

                            await LogEditOrderAsync(newOrder.Id);
                        }

                    }
                }

            }

            return RedirectToAction("Edit", new { id = id });
        }

        protected virtual Order CopyOrder(Order order)
        {
            var newOrder = new Order()
            {
                OrderGuid = order.OrderGuid,
                StoreId = order.StoreId,
                CustomerId = order.CustomerId,
                BillingAddressId = order.BillingAddressId,
                ShippingAddressId = order.ShippingAddressId,
                PickupAddressId = order.PickupAddressId,
                PickupInStore = order.PickupInStore,
                OrderStatusId = order.OrderStatusId,
                ShippingStatusId = order.ShippingStatusId,
                PaymentStatusId = order.PaymentStatusId,
                PaymentMethodSystemName = order.PaymentMethodSystemName,
                CustomerCurrencyCode = order.CustomerCurrencyCode,
                CurrencyRate = order.CurrencyRate,
                CustomerTaxDisplayTypeId = order.CustomerTaxDisplayTypeId,
                VatNumber = order.VatNumber,
                OrderSubtotalInclTax = order.OrderSubtotalInclTax,
                OrderSubtotalExclTax = order.OrderSubtotalExclTax,
                OrderSubTotalDiscountInclTax = order.OrderSubTotalDiscountInclTax,
                OrderSubTotalDiscountExclTax = order.OrderSubTotalDiscountExclTax,
                OrderShippingInclTax = order.OrderShippingInclTax,
                OrderShippingExclTax = order.OrderShippingExclTax,
                PaymentMethodAdditionalFeeInclTax = order.PaymentMethodAdditionalFeeInclTax,
                PaymentMethodAdditionalFeeExclTax = order.PaymentMethodAdditionalFeeExclTax,
                TaxRates = order.TaxRates,
                OrderTax = order.OrderTax,
                OrderDiscount = order.OrderDiscount,
                OrderTotal = order.OrderTotal,
                RefundedAmount = order.RefundedAmount,
                CheckoutAttributeDescription = order.CheckoutAttributeDescription,
                CheckoutAttributesXml = order.CheckoutAttributesXml,
                CustomerLanguageId = order.CustomerLanguageId,
                AffiliateId = order.AffiliateId,
                CustomerIp = order.CustomerIp,
                AllowStoringCreditCardNumber = order.AllowStoringCreditCardNumber,
                CardType = order.CardType,
                CardName = order.CardName,
                CardNumber = order.CardNumber,
                MaskedCreditCardNumber = order.MaskedCreditCardNumber,
                CardCvv2 = order.CardCvv2,
                CardExpirationMonth = order.CardExpirationMonth,
                CardExpirationYear = order.CardExpirationYear,
                AuthorizationTransactionId = order.AuthorizationTransactionId,
                AuthorizationTransactionCode = order.AuthorizationTransactionCode,
                AuthorizationTransactionResult = order.AuthorizationTransactionResult,
                CaptureTransactionId = order.CaptureTransactionId,
                CaptureTransactionResult = order.CaptureTransactionResult,
                SubscriptionTransactionId = order.SubscriptionTransactionId,
                ShippingMethod = order.ShippingMethod,
                ShippingRateComputationMethodSystemName = order.ShippingRateComputationMethodSystemName,
                CustomValuesXml = order.CustomValuesXml,
                Deleted = order.Deleted,
                CreatedOnUtc = order.CreatedOnUtc,
                CustomOrderNumber = order.CustomOrderNumber,
                RedeemedRewardPointsEntryId = order.RedeemedRewardPointsEntryId
            };

            return newOrder;
        }

        protected virtual OrderItem CopyOrderItem(OrderItem orderItem)
        {
            var newOrderItem = new OrderItem()
            {
                OrderItemGuid = orderItem.OrderItemGuid,
                OrderId = orderItem.OrderId,
                ProductId = orderItem.ProductId,
                Quantity = orderItem.Quantity,
                UnitPriceInclTax = orderItem.UnitPriceInclTax,
                UnitPriceExclTax = orderItem.UnitPriceExclTax,
                PriceInclTax = orderItem.PriceInclTax,
                PriceExclTax = orderItem.PriceExclTax,
                DiscountAmountInclTax = orderItem.DiscountAmountInclTax,
                DiscountAmountExclTax = orderItem.DiscountAmountExclTax,
                OriginalProductCost = orderItem.OriginalProductCost,
                AttributeDescription = orderItem.AttributeDescription,
                AttributesXml = orderItem.AttributesXml,
                DownloadCount = orderItem.DownloadCount,
                IsDownloadActivated = orderItem.IsDownloadActivated,
                LicenseDownloadId = orderItem.LicenseDownloadId,
                ItemWeight = orderItem.ItemWeight,
                RentalStartDateUtc = orderItem.RentalStartDateUtc,
                RentalEndDateUtc = orderItem.RentalEndDateUtc
            };

            return newOrderItem;

        }

        public virtual async Task<IActionResult> PreviousStatus(int orderId)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order != null)
            {
                await _apolloManagerService.CheckOrderStatusAsync(order, false);
                await _orderProcessingService.CheckOrderStatusAsync(order);
            }

            return RedirectToAction("Edit", "Order", new { id = orderId });
        }

        public virtual async Task<IActionResult> NextStatus(int orderId)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order != null)
            {
                await _apolloManagerService.CheckOrderStatusAsync(order, true);
                await _orderProcessingService.CheckOrderStatusAsync(order);
            }

            return RedirectToAction("Edit", "Order", new { id = orderId });
        }

        #region Payments and other order workflow

        #endregion

        #region Edit, delete

        [HttpPost]
        public override async Task<IActionResult> Delete(int id)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id });

            await _orderProcessingService.DeleteOrderAsync(order);

            //activity log
            await _customerActivityService.InsertActivityAsync("DeleteOrder",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteOrder"), order.Id), order);

            return RedirectToAction("List");
        }

        public override async Task<IActionResult> PdfInvoice(int orderId)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //a vendor should have access only to his products
            var currentVendor = await _workContext.GetCurrentVendorAsync();

            var order = await _orderService.GetOrderByIdAsync(orderId);
            var orders = new List<Order>
            {
                order
            };

            byte[] bytes;
            await using (var stream = new MemoryStream())
            {
                await _pdfService.PrintOrdersToPdfAsync(stream, orders, _orderSettings.GeneratePdfInvoiceInCustomerLanguage ? null : await _workContext.GetWorkingLanguageAsync(), currentVendor);
                bytes = stream.ToArray();
            }

            return File(bytes, MimeTypes.ApplicationPdf, $"order_{order.CustomOrderNumber}.pdf");
        }

        [HttpPost]
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task<IActionResult> PreviousStatusSelected(string selectedIds)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Operate))
                return AccessDeniedView();

            var orders = new List<Order>();
            if (selectedIds != null)
            {
                var ids = selectedIds
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => Convert.ToInt32(x))
                    .ToArray();
                orders.AddRange(await (await _orderService.GetOrdersByIdsAsync(ids))
                    .WhereAwait(HasAccessToOrderAsync).ToListAsync());
            }

            try
            {
                foreach (var order in orders)
                {
                    await _apolloManagerService.CheckOrderStatusAsync(order, false);
                    await _orderProcessingService.CheckOrderStatusAsync(order);
                }
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
            }

            return RedirectToAction("List");
        }

        [HttpPost]
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task<IActionResult> NextStatusSelected(string selectedIds)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Operate))
                return AccessDeniedView();

            var orders = new List<Order>();
            if (selectedIds != null)
            {
                var ids = selectedIds
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => Convert.ToInt32(x))
                    .ToArray();
                orders.AddRange(await (await _orderService.GetOrdersByIdsAsync(ids))
                    .WhereAwait(HasAccessToOrderAsync).ToListAsync());
            }

            try
            {
                foreach(var order in orders)
                {
                    await _apolloManagerService.CheckOrderStatusAsync(order, true);
                    await _orderProcessingService.CheckOrderStatusAsync(order);
                }
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
            }

            return RedirectToAction("List");
        }

        #endregion

        #endregion

        #region Addresses

        #endregion

        #region Shipments

        #endregion

        #region Order notes

        #endregion

        #region Reports

        #endregion
    }
}
