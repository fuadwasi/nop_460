using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Messages;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Core.Domain.Tax;
using Nop.Core.Domain.Vendors;
using Nop.Core.Events;
using Nop.Plugin.Apollo.Manager.Factories;
using Nop.Plugin.Apollo.Manager.Models.Payments;
using Nop.Plugin.Apollo.Manager.Services;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.ExportImport;
using Nop.Services.Forums;
using Nop.Services.Gdpr;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Services.Stores;
using Nop.Services.Tax;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Apollo.Manager.Controllers
{
    [AuthorizeAdmin]
    [Area(AreaNames.Admin)]
    public partial class PaymentController : BasePluginController
    {

        #region Fields

        private readonly CustomerSettings _customerSettings;
        private readonly ICustomerService _customerService;
        private readonly DateTimeSettings _dateTimeSettings;
        private readonly EmailAccountSettings _emailAccountSettings;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IEmailAccountService _emailAccountService;
        private readonly IEventPublisher _eventPublisher;
        private readonly IExportManager _exportManager;
        private readonly IForumService _forumService;
        private readonly IGdprService _gdprService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly ILocalizationService _localizationService;
        private readonly INewsLetterSubscriptionService _newsLetterSubscriptionService;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;
        private readonly IQueuedEmailService _queuedEmailService;
        private readonly IRewardPointService _rewardPointService;
        private readonly IStoreContext _storeContext;
        private readonly IStoreService _storeService;
        private readonly ITaxService _taxService;
        private readonly IWorkContext _workContext;
        private readonly IWorkflowMessageService _workflowMessageService;
        private readonly TaxSettings _taxSettings;
        private readonly IPaymentModelFactory _paymentModelFactory;
        private readonly IProductService _productService;
        private readonly IPdfService _pdfService;
        private readonly OrderSettings _orderSettings;
        private readonly IOrderProcessingService _orderProcessingService;
        private readonly ICompanyService _companyService;
        private readonly IEntityGroupService _entityGroupService;
        private readonly IApolloManagerService _apolloManagerService;
        private readonly IAccountService _accountService;
        private readonly IOrderService _orderService;
        private readonly IPriceFormatter _priceFormatter;
        private readonly IPaymentTermsService _paymentTermsService;
        private readonly IApolloManagerPdfService _apolloManagerPdfService;

        #endregion

        #region Ctor

        public PaymentController(CustomerSettings customerSettings,
            ICustomerService customerService,
            DateTimeSettings dateTimeSettings,
            EmailAccountSettings emailAccountSettings,
            IDateTimeHelper dateTimeHelper,
            IEmailAccountService emailAccountService,
            IEventPublisher eventPublisher,
            IExportManager exportManager,
            IForumService forumService,
            IGdprService gdprService,
            IGenericAttributeService genericAttributeService,
            ILocalizationService localizationService,
            INewsLetterSubscriptionService newsLetterSubscriptionService,
            INotificationService notificationService,
            IPermissionService permissionService,
            IQueuedEmailService queuedEmailService,
            IRewardPointService rewardPointService,
            IStoreContext storeContext,
            IStoreService storeService,
            ITaxService taxService,
            IWorkContext workContext,
            IWorkflowMessageService workflowMessageService,
            TaxSettings taxSettings,
            IPaymentModelFactory paymentModelFactory,
            IProductService productService,
            IPdfService pdfService,
            OrderSettings orderSettings,
            IOrderProcessingService orderProcessingService,
            ICompanyService companyService,
            IEntityGroupService entityGroupService,
            IApolloManagerService apolloManagerService,
            IAccountService accountService,
            IOrderService orderService,
            IPriceFormatter priceFormatter,
            IPaymentTermsService paymentTermsService,
            IApolloManagerPdfService apolloManagerPdfService)
        {
            _customerSettings = customerSettings;
            _customerService = customerService;
            _dateTimeSettings = dateTimeSettings;
            _emailAccountSettings = emailAccountSettings;
            _dateTimeHelper = dateTimeHelper;
            _emailAccountService = emailAccountService;
            _eventPublisher = eventPublisher;
            _exportManager = exportManager;
            _forumService = forumService;
            _gdprService = gdprService;
            _genericAttributeService = genericAttributeService;
            _localizationService = localizationService;
            _newsLetterSubscriptionService = newsLetterSubscriptionService;
            _notificationService = notificationService;
            _permissionService = permissionService;
            _queuedEmailService = queuedEmailService;
            _rewardPointService = rewardPointService;
            _storeContext = storeContext;
            _storeService = storeService;
            _taxService = taxService;
            _workContext = workContext;
            _workflowMessageService = workflowMessageService;
            _taxSettings = taxSettings;
            _paymentModelFactory = paymentModelFactory;
            _productService = productService;
            _pdfService = pdfService;
            _orderSettings = orderSettings;
            _orderProcessingService = orderProcessingService;
            _companyService = companyService;
            _entityGroupService = entityGroupService;
            _apolloManagerService = apolloManagerService;
            _accountService = accountService;
            _orderService = orderService;
            _priceFormatter = priceFormatter;
            _paymentTermsService = paymentTermsService;
            _apolloManagerPdfService = apolloManagerPdfService; 
        }

        #endregion

        #region Utilities

        #endregion

        #region Company Payments

        public virtual async Task<IActionResult> PaymentList()
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            //prepare model
            var model = await _paymentModelFactory.PreparePaymentSearchModelAsync(new PaymentSearchModel(), null);

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Payment/PaymentList.cshtml", model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> PaymentList(PaymentSearchModel searchModel)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _paymentModelFactory.PreparePaymentListModelAsync(searchModel);

            return Json(model);
        }

        #endregion

        #region Company Receipts

        public virtual IActionResult Index()
        {
            return RedirectToAction("List");
        }

        public virtual async Task<IActionResult> List()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            var paymentStatuses = new List<int>();
            paymentStatuses.Add((int)PaymentStatus.Pending);

            //prepare model
            var model = await _paymentModelFactory.PrepareReceiptSearchModelAsync(new ReceiptSearchModel
            {
                PaymentStatusIds = paymentStatuses,
            });

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ReceiptList(ReceiptSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _paymentModelFactory.PrepareReceiptListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> Edit(int id)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            if (id == 0)
                id = await _entityGroupService.GetActiveCustomerScopeAsync();

            //try to get a customer with the specified id
            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null || customer.Deleted)
                return RedirectToAction("List");

            var customerId = await _entityGroupService.GetActiveCompanyScopeAsync(id);
            if (customerId != id)
                await _entityGroupService.SetCustomerScopeConfiguration(id);
            else
                await _entityGroupService.ClearGroupScopeConfiguration(id);

            var paymentStatuses = new List<int>();
            paymentStatuses.Add((int)PaymentStatus.Pending);

            string paymentTermsName = "No Payment Terms";
            int paymentTermsDays = 0;
            var paymentTermsId = await _genericAttributeService.GetAttributeAsync<int>(customer, ApolloManagerDefaults.PaymentTerms);
            var paymentTerms = await _paymentTermsService.GetPaymentTermsByIdAsync(paymentTermsId);
            if (paymentTerms != null)
            {
                paymentTermsName = paymentTerms.Name;
                paymentTermsDays = paymentTerms.Period;
            }

            string creditLimit = string.Empty;
            var account = await _accountService.GetDefaultCreditAccountAsync(customer.Id, false, false);
            if (account != null)
                creditLimit = await _priceFormatter.FormatPriceAsync(account.Limit, false, false);
            else
                creditLimit = await _priceFormatter.FormatPriceAsync(Decimal.Zero, false, false);

            //prepare model
            var model = await _paymentModelFactory.PrepareReceiptSearchModelAsync(new ReceiptSearchModel
            {
                Id = id,
                PaymentStatusIds = paymentStatuses,
                CustomerId = customerId,
                PaymentTerms = paymentTermsName,
                PaymentTermsDays = paymentTermsDays,
                CreditLimit = creditLimit
            });

            //prepare model

            return View("~/Plugins/SSI.Apollo.Manager/Views/Admin/Payment/ReceiptList.cshtml", model);
        }

        [HttpPost, ActionName("List")]
        [FormValueRequired("go-to-order-by-number")]
        public virtual async Task<IActionResult> GoToOrderId(ReceiptSearchModel model)
        {
            var order = await _orderService.GetOrderByCustomOrderNumberAsync(model.GoDirectlyToCustomOrderNumber);

            if (order == null)
                return await List();

            return RedirectToAction("Edit", "Order", new { id = order.Id });
        }

        public virtual async Task<IActionResult> EditOrder(int id)
        {
            if (!await _apolloManagerService.AuthorizeAsync(SystemHelper.AccessMode.Manage))
                return AccessDeniedView();

            var order = await _orderService.GetOrderByIdAsync(id);

            if (order == null)
                return await List();

            return RedirectToAction("Edit", "Order", new { id = order.Id });
        }

        #endregion

        #region Mark as Paid

        [HttpPost]
        public virtual async Task<IActionResult> MarkAsPaidSelected(string selectedIds)
        {
            var selectedData = selectedIds.Split("$");

            var selectedOrders = selectedData[1].Split(":");

            var customer = selectedOrders[0];

            var orders = new List<Order>();
            if (selectedOrders[1] != null)
            {
                var ids = selectedOrders[1]
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => Convert.ToInt32(x))
                    .ToArray();
                orders.AddRange(await _orderService.GetOrdersByIdsAsync(ids));
            }

            try
            {
                var paymentAmount = decimal.Parse(selectedData[0]);
                var customerId = int.Parse(customer);

                var orderTotal = Decimal.Zero;
                foreach (var order in orders)
                    orderTotal += order.OrderTotal;

                if (orderTotal > paymentAmount)
                {
                    _notificationService.WarningNotification(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.PayOrders.Error"));
                }
                else
                {
                    orderTotal = Decimal.Zero;

                    foreach (var order in orders)
                    {
                        if (!_accountService.IsOrderApproved(order.Id))
                            await _accountService.ApproveOrder(order.Id);

                        if (_orderProcessingService.CanMarkOrderAsPaid(order))
                        {
                            await _orderProcessingService.MarkOrderAsPaidAsync(order);
                            orderTotal += order.OrderTotal;
                        }
                    }

                    if (paymentAmount > orderTotal)
                    { 
                        var balance = paymentAmount - orderTotal;
                        await _accountService.AddCreditToAccountAsync(customerId, balance);
                    }
                }

            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
            }

            return RedirectToAction("Edit", "Payment", new { id = customer });
        }

        #endregion

        #region Print PDF

        [HttpPost]
        public virtual async Task<IActionResult> PdfInvoiceSelected(string selectedIds)
        {

            var selectedOrders = selectedIds.Split(":");

            var customer = selectedOrders[0];

            var orders = new List<Order>();
            if (selectedOrders[1] != null)
            {
                var ids = selectedOrders[1]
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => Convert.ToInt32(x))
                    .ToArray();
                orders.AddRange(await _orderService.GetOrdersByIdsAsync(ids));
            }
            try
            {
                byte[] bytes;
                await using (var stream = new MemoryStream())
                {
                    await _pdfService.PrintOrdersToPdfAsync(stream, orders, _orderSettings.GeneratePdfInvoiceInCustomerLanguage ? null : await _workContext.GetWorkingLanguageAsync());
                    bytes = stream.ToArray();
                }
                return File(bytes, MimeTypes.ApplicationPdf, $"receipt_orders_{DateTime.Now.ToShortDateString()}.pdf");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("List");
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> AccountReportSelected(string selectedIds)
        {
            var customers = new List<Customer>();

            if (selectedIds != null)
            {
                var ids = selectedIds
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => Convert.ToInt32(x))
                    .ToArray();
                customers.AddRange(await _customerService.GetCustomersByIdsAsync(ids));
            }

            try
            {
                byte[] bytes;
                await using (var stream = new MemoryStream())
                {
                    await _apolloManagerPdfService.PrintCompanyAccountToPdf(stream, customers);
                    bytes = stream.ToArray();
                }

                return File(bytes, MimeTypes.ApplicationPdf, $"accounts_{DateTime.Now.ToShortDateString()}.pdf");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("PaymentList");
            }
        }

        #endregion

        #region Export / Import

        [HttpPost]
        public virtual async Task<IActionResult> ExportExcelSelected(string selectedIds)
        {
            var selectedOrders = selectedIds.Split(":");

            var customerId = selectedOrders[0];

            var orders = new List<Order>();
            if (selectedOrders[1] != null)
            {
                var ids = selectedOrders[1]
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => Convert.ToInt32(x))
                    .ToArray();
                orders.AddRange(await (await _orderService.GetOrdersByIdsAsync(ids)).ToListAsync());
            }

            try
            {
                var bytes = await _exportManager.ExportOrdersToXlsxAsync(orders);
                return File(bytes, MimeTypes.TextXlsx, "receipt_payments.xlsx");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("Edit", "Payment", new { id = customerId });
            }
        }

        #endregion
    }
}