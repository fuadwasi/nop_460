using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;

using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Localization;
using Nop.Core.Domain.Media;
using Nop.Core.Infrastructure;
using Nop.Services.Localization;
using Nop.Services.Helpers;
using Nop.Services.Media;

using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Directory;
using Nop.Core.Domain.Tax;
using Nop.Core.Domain.Vendors;

using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Directory;
using Nop.Services.Html;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Services.Stores;
using Nop.Services.Vendors;

using iTextSharp.text;
using iTextSharp.text.pdf;

using Nop.Plugin.Apollo.Manager.Settings;
using Nop.Plugin.Apollo.Manager.Domain.Accounts;
using Nop.Core.Domain.Shipping;
using Nop.Plugin.Apollo.Manager.Domain.Orders;
using Nop.Services.Customers;
using Nop.Services.Topics;
using Nop.Services.Tax;
using Microsoft.Identity.Client;

namespace Nop.Plugin.Apollo.Manager.Services
{
    public class ApolloManagerPdfService : IApolloManagerPdfService
    {

        #region Fields

        private readonly AddressSettings _addressSettings;
        private readonly IAddressAttributeFormatter _addressAttributeFormatter;
        private readonly CatalogSettings _catalogSettings;
        private readonly ICountryService _countryService;
        private readonly CurrencySettings _currencySettings;
        private readonly ICurrencyService _currencyService;
        private readonly IPriceFormatter _priceFormatter;
        private readonly IProductService _productService;
        private readonly IRewardPointService _rewardPointService;
        private readonly VendorSettings _vendorSettings;
        private readonly IVendorService _vendorService;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IGiftCardService _giftCardService;
        private readonly ILanguageService _languageService;
        private readonly ILocalizationService _localizationService;
        private readonly INopFileProvider _fileProvider;
        private readonly IPictureService _pictureService;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly ISettingService _settingService;
        private readonly IStoreContext _storeContext;
        private readonly IStoreService _storeService;
        private readonly ITaxService _taxService;
        private readonly TaxSettings _taxSettings;
        private readonly IWorkContext _workContext;
        private readonly PdfSettings _pdfSettings;
        private readonly IOrderService _orderService;
        private readonly IPaymentService _paymentService;
        private readonly IPaymentPluginManager _paymentPluginManager;
        private readonly IAddressService _addressService;
        private readonly IHtmlFormatter _htmlFormatter;
        private readonly IApolloManagerService _apolloManagerService;
        private readonly ApolloManagerSettings _apolloManagerSettings;
        private readonly IProductAttributeParser _productAttributeParser;
        private readonly IProductAttributeService _productAttributeService;
        private readonly IProductAttributeFormatter _productAttributeFormatter;
        private readonly OrderSettings _orderSettings;
        private readonly ICustomerService _customerService;
        private readonly ITopicService _topicService;
        private readonly IAccountService _accountService;

        public static string ReportType = "1";
        public static string ReportTypeName = "Account";
        public static string FooterDetails = string.Empty;
        public static string ReportName = string.Empty;
        public static string ReportDetails = string.Empty;
        public static string ReportDate = string.Empty;
        public static string ReportPromo = string.Empty;
        public static string ProductName = string.Empty;
        public static string ProductAttributes = string.Empty;
        public static bool LogoExists = false;
        public static Picture LogoPicture = new Picture();

        public static OrderItem HeadingItem = new OrderItem();
        public static Font Font = new Font();
        public static Font TitleFont = new Font();
        public static Font LargeTitleFont = new Font();
        public static Font AttributesFont = new Font();
        public static Language Language = new Language();
        public static Document Document = new Document();

        #endregion

        #region Ctor

        public ApolloManagerPdfService(AddressSettings addressSettings,
            IAddressAttributeFormatter addressAttributeFormatter,
            CatalogSettings catalogSettings,
            ICountryService countryService,
            CurrencySettings currencySettings,
            ICurrencyService currencyService,
            IDateTimeHelper dateTimeHelper,
            IGiftCardService giftCardService,
            ILanguageService languageService,
            ILocalizationService localizationService,
            IMeasureService measureService,
            INopFileProvider fileProvider,
            IOrderService orderService,
            IPaymentService paymentService,
            IPictureService pictureService,
            IPriceFormatter priceFormatter,
            IProductService productService,
            IRewardPointService rewardPointService,
            IStateProvinceService stateProvinceService,
            ISettingService settingService,
            IStoreContext storeContext,
            IStoreService storeService,
            ITaxService taxService,
            TaxSettings taxSettings,
            IVendorService vendorService,
            IWorkContext workContext,
            MeasureSettings measureSettings,
            PdfSettings pdfSettings,
            VendorSettings vendorSettings,
            IPaymentPluginManager paymentPluginManager,
            IAddressService addressService,
            IHtmlFormatter htmlFormatter,
            IApolloManagerService apolloManagerService,
            ApolloManagerSettings apolloManagerSettings,
            IProductAttributeParser productAttributeParser,
            IProductAttributeService productAttributeService,
            IProductAttributeFormatter productAttributeFormatter,
            OrderSettings orderSettings,
            ICustomerService customerService,
            ITopicService topicService,
            IAccountService accountService)
        {
            _addressSettings = addressSettings;
            _addressAttributeFormatter = addressAttributeFormatter;
            _catalogSettings = catalogSettings;
            _countryService = countryService;
            _currencySettings = currencySettings;
            _currencyService = currencyService;
            _priceFormatter = priceFormatter;
            _productService = productService;
            _rewardPointService = rewardPointService;
            _vendorSettings = vendorSettings;
            _vendorService = vendorService;
            _dateTimeHelper = dateTimeHelper;
            _giftCardService = giftCardService;
            _languageService = languageService;
            _localizationService = localizationService;
            _fileProvider = fileProvider;
            _pictureService = pictureService;
            _settingService = settingService;
            _storeContext = storeContext;
            _storeService = storeService;
            _taxService = taxService;
            _taxSettings = taxSettings;
            _workContext = workContext;
            _pdfSettings = pdfSettings;
            _orderService = orderService;
            _paymentService = paymentService;
            _paymentPluginManager = paymentPluginManager;
            _stateProvinceService = stateProvinceService;
            _addressService = addressService;
            _htmlFormatter = htmlFormatter;
            _apolloManagerService = apolloManagerService;
            _apolloManagerSettings = apolloManagerSettings;
            _productAttributeParser = productAttributeParser;
            _productAttributeService = productAttributeService;
            _productAttributeFormatter = productAttributeFormatter;
            _orderSettings = orderSettings;
            _customerService = customerService;
            _topicService = topicService;
            _accountService = accountService;   
        }

        #endregion

        #region Utilities

        public class PageHeaderFooter : PdfPageEventHelper
        {
            public PageHeaderFooter()
            {
            }

            private readonly Font _pageNumberFont = new Font(Font.HELVETICA, 8f, Font.NORMAL);

            public override void OnStartPage(PdfWriter writer, Document document)
            {
                var orderItemPdfService = EngineContext.Current.Resolve<IApolloManagerPdfService>();

                if (ReportTypeName.Contains("AccountReport"))
                    orderItemPdfService.PrintAccountFormatedHeader(document).Wait();
            }

            public override void OnEndPage(PdfWriter writer, Document document)
            {
                AddPageNumber(writer, document, FooterDetails);
            }

            private void AddPageNumber(PdfWriter writer, Document document, string otherDetails)
            {

                var text = writer.PageNumber.ToString();

                var numberTable = new PdfPTable(2) { WidthPercentage = 100f };
                numberTable.SetTotalWidth(new float[] { document.PageSize.Width - 200, 120 });

                var textCell = new PdfPCell(new Phrase(otherDetails, _pageNumberFont))
                { HorizontalAlignment = Element.ALIGN_LEFT, Border = Rectangle.TOP_BORDER, BorderWidthTop = 0.5f };

                var numberCell = new PdfPCell(new Phrase(text, _pageNumberFont))
                { HorizontalAlignment = Element.ALIGN_RIGHT, Border = Rectangle.TOP_BORDER, BorderWidthTop = 0.5f };

                numberTable.AddCell(textCell);

                numberTable.AddCell(numberCell);

                numberTable.WriteSelectedRows(0, -1, document.LeftMargin, document.Bottom - 10, writer.DirectContent);
            }
        }


        /// <summary>
        /// Get font
        /// </summary>
        /// <returns>Font</returns>
        protected virtual Font GetFont()
        {
            //nopCommerce supports Unicode characters
            //nopCommerce uses Free Serif font by default (~/App_Data/Pdf/FreeSerif.ttf file)
            //It was downloaded from http://savannah.gnu.org/projects/freefont
            return GetFont(_apolloManagerSettings.FontFileName);
        }

        /// <summary>
        /// Get font
        /// </summary>
        /// <param name="fontFileName">Font file name</param>
        /// <returns>Font</returns>
        protected Font GetFont(string fontFileName)
        {
            if (fontFileName == null)
                throw new ArgumentNullException(nameof(fontFileName));

            try
            {
                var fontPath = _fileProvider.Combine(_fileProvider.MapPath("~/Plugins/SSI.Apollo.Manager/Content/Fonts/"), fontFileName);
                var baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                var font = new Font(baseFont, 10, Font.NORMAL);
                return font;
            }
            catch
            {
                try
                {
                    var fontPath = _fileProvider.Combine(_fileProvider.MapPath("~/App_Data/Pdf/"), fontFileName);
                    var baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    var font = new Font(baseFont, 10, Font.NORMAL);
                    return font;
                }
                catch
                {
                    var fontPath = _fileProvider.Combine(_fileProvider.MapPath("~/App_Data/Pdf/"), "FreeSerif.ttf");
                    var baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    var font = new Font(baseFont, 10, Font.NORMAL);
                    return font;
                }
            }
        }

        /// <summary>
        /// Get font direction
        /// </summary>
        /// <param name="lang">Language</param>
        /// <returns>Font direction</returns>
        protected virtual int GetDirection(Language lang)
        {
            return lang.Rtl ? PdfWriter.RUN_DIRECTION_RTL : PdfWriter.RUN_DIRECTION_LTR;
        }

        /// <summary>
        /// Get element alignment
        /// </summary>
        /// <param name="lang">Language</param>
        /// <param name="isOpposite">Is opposite?</param>
        /// <returns>Element alignment</returns>
        protected virtual int GetAlignment(Language lang, bool isOpposite = false)
        {
            //if we need the element to be opposite, like logo etc`.
            if (!isOpposite)
                return lang.Rtl ? Element.ALIGN_RIGHT : Element.ALIGN_LEFT;

            return lang.Rtl ? Element.ALIGN_LEFT : Element.ALIGN_RIGHT;
        }

        /// <summary>
        /// Get PDF cell
        /// </summary>
        /// <param name="resourceKey">Locale</param>
        /// <param name="lang">Language</param>
        /// <param name="font">Font</param>
        /// <returns>PDF cell</returns>
        protected async Task<PdfPCell> GetPdfCellAsync(string resourceKey, Language lang, Font font)
        {
            return new PdfPCell(new Phrase(await _localizationService.GetResourceAsync(resourceKey, lang.Id), font));
        }

        /// <summary>
        /// Get PDF cell
        /// </summary>
        /// <param name="text">Text</param>
        /// <param name="font">Font</param>
        /// <returns>PDF cell</returns>
        protected virtual PdfPCell GetPdfCell(object text, Font font)
        {
            return new PdfPCell(new Phrase(text.ToString(), font));
        }

        /// <summary>
        /// Get paragraph
        /// </summary>
        /// <param name="resourceKey">Locale</param>
        /// <param name="lang">Language</param>
        /// <param name="font">Font</param>
        /// <param name="args">Locale arguments</param>
        /// <returns>Paragraph</returns>
        protected async Task<Paragraph> GetParagraph(string resourceKey, Language lang, Font font, params object[] args)
        {
            return await GetParagraph(resourceKey, string.Empty, lang, font, args);
        }

        /// <summary>
        /// Get paragraph
        /// </summary>
        /// <param name="resourceKey">Locale</param>
        /// <param name="lang">Language</param>
        /// <param name="font">Font</param>
        /// <param name="args">Locale arguments</param>
        /// <returns>Paragraph</returns>
        protected async virtual Task<Paragraph> GetParagraphAsync(string resourceKey, Language lang, Font font, params object[] args)
        {
            return await GetParagraphAsync(resourceKey, string.Empty, lang, font, args);
        }

        /// <summary>
        /// Get paragraph
        /// </summary>
        /// <param name="resourceKey">Locale</param>
        /// <param name="indent">Indent</param>
        /// <param name="lang">Language</param>
        /// <param name="font">Font</param>
        /// <param name="args">Locale arguments</param>
        /// <returns>Paragraph</returns>
        protected async virtual Task<Paragraph> GetParagraphAsync(string resourceKey, string indent, Language lang, Font font, params object[] args)
        {
            var formatText = await _localizationService.GetResourceAsync(resourceKey, lang.Id);
            return new Paragraph(indent + (args.Any() ? string.Format(formatText, args) : formatText), font);
        }

        /// <summary>
        /// Get paragraph
        /// </summary>
        /// <param name="resourceKey">Locale</param>
        /// <param name="indent">Indent</param>
        /// <param name="lang">Language</param>
        /// <param name="font">Font</param>
        /// <param name="args">Locale arguments</param>
        /// <returns>Paragraph</returns>
        protected async Task<Paragraph> GetParagraph(string resourceKey, string indent, Language lang, Font font, params object[] args)
        {
            var formatText = await _localizationService.GetResourceAsync(resourceKey, lang.Id);
            return new Paragraph(indent + (args.Any() ? string.Format(formatText, args) : formatText), font);
        }

        /// <summary>
        /// Print header
        /// </summary>
        /// <param name="pdfSettingsByStore">PDF settings</param>
        /// <param name="lang">Language</param>
        /// <param name="order">Order</param>
        /// <param name="font">Text font</param>
        /// <param name="titleFont">Title font</param>
        /// <param name="doc">Document</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task PrintHeaderAsync(PdfSettings pdfSettingsByStore, Language lang, Order order, Font font, Font titleFont, Document doc)
        {
            var customer = await _customerService.GetCustomerByIdAsync(order.CustomerId);

            var accountService = EngineContext.Current.Resolve<IAccountService>();

            bool isInvoice = accountService.IsOrderApproved(order.Id);
            bool isQuote = order.OrderStatusId == (int)CustomOrderStatus.Quote;

            //logo
            var logoPicture = await _pictureService.GetPictureByIdAsync(pdfSettingsByStore.LogoPictureId);
            var logoExists = logoPicture != null;

            var headerFont = GetFont();
            headerFont.SetStyle(Font.BOLD);
            headerFont.Color = BaseColor.Black;
            headerFont.Size = 16;

            //header
            var headerTable = new PdfPTable(logoExists ? 2 : 1)
            {
                RunDirection = GetDirection(lang)
            };
            headerTable.DefaultCell.Border = Rectangle.NO_BORDER;

            var cellHeader = GetPdfCell(string.Format(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Pdf.CompanyName", lang.Id), _apolloManagerSettings.CompanyName), headerFont);
            cellHeader.Border = Rectangle.NO_BORDER;
            cellHeader.Phrase.Add(new Phrase(Environment.NewLine));

            var systemCustomer = await _customerService.GetCustomerBySystemNameAsync(ApolloManagerDefaults.SystemCustomerName);
            if (systemCustomer != null)
                await PrintCompanyAdddess(systemCustomer, lang, titleFont, order, font, cellHeader);

            headerTable.AddCell(cellHeader);

            if (logoExists)
                headerTable.SetWidths(lang.Rtl ? new[] { 0.4f, 0.6f } : new[] { 0.6f, 0.4f });
            headerTable.WidthPercentage = 100f;

            //logo               
            if (logoExists)
            {
                var logoFilePath = await _pictureService.GetThumbLocalPathAsync(logoPicture, 0, false);
                var logo = Image.GetInstance(logoFilePath);
                logo.Alignment = GetAlignment(lang, true);
                float size = 100;
                if (_apolloManagerSettings.LogoSize != 0)
                    size = _apolloManagerSettings.LogoSize;
                logo.ScaleToFit(size, size);

                var cellLogo = new PdfPCell { Border = Rectangle.NO_BORDER };
                cellLogo.AddElement(logo);
                headerTable.AddCell(cellLogo);
            }

            doc.Add(headerTable);

            //header
            headerTable = new PdfPTable(2)
            {
                RunDirection = GetDirection(lang)
            };
            headerTable.DefaultCell.Border = Rectangle.NO_BORDER;
            headerTable.SetWidths(lang.Rtl ? new[] { 0.4f, 0.6f } : new[] { 0.6f, 0.4f });
            headerTable.WidthPercentage = 100f;

            headerTable.AddCell("");
            headerTable.AddCell("");
            headerTable.AddCell("");

            string documentType = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Pdf.Order", lang.Id);
            if (isQuote)
                documentType = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Pdf.Quote", lang.Id);
            else if (isInvoice)
                documentType = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Pdf.Invoice", lang.Id);

            cellHeader = GetPdfCell(documentType, headerFont);
            cellHeader.Border = Rectangle.NO_BORDER;
            cellHeader.Phrase.Add(new Phrase(Environment.NewLine));
            headerTable.AddCell(cellHeader);

            headerTable.AddCell("");

            cellHeader = GetPdfCell(documentType, font);
            cellHeader.Phrase.Add(new Phrase(" "));
            cellHeader.Border = Rectangle.NO_BORDER;
            cellHeader.Phrase.Add(await GetParagraph("Plugins.Apollo.Manager.Pdf.DocumentNumber", lang, font, order.CustomOrderNumber));
            cellHeader.Phrase.Add(new Phrase(Environment.NewLine));

            cellHeader.Phrase.Add(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.OrderCreated",
                lang, font, (await _dateTimeHelper.ConvertToUserTimeAsync(order.CreatedOnUtc, DateTimeKind.Utc)).ToString("D", new CultureInfo(lang.LanguageCulture))));
            cellHeader.Phrase.Add(new Phrase(Environment.NewLine));

            if (isInvoice && customer != null)
            {
                var dateInvoiced = accountService.GetDateApproved(order.Id);
                if (dateInvoiced.HasValue)
                {
                    cellHeader.Phrase.Add(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.OrderInvoiced",
                        lang, font, (await _dateTimeHelper.ConvertToUserTimeAsync(dateInvoiced.Value, DateTimeKind.Utc)).ToString("D", new CultureInfo(lang.LanguageCulture))));
                    var invoiceDueDate = await accountService.GetInvoiceDueDate(order.Id, customer);
                    cellHeader.Phrase.Add(new Phrase(Environment.NewLine));

                    if (invoiceDueDate.HasValue)
                    {
                        cellHeader.Phrase.Add(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.InvoiceDue",
                            lang, font, (await _dateTimeHelper.ConvertToUserTimeAsync(invoiceDueDate.Value, DateTimeKind.Utc)).ToString("D", new CultureInfo(lang.LanguageCulture))));
                        cellHeader.Phrase.Add(new Phrase(Environment.NewLine));
                    }
                    else
                    {
                        cellHeader.Phrase.Add(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.InvoiceDueNow", lang, font));
                        cellHeader.Phrase.Add(new Phrase(Environment.NewLine));
                    }
                }
            }

            cellHeader.Phrase.Add(new Phrase(Environment.NewLine));
            cellHeader.HorizontalAlignment = Element.ALIGN_LEFT;
            cellHeader.Border = Rectangle.NO_BORDER;

            headerTable.AddCell(cellHeader);

            doc.Add(headerTable);
        }

        /// <summary>
        /// Print footer
        /// </summary>
        /// <param name="pdfSettingsByStore">PDF settings</param>
        /// <param name="pdfWriter">PDF writer</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="lang">Language</param>
        /// <param name="font">Font</param>
        protected virtual void PrintFooter(PdfSettings pdfSettingsByStore, PdfWriter pdfWriter, Rectangle pageSize, Language lang, Font font)
        {
            if (string.IsNullOrEmpty(pdfSettingsByStore.InvoiceFooterTextColumn1) && string.IsNullOrEmpty(pdfSettingsByStore.InvoiceFooterTextColumn2))
                return;

            var column1Lines = string.IsNullOrEmpty(pdfSettingsByStore.InvoiceFooterTextColumn1)
                ? new List<string>()
                : pdfSettingsByStore.InvoiceFooterTextColumn1
                    .Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries)
                    .ToList();
            var column2Lines = string.IsNullOrEmpty(pdfSettingsByStore.InvoiceFooterTextColumn2)
                ? new List<string>()
                : pdfSettingsByStore.InvoiceFooterTextColumn2
                    .Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries)
                    .ToList();

            if (!column1Lines.Any() && !column2Lines.Any())
                return;

            var totalLines = Math.Max(column1Lines.Count, column2Lines.Count);
            const float margin = 43;

            //if you have really a lot of lines in the footer, then replace 9 with 10 or 11
            var footerHeight = totalLines * 9;
            var directContent = pdfWriter.DirectContent;
            directContent.MoveTo(pageSize.GetLeft(margin), pageSize.GetBottom(margin) + footerHeight);
            directContent.LineTo(pageSize.GetRight(margin), pageSize.GetBottom(margin) + footerHeight);
            directContent.Stroke();

            var footerTable = new PdfPTable(2)
            {
                WidthPercentage = 100f,
                RunDirection = GetDirection(lang)
            };
            footerTable.SetTotalWidth(new float[] { 250, 250 });

            //column 1
            if (column1Lines.Any())
            {
                var column1 = new PdfPCell(new Phrase())
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_LEFT
                };

                foreach (var footerLine in column1Lines)
                {
                    column1.Phrase.Add(new Phrase(footerLine, font));
                    column1.Phrase.Add(new Phrase(Environment.NewLine));
                }

                footerTable.AddCell(column1);
            }
            else
            {
                var column = new PdfPCell(new Phrase(" ")) { Border = Rectangle.NO_BORDER };
                footerTable.AddCell(column);
            }

            //column 2
            if (column2Lines.Any())
            {
                var column2 = new PdfPCell(new Phrase())
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_LEFT
                };

                foreach (var footerLine in column2Lines)
                {
                    column2.Phrase.Add(new Phrase(footerLine, font));
                    column2.Phrase.Add(new Phrase(Environment.NewLine));
                }

                footerTable.AddCell(column2);
            }
            else
            {
                var column = new PdfPCell(new Phrase(" ")) { Border = Rectangle.NO_BORDER };
                footerTable.AddCell(column);
            }

            footerTable.WriteSelectedRows(0, totalLines, pageSize.GetLeft(margin), pageSize.GetBottom(margin) + footerHeight, directContent);
        }

        /// <summary>
        /// Print addresses
        /// </summary>
        /// <param name="vendorId">Vendor identifier</param>
        /// <param name="lang">Language</param>
        /// <param name="titleFont">Title font</param>
        /// <param name="order">Order</param>
        /// <param name="font">Text font</param>
        /// <param name="doc">Document</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task PrintAddressesAsync(int vendorId, Language lang, Font titleFont, Order order, Font font, Document doc)
        {
            var addressTable = new PdfPTable(2) { RunDirection = GetDirection(lang) };
            addressTable.DefaultCell.Border = Rectangle.NO_BORDER;
            addressTable.WidthPercentage = 100f;
            addressTable.SetWidths(new[] { 50, 50 });

            //billing info
            await PrintBillingInfoAsync(vendorId, lang, titleFont, order, font, addressTable);

            //shipping info
            await PrintShippingInfoAsync(lang, order, titleFont, font, addressTable);

            doc.Add(addressTable);
            doc.Add(new Paragraph(" "));
        }

        /// <summary>
        /// Print shipping info
        /// </summary>
        /// <param name="lang">Language</param>
        /// <param name="order">Order</param>
        /// <param name="titleFont">Title font</param>
        /// <param name="font">Text font</param>
        /// <param name="addressTable">PDF table for address</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task PrintShippingInfoAsync(Language lang, Order order, Font titleFont, Font font, PdfPTable addressTable)
        {
            var shippingAddressPdf = new PdfPTable(1)
            {
                RunDirection = GetDirection(lang)
            };
            shippingAddressPdf.DefaultCell.Border = Rectangle.NO_BORDER;

            if (order.ShippingStatus != ShippingStatus.ShippingNotRequired)
            {
                //cell = new PdfPCell();
                //cell.Border = Rectangle.NO_BORDER;
                const string indent = "   ";

                if (!order.PickupInStore)
                {
                    if (order.ShippingAddressId == null || await _addressService.GetAddressByIdAsync(order.ShippingAddressId.Value) is not Address shippingAddress)
                        throw new NopException($"Shipping is required, but address is not available. Order ID = {order.Id}");

                    shippingAddressPdf.AddCell(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.ShippingInformation", lang, titleFont));
                    if (!string.IsNullOrEmpty(shippingAddress.Company))
                        shippingAddressPdf.AddCell(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.Company", indent, lang, font, shippingAddress.Company));
                    shippingAddressPdf.AddCell(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.Name", indent, lang, font, shippingAddress.FirstName + " " + shippingAddress.LastName));
                    if (_addressSettings.PhoneEnabled)
                        shippingAddressPdf.AddCell(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.Phone", indent, lang, font, shippingAddress.PhoneNumber));
                    if (_addressSettings.FaxEnabled && !string.IsNullOrEmpty(shippingAddress.FaxNumber))
                        shippingAddressPdf.AddCell(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.Fax", indent, lang, font, shippingAddress.FaxNumber));
                    if (_addressSettings.StreetAddressEnabled)
                        shippingAddressPdf.AddCell(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.Address", indent, lang, font, shippingAddress.Address1));
                    if (_addressSettings.StreetAddress2Enabled && !string.IsNullOrEmpty(shippingAddress.Address2))
                        shippingAddressPdf.AddCell(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.Address2", indent, lang, font, shippingAddress.Address2));
                    if (_addressSettings.CityEnabled || _addressSettings.StateProvinceEnabled ||
                        _addressSettings.CountyEnabled || _addressSettings.ZipPostalCodeEnabled)
                    {
                        var addressLine = $"{indent}{shippingAddress.City}, " +
                            $"{(!string.IsNullOrEmpty(shippingAddress.County) ? $"{shippingAddress.County}, " : string.Empty)}" +
                            $"{(await _stateProvinceService.GetStateProvinceByAddressAsync(shippingAddress) is StateProvince stateProvince ? await _localizationService.GetLocalizedAsync(stateProvince, x => x.Name, lang.Id) : string.Empty)} " +
                            $"{shippingAddress.ZipPostalCode}";
                        shippingAddressPdf.AddCell(new Paragraph(addressLine, font));
                    }

                    if (_addressSettings.CountryEnabled && await _countryService.GetCountryByAddressAsync(shippingAddress) is Country country)
                    {
                        shippingAddressPdf.AddCell(
                            new Paragraph(indent + await _localizationService.GetLocalizedAsync(country, x => x.Name, lang.Id), font));
                    }
                    //custom attributes
                    var customShippingAddressAttributes = await _addressAttributeFormatter
                        .FormatAttributesAsync(shippingAddress.CustomAttributes, $"<br />{indent}");
                    if (!string.IsNullOrEmpty(customShippingAddressAttributes))
                    {
                        var text = _htmlFormatter.ConvertHtmlToPlainText(customShippingAddressAttributes, true, true);
                        shippingAddressPdf.AddCell(new Paragraph(indent + text, font));
                    }

                    shippingAddressPdf.AddCell(new Paragraph(" "));
                }
                else if (order.PickupAddressId.HasValue && await _addressService.GetAddressByIdAsync(order.PickupAddressId.Value) is Address pickupAddress)
                {
                    shippingAddressPdf.AddCell(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.Pickup", lang, titleFont));

                    if (!string.IsNullOrEmpty(pickupAddress.Address1))
                        shippingAddressPdf.AddCell(new Paragraph(
                            $"{indent}{string.Format(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Pdf.Address", lang.Id), pickupAddress.Address1)}",
                            font));

                    if (!string.IsNullOrEmpty(pickupAddress.City))
                        shippingAddressPdf.AddCell(new Paragraph($"{indent}{pickupAddress.City}", font));

                    if (!string.IsNullOrEmpty(pickupAddress.County))
                        shippingAddressPdf.AddCell(new Paragraph($"{indent}{pickupAddress.County}", font));

                    if (await _countryService.GetCountryByAddressAsync(pickupAddress) is Country country)
                        shippingAddressPdf.AddCell(
                            new Paragraph($"{indent}{await _localizationService.GetLocalizedAsync(country, x => x.Name, lang.Id)}", font));

                    if (!string.IsNullOrEmpty(pickupAddress.ZipPostalCode))
                        shippingAddressPdf.AddCell(new Paragraph($"{indent}{pickupAddress.ZipPostalCode}", font));

                    shippingAddressPdf.AddCell(new Paragraph(" "));
                }

                shippingAddressPdf.AddCell(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.ShippingMethod", indent, lang, font, order.ShippingMethod));
                shippingAddressPdf.AddCell(new Paragraph());

                addressTable.AddCell(shippingAddressPdf);
            }
            else
            {
                shippingAddressPdf.AddCell(new Paragraph());
                addressTable.AddCell(shippingAddressPdf);
            }
        }

        /// <summary>
        /// Print billing info
        /// </summary>
        /// <param name="vendorId">Vendor identifier</param>
        /// <param name="lang">Language</param>
        /// <param name="titleFont">Title font</param>
        /// <param name="order">Order</param>
        /// <param name="font">Text font</param>
        /// <param name="addressTable">Address PDF table</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task PrintBillingInfoAsync(int vendorId, Language lang, Font titleFont, Order order, Font font, PdfPTable addressTable)
        {
            const string indent = "   ";
            var billingAddressPdf = new PdfPTable(1) { RunDirection = GetDirection(lang) };
            billingAddressPdf.DefaultCell.Border = Rectangle.NO_BORDER;

            billingAddressPdf.AddCell(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.BillingInformation", lang, titleFont));

            var billingAddress = await _addressService.GetAddressByIdAsync(order.BillingAddressId);

            if (_addressSettings.CompanyEnabled && !string.IsNullOrEmpty(billingAddress.Company))
                billingAddressPdf.AddCell(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.Company", indent, lang, font, billingAddress.Company));

            billingAddressPdf.AddCell(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.Name", indent, lang, font, billingAddress.FirstName + " " + billingAddress.LastName));

            if (_addressSettings.PhoneEnabled)
                billingAddressPdf.AddCell(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.Phone", indent, lang, font, billingAddress.PhoneNumber));

            if (_addressSettings.FaxEnabled && !string.IsNullOrEmpty(billingAddress.FaxNumber))
                billingAddressPdf.AddCell(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.Fax", indent, lang, font, billingAddress.FaxNumber));

            if (_addressSettings.StreetAddressEnabled)
                billingAddressPdf.AddCell(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.Address", indent, lang, font, billingAddress.Address1));

            if (_addressSettings.StreetAddress2Enabled && !string.IsNullOrEmpty(billingAddress.Address2))
                billingAddressPdf.AddCell(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.Address2", indent, lang, font, billingAddress.Address2));

            if (_addressSettings.CityEnabled || _addressSettings.StateProvinceEnabled ||
                _addressSettings.CountyEnabled || _addressSettings.ZipPostalCodeEnabled)
            {
                var addressLine = $"{indent}{billingAddress.City}, " +
                    $"{(!string.IsNullOrEmpty(billingAddress.County) ? $"{billingAddress.County}, " : string.Empty)}" +
                    $"{(await _stateProvinceService.GetStateProvinceByAddressAsync(billingAddress) is StateProvince stateProvince ? await _localizationService.GetLocalizedAsync(stateProvince, x => x.Name, lang.Id) : string.Empty)} " +
                    $"{billingAddress.ZipPostalCode}";
                billingAddressPdf.AddCell(new Paragraph(addressLine, font));
            }

            if (_addressSettings.CountryEnabled && await _countryService.GetCountryByAddressAsync(billingAddress) is Country country)
                billingAddressPdf.AddCell(new Paragraph(indent + await _localizationService.GetLocalizedAsync(country, x => x.Name, lang.Id), font));

            //VAT number
            if (!string.IsNullOrEmpty(order.VatNumber))
                billingAddressPdf.AddCell(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.VATNumber", indent, lang, font, order.VatNumber));

            //custom attributes
            var customBillingAddressAttributes = await _addressAttributeFormatter
                .FormatAttributesAsync(billingAddress.CustomAttributes, $"<br />{indent}");
            if (!string.IsNullOrEmpty(customBillingAddressAttributes))
            {
                var text = _htmlFormatter.ConvertHtmlToPlainText(customBillingAddressAttributes, true, true);
                billingAddressPdf.AddCell(new Paragraph(indent + text, font));
            }

            //vendors payment details
            if (vendorId == 0)
            {
                //payment method
                var paymentMethod = await _paymentPluginManager.LoadPluginBySystemNameAsync(order.PaymentMethodSystemName);
                var paymentMethodStr = paymentMethod != null
                    ? await _localizationService.GetLocalizedFriendlyNameAsync(paymentMethod, lang.Id)
                    : order.PaymentMethodSystemName;
                if (!string.IsNullOrEmpty(paymentMethodStr))
                {
                    billingAddressPdf.AddCell(new Paragraph(" "));
                    billingAddressPdf.AddCell(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.PaymentMethod", indent, lang, font, paymentMethodStr));
                    billingAddressPdf.AddCell(new Paragraph());
                }

                //custom values
                var customValues = _paymentService.DeserializeCustomValues(order);
                if (customValues != null)
                {
                    foreach (var item in customValues)
                    {
                        billingAddressPdf.AddCell(new Paragraph(" "));
                        billingAddressPdf.AddCell(new Paragraph(indent + item.Key + ": " + item.Value, font));
                        billingAddressPdf.AddCell(new Paragraph());
                    }
                }
            }

            addressTable.AddCell(billingAddressPdf);
        }

        /// <summary>
        /// Print checkout attributes
        /// </summary>
        /// <param name="vendorId">Vendor identifier</param>
        /// <param name="order">Order</param>
        /// <param name="doc">Document</param>
        /// <param name="lang">Language</param>
        /// <param name="font">Font</param>
        protected virtual void PrintCheckoutAttributes(int vendorId, Order order, Document doc, Language lang, Font font)
        {
            //vendors cannot see checkout attributes
            if (vendorId != 0 || string.IsNullOrEmpty(order.CheckoutAttributeDescription))
                return;

            doc.Add(new Paragraph(" "));
            var attribTable = new PdfPTable(1)
            {
                RunDirection = GetDirection(lang),
                WidthPercentage = 100f
            };

            var cCheckoutAttributes = GetPdfCell(_htmlFormatter.ConvertHtmlToPlainText(order.CheckoutAttributeDescription, true, true), font);
            cCheckoutAttributes.Border = Rectangle.NO_BORDER;
            cCheckoutAttributes.HorizontalAlignment = Element.ALIGN_RIGHT;
            attribTable.AddCell(cCheckoutAttributes);
            doc.Add(attribTable);
        }

        /// <summary>
        /// Print products
        /// </summary>
        /// <param name="vendorId">Vendor identifier</param>
        /// <param name="lang">Language</param>
        /// <param name="titleFont">Title font</param>
        /// <param name="doc">Document</param>
        /// <param name="order">Order</param>
        /// <param name="font">Text font</param>
        /// <param name="attributesFont">Product attributes font</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task PrintProductsAsync(int vendorId, Language lang, Font titleFont, Document doc, Order order, Font font, Font attributesFont)
        {
            var productsHeader = new PdfPTable(1)
            {
                RunDirection = GetDirection(lang),
                WidthPercentage = 100f
            };
            var cellProducts = await GetPdfCellAsync("Plugins.Apollo.Manager.Pdf.OrderItems", lang, titleFont);
            cellProducts.Border = Rectangle.NO_BORDER;
            productsHeader.AddCell(cellProducts);
            doc.Add(productsHeader);
            doc.Add(new Paragraph(" "));

            //a vendor should have access only to products
            var orderItems = await _orderService.GetOrderItemsAsync(order.Id, vendorId: vendorId);

            var count = 4 + (_catalogSettings.ShowSkuOnProductDetailsPage ? 1 : 0)
                        + (_vendorSettings.ShowVendorOnOrderDetailsPage ? 1 : 0);

            var productsTable = new PdfPTable(count)
            {
                RunDirection = GetDirection(lang),
                WidthPercentage = 100f
            };

            var widths = new Dictionary<int, int[]>
            {
                { 4, new[] { 50, 20, 10, 20 } },
                { 5, new[] { 45, 15, 15, 10, 15 } },
                { 6, new[] { 40, 13, 13, 12, 10, 12 } }
            };

            productsTable.SetWidths(lang.Rtl ? widths[count].Reverse().ToArray() : widths[count]);

            //product name
            var cellProductItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Pdf.ProductName", lang, font);
            cellProductItem.BackgroundColor = BaseColor.LightGray;
            cellProductItem.HorizontalAlignment = Element.ALIGN_CENTER;
            productsTable.AddCell(cellProductItem);

            //SKU
            if (_catalogSettings.ShowSkuOnProductDetailsPage)
            {
                cellProductItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Pdf.SKU", lang, font);
                cellProductItem.BackgroundColor = BaseColor.LightGray;
                cellProductItem.HorizontalAlignment = Element.ALIGN_CENTER;
                productsTable.AddCell(cellProductItem);
            }

            //Vendor name
            if (_vendorSettings.ShowVendorOnOrderDetailsPage)
            {
                cellProductItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Pdf.VendorName", lang, font);
                cellProductItem.BackgroundColor = BaseColor.LightGray;
                cellProductItem.HorizontalAlignment = Element.ALIGN_CENTER;
                productsTable.AddCell(cellProductItem);
            }

            //price
            cellProductItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Pdf.ProductPrice", lang, font);
            cellProductItem.BackgroundColor = BaseColor.LightGray;
            cellProductItem.HorizontalAlignment = Element.ALIGN_CENTER;
            productsTable.AddCell(cellProductItem);

            //qty
            cellProductItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Pdf.ProductQuantity", lang, font);
            cellProductItem.BackgroundColor = BaseColor.LightGray;
            cellProductItem.HorizontalAlignment = Element.ALIGN_CENTER;
            productsTable.AddCell(cellProductItem);

            //total
            cellProductItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Pdf.ProductTotal", lang, font);
            cellProductItem.BackgroundColor = BaseColor.LightGray;
            cellProductItem.HorizontalAlignment = Element.ALIGN_CENTER;
            productsTable.AddCell(cellProductItem);

            var vendors = _vendorSettings.ShowVendorOnOrderDetailsPage ? await _vendorService.GetVendorsByProductIdsAsync(orderItems.Select(item => item.ProductId).ToArray()) : new List<Vendor>();

            foreach (var orderItem in orderItems)
            {
                var product = await _productService.GetProductByIdAsync(orderItem.ProductId);

                var pAttribTable = new PdfPTable(1) { RunDirection = GetDirection(lang) };
                pAttribTable.DefaultCell.Border = Rectangle.NO_BORDER;

                //product name
                var name = await _localizationService.GetLocalizedAsync(product, x => x.Name, lang.Id);
                pAttribTable.AddCell(new Paragraph(name, font));
                cellProductItem.AddElement(new Paragraph(name, font));
                //attributes
                if (!string.IsNullOrEmpty(orderItem.AttributeDescription))
                {
                    var attributesParagraph =
                        new Paragraph(_htmlFormatter.ConvertHtmlToPlainText(orderItem.AttributeDescription, true, true),
                            attributesFont);
                    pAttribTable.AddCell(attributesParagraph);
                }

                //rental info
                if (product.IsRental)
                {
                    var rentalStartDate = orderItem.RentalStartDateUtc.HasValue
                        ? _productService.FormatRentalDate(product, orderItem.RentalStartDateUtc.Value)
                        : string.Empty;
                    var rentalEndDate = orderItem.RentalEndDateUtc.HasValue
                        ? _productService.FormatRentalDate(product, orderItem.RentalEndDateUtc.Value)
                        : string.Empty;
                    var rentalInfo = string.Format(await _localizationService.GetResourceAsync("Order.Rental.FormattedDate"),
                        rentalStartDate, rentalEndDate);

                    var rentalInfoParagraph = new Paragraph(rentalInfo, attributesFont);
                    pAttribTable.AddCell(rentalInfoParagraph);
                }

                productsTable.AddCell(pAttribTable);

                //SKU
                if (_catalogSettings.ShowSkuOnProductDetailsPage)
                {
                    var sku = await _productService.FormatSkuAsync(product, orderItem.AttributesXml);
                    cellProductItem = GetPdfCell(sku ?? string.Empty, font);
                    cellProductItem.HorizontalAlignment = Element.ALIGN_CENTER;
                    productsTable.AddCell(cellProductItem);
                }

                //Vendor name
                if (_vendorSettings.ShowVendorOnOrderDetailsPage)
                {
                    var vendorName = vendors.FirstOrDefault(v => v.Id == product.VendorId)?.Name ?? string.Empty;
                    cellProductItem = GetPdfCell(vendorName, font);
                    cellProductItem.HorizontalAlignment = Element.ALIGN_CENTER;
                    productsTable.AddCell(cellProductItem);
                }

                //price
                string unitPrice;
                if (order.CustomerTaxDisplayType == TaxDisplayType.IncludingTax)
                {
                    //including tax
                    var unitPriceInclTaxInCustomerCurrency =
                        _currencyService.ConvertCurrency(orderItem.UnitPriceInclTax, order.CurrencyRate);
                    unitPrice = await _priceFormatter.FormatPriceAsync(unitPriceInclTaxInCustomerCurrency, true,
                        order.CustomerCurrencyCode, lang.Id, true);
                }
                else
                {
                    //excluding tax
                    var unitPriceExclTaxInCustomerCurrency =
                        _currencyService.ConvertCurrency(orderItem.UnitPriceExclTax, order.CurrencyRate);
                    unitPrice = await _priceFormatter.FormatPriceAsync(unitPriceExclTaxInCustomerCurrency, true,
                        order.CustomerCurrencyCode, lang.Id, false);
                }

                cellProductItem = GetPdfCell(unitPrice, font);
                cellProductItem.HorizontalAlignment = Element.ALIGN_LEFT;
                productsTable.AddCell(cellProductItem);

                //qty
                cellProductItem = GetPdfCell(orderItem.Quantity, font);
                cellProductItem.HorizontalAlignment = Element.ALIGN_LEFT;
                productsTable.AddCell(cellProductItem);

                //total
                string subTotal;
                if (order.CustomerTaxDisplayType == TaxDisplayType.IncludingTax)
                {
                    //including tax
                    var priceInclTaxInCustomerCurrency =
                        _currencyService.ConvertCurrency(orderItem.PriceInclTax, order.CurrencyRate);
                    subTotal = await _priceFormatter.FormatPriceAsync(priceInclTaxInCustomerCurrency, true, order.CustomerCurrencyCode,
                        lang.Id, true);
                }
                else
                {
                    //excluding tax
                    var priceExclTaxInCustomerCurrency =
                        _currencyService.ConvertCurrency(orderItem.PriceExclTax, order.CurrencyRate);
                    subTotal = await _priceFormatter.FormatPriceAsync(priceExclTaxInCustomerCurrency, true, order.CustomerCurrencyCode,
                        lang.Id, false);
                }

                cellProductItem = GetPdfCell(subTotal, font);
                cellProductItem.HorizontalAlignment = Element.ALIGN_LEFT;
                productsTable.AddCell(cellProductItem);
            }

            doc.Add(productsTable);
        }

        /// <summary>
        /// Get sentance string
        /// </summary>
        /// <param name="PdfPCell">cellItem</param>
        /// <param name="ResourceKey">resourceKey</param>
        /// <param name="details">details</param>
        /// <param name="lang">Language</param>
        /// <returns>Paragraph</returns>
        protected async Task<PdfPCell> GetSentanceString(string resourceKey, string details, Language lang)
        {
            var font = GetFont();
            var fontBold = GetFont();
            fontBold.SetStyle(Font.BOLD);
            fontBold.Color = BaseColor.Black;

            Phrase phrase = new Phrase("", font);
            string keyValue = await _localizationService.GetResourceAsync(resourceKey, lang.Id) + ": ";
            Chunk chunk = new Chunk(keyValue, fontBold);
            phrase.Add(chunk);
            chunk = new Chunk(details, font);
            phrase.Add(chunk);
            var cellItem = GetPdfCell("", font);
            cellItem.Border = Rectangle.NO_BORDER;
            cellItem.Phrase.Add(phrase);
            cellItem.Phrase.Add(new Phrase(Environment.NewLine));
            return cellItem;
        }

        /// <summary>
        /// Print footer
        /// </summary>
        /// <param name="pdfSettingsByStore">PDF settings</param>
        /// <param name="pdfWriter">PDF writer</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="lang">Language</param>
        /// <param name="font">Font</param>
        protected void PrintStandardFooter(PdfSettings pdfSettingsByStore, PdfWriter pdfWriter, Rectangle pageSize, Language lang, Font font)
        {
            if (string.IsNullOrEmpty(pdfSettingsByStore.InvoiceFooterTextColumn1) && string.IsNullOrEmpty(pdfSettingsByStore.InvoiceFooterTextColumn2))
                return;

            var column1Lines = string.IsNullOrEmpty(pdfSettingsByStore.InvoiceFooterTextColumn1)
                ? new List<string>()
                : pdfSettingsByStore.InvoiceFooterTextColumn1
                    .Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries)
                    .ToList();
            var column2Lines = string.IsNullOrEmpty(pdfSettingsByStore.InvoiceFooterTextColumn2)
                ? new List<string>()
                : pdfSettingsByStore.InvoiceFooterTextColumn2
                    .Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries)
                    .ToList();

            if (!column1Lines.Any() && !column2Lines.Any())
                return;

            var totalLines = Math.Max(column1Lines.Count, column2Lines.Count);
            const float margin = 43;

            //if you have really a lot of lines in the footer, then replace 9 with 10 or 11
            var footerHeight = totalLines * 9;
            var directContent = pdfWriter.DirectContent;
            directContent.MoveTo(pageSize.GetLeft(margin), pageSize.GetBottom(margin) + footerHeight);
            directContent.LineTo(pageSize.GetRight(margin), pageSize.GetBottom(margin) + footerHeight);
            directContent.Stroke();

            var footerTable = new PdfPTable(2)
            {
                WidthPercentage = 100f,
                RunDirection = GetDirection(lang)
            };
            footerTable.SetTotalWidth(new float[] { 250, 250 });

            //column 1
            if (column1Lines.Any())
            {
                var column1 = new PdfPCell(new Phrase())
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_LEFT
                };

                foreach (var footerLine in column1Lines)
                {
                    column1.Phrase.Add(new Phrase(footerLine, font));
                    column1.Phrase.Add(new Phrase(Environment.NewLine));
                }

                footerTable.AddCell(column1);
            }
            else
            {
                var column = new PdfPCell(new Phrase(" ")) { Border = Rectangle.NO_BORDER };
                footerTable.AddCell(column);
            }

            //column 2
            if (column2Lines.Any())
            {
                var column2 = new PdfPCell(new Phrase())
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_LEFT
                };

                foreach (var footerLine in column2Lines)
                {
                    column2.Phrase.Add(new Phrase(footerLine, font));
                    column2.Phrase.Add(new Phrase(Environment.NewLine));
                }

                footerTable.AddCell(column2);
            }
            else
            {
                var column = new PdfPCell(new Phrase(" ")) { Border = Rectangle.NO_BORDER };
                footerTable.AddCell(column);
            }

            footerTable.WriteSelectedRows(0, totalLines, pageSize.GetLeft(margin), pageSize.GetBottom(margin) + footerHeight, directContent);
        }

        /// <summary>
        /// Print header
        /// </summary>
        /// <param name="pdfSettingsByStore">PDF settings</param>
        /// <param name="lang">Language</param>
        /// <param name="order">Order</param>
        /// <param name="font">Text font</param>
        /// <param name="titleFont">Title font</param>
        /// <param name="doc">Document</param>
        public async Task PrintAccountReportHeaderAsync(string reportName, PdfSettings pdfSettingsByStore, Language lang, DateTime reporDate)
        {
            TitleFont.Size = 16;
            LargeTitleFont.Size = 24;

            Language = lang;

            //logo
            LogoPicture = await _pictureService.GetPictureByIdAsync(pdfSettingsByStore.LogoPictureId);
            LogoExists = LogoPicture != null;

            //header
            var headerTable = new PdfPTable(LogoExists ? 2 : 1)
            {
                RunDirection = GetDirection(lang)
            };
            headerTable.DefaultCell.Border = Rectangle.NO_BORDER;
            headerTable.WidthPercentage = 100f;

            if (_apolloManagerSettings.ReportType == "1")
            {
                if (LogoExists)
                    headerTable.SetWidths(new[] { 60, 40 });

                var store = await _storeContext.GetCurrentStoreAsync();
                //store info
                var anchor = new Anchor(store.Url.Trim('/'), Font)
                {
                    Reference = store.Url
                };

                ReportName = await _localizationService.GetResourceAsync(reportName, lang.Id, defaultValue: "Report Name");

                ReportDate = await _apolloManagerService.GetLocalisedDateTimeAsync(reporDate, lang);

            }
            else if (_apolloManagerSettings.ReportType == "2")
            {
                if (LogoExists)
                    headerTable.SetWidths(new[] { 65, 35 });

                var store = await _storeContext.GetCurrentStoreAsync();
                //store info
                var anchor = new Anchor(store.Url.Trim('/'), Font)
                {
                    Reference = store.Url
                };

                ReportName = await _localizationService.GetResourceAsync(reportName, lang.Id, defaultValue: "Report Name");
                ReportDate = await _apolloManagerService.GetLocalisedDateTimeAsync(reporDate, lang);
            }
        }

        public async Task PrintAccountFormatedHeader(Document document)
        {

            //header
            var headerTable = new PdfPTable(LogoExists ? 2 : 1)
            {
                RunDirection = GetDirection(Language)
            };

            headerTable.DefaultCell.Border = Rectangle.NO_BORDER;
            headerTable.WidthPercentage = 100f;

            if (_apolloManagerSettings.ReportType == "1")
            {
                if (LogoExists)
                    headerTable.SetWidths(new[] { 60, 40 });
            }
            else if (_apolloManagerSettings.ReportType == "2")
            {
                if (LogoExists)
                    headerTable.SetWidths(new[] { 65, 35 });
            }

            var store = await _storeContext.GetCurrentStoreAsync();
            //store info
            var anchor = new Anchor(store.Url.Trim('/'), Font)
            {
                Reference = store.Url
            };

            var cellHeader = GetPdfCell(ReportName, TitleFont);
            cellHeader.Phrase.Add(new Phrase(Environment.NewLine));

            cellHeader.Phrase.Add(new Phrase(anchor));
            cellHeader.Phrase.Add(new Phrase(Environment.NewLine));

            cellHeader.Phrase.Add(await GetParagraphAsync("Plugin.Apollo.Appointments.Admin.PdfReport.ReportDate", Language, Font, ReportDate));
            cellHeader.Phrase.Add(new Phrase(Environment.NewLine));

            cellHeader.HorizontalAlignment = Element.ALIGN_LEFT;
            cellHeader.Border = Rectangle.NO_BORDER;
            headerTable.AddCell(cellHeader);

            var cellLogo = new PdfPCell { Border = Rectangle.NO_BORDER };

            //logo           
            if (LogoExists)
            {
                var logoFilePath = await _pictureService.GetThumbLocalPathAsync(LogoPicture, 0, false);
                var logo = Image.GetInstance(logoFilePath);
                float size = 60;
                if (_apolloManagerSettings.LogoSize != 0)
                    size = _apolloManagerSettings.LogoSize * 6 / 10;
                logo.ScaleToFit(size, size);
                logo.Border = 0;

                cellLogo = new PdfPCell { Border = Rectangle.NO_BORDER };
                cellLogo.VerticalAlignment = Cell.ALIGN_TOP;
                cellLogo.HorizontalAlignment = Cell.ALIGN_RIGHT;
                cellLogo.AddElement(logo);
                headerTable.AddCell(cellLogo);

                var cellPromoLeftHeader = GetPdfCell(" ", TitleFont);
                cellPromoLeftHeader.HorizontalAlignment = Element.ALIGN_LEFT;
                cellPromoLeftHeader.Border = Rectangle.NO_BORDER;
                headerTable.AddCell(cellPromoLeftHeader);

                var cellPromoRightHeader = GetPdfCell("   " + ReportPromo, TitleFont);
                cellPromoRightHeader.Phrase.Add(new Phrase(Environment.NewLine));
                cellPromoRightHeader.HorizontalAlignment = Element.ALIGN_LEFT;
                cellPromoRightHeader.Border = Rectangle.NO_BORDER;
                headerTable.AddCell(cellPromoRightHeader);
            }

            var cellEventLeftHeader = GetPdfCell(ReportDetails, TitleFont);
            cellEventLeftHeader.Phrase.Add(new Phrase(Environment.NewLine));
            cellEventLeftHeader.VerticalAlignment = Element.ALIGN_BOTTOM;
            cellEventLeftHeader.HorizontalAlignment = Element.ALIGN_LEFT;
            cellEventLeftHeader.Border = Rectangle.NO_BORDER;

            headerTable.AddCell(cellEventLeftHeader);

            var cellEventRightHeader = GetPdfCell(" ", TitleFont);
            cellEventRightHeader.HorizontalAlignment = Element.ALIGN_LEFT;
            cellEventRightHeader.Border = Rectangle.NO_BORDER;
            headerTable.AddCell(cellEventRightHeader);

            document.Add(headerTable);

        }

        #endregion

        #region Methods

        /// <summary>
        /// Print orders to PDF
        /// </summary>
        /// <param name="stream">Stream</param>
        /// <param name="orders">Orders</param>
        /// <param name="languageId">Language identifier; 0 to use a language used when placing an order</param>
        /// <param name="vendorId">Vendor identifier to limit products; 0 to print all products. If specified, then totals won't be printed</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task PrintOrdersToPdfAsync(Stream stream, IList<Order> orders, Language lang, Vendor vendor)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            if (orders == null)
                throw new ArgumentNullException(nameof(orders));

            int vendorId = 0;
            if (vendor != null)
                vendorId = vendor.Id;

            var pageSize = PageSize.A4;
            if (_pdfSettings.LetterPageSizeEnabled)
                pageSize = PageSize.Letter;

            var doc = new Document(pageSize);
            var pdfWriter = PdfWriter.GetInstance(doc, stream);

            doc.SetMargins(25, 25, 20, 40);

            doc.Open();

            //fonts
            var titleFont = GetFont();
            titleFont.SetStyle(Font.BOLD);
            titleFont.Color = BaseColor.Black;
            titleFont.Size = 16;

            var font = GetFont();

            var attributesFont = GetFont();
            attributesFont.SetStyle(Font.ITALIC);

            var ordCount = orders.Count;
            var ordNum = 0;

            foreach (var order in orders)
            {
                //language info
                lang ??= await _languageService.GetLanguageByIdAsync(order.CustomerLanguageId);

                //by default _pdfSettings contains settings for the current active store
                //and we need PdfSettings for the store which was used to place an order
                //so let's load it based on a store of the current order
                var pdfSettingsByStore = await _settingService.LoadSettingAsync<PdfSettings>(order.StoreId);

                //var lang = await _languageService.GetLanguageByIdAsync(languageId == 0 ? order.CustomerLanguageId : languageId);
                //if (lang == null || !lang.Published)
                //    lang = await _workContext.GetWorkingLanguageAsync();

                //header
                await PrintHeaderAsync(pdfSettingsByStore, lang, order, font, titleFont, doc);

                //addresses
                await PrintAddressesAsync(vendorId, lang, titleFont, order, font, doc);

                //products
                await PrintProductsAsync(vendorId, lang, titleFont, doc, order, font, attributesFont);

                //checkout attributes
                PrintCheckoutAttributes(vendorId, order, doc, lang, font);

                //totals
                await PrintTotalsAsync(vendorId, lang, order, font, titleFont, doc);

                //order notes
                await PrintOrderNotesAsync(pdfSettingsByStore, order, lang, titleFont, doc, font);

                await PrintInvoiceConditionsAsync(doc, lang, titleFont, font);

                //footer
                PrintFooter(pdfSettingsByStore, pdfWriter, pageSize, lang, font);

                ordNum++;
                if (ordNum < ordCount)
                    doc.NewPage();
            }

            doc.Close();
        }


        /// <summary>
        /// Print order notes
        /// </summary>
        /// <param name="pdfSettingsByStore">PDF settings</param>
        /// <param name="order">Order</param>
        /// <param name="lang">Language</param>
        /// <param name="titleFont">Title font</param>
        /// <param name="doc">Document</param>
        /// <param name="font">Font</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task PrintOrderNotesAsync(PdfSettings pdfSettingsByStore, Order order, Language lang, Font titleFont, Document doc, Font font)
        {
            if (!pdfSettingsByStore.RenderOrderNotes)
                return;

            var orderNotes = (await _orderService.GetOrderNotesByOrderIdAsync(order.Id, true))
                .OrderByDescending(on => on.CreatedOnUtc)
                .ToList();

            if (!orderNotes.Any())
                return;

            var notesHeader = new PdfPTable(1)
            {
                RunDirection = GetDirection(lang),
                WidthPercentage = 100f
            };

            var cellOrderNote = await GetPdfCellAsync("Plugins.Apollo.Manager.Pdf.OrderNotes", lang, titleFont);
            cellOrderNote.Border = Rectangle.NO_BORDER;
            notesHeader.AddCell(cellOrderNote);
            doc.Add(notesHeader);
            doc.Add(new Paragraph(" "));

            var notesTable = new PdfPTable(2)
            {
                RunDirection = GetDirection(lang),
                WidthPercentage = 100f
            };
            notesTable.SetWidths(lang.Rtl ? new[] { 70, 30 } : new[] { 30, 70 });

            //created on
            cellOrderNote = await GetPdfCellAsync("Plugins.Apollo.Manager.Pdf.OrderNotes.CreatedOn", lang, font);
            cellOrderNote.BackgroundColor = BaseColor.LightGray;
            cellOrderNote.HorizontalAlignment = Element.ALIGN_CENTER;
            notesTable.AddCell(cellOrderNote);

            //note
            cellOrderNote = await GetPdfCellAsync("Plugins.Apollo.Manager.Pdf.OrderNotes.Note", lang, font);
            cellOrderNote.BackgroundColor = BaseColor.LightGray;
            cellOrderNote.HorizontalAlignment = Element.ALIGN_CENTER;
            notesTable.AddCell(cellOrderNote);

            foreach (var orderNote in orderNotes)
            {
                cellOrderNote = GetPdfCell(await _dateTimeHelper.ConvertToUserTimeAsync(orderNote.CreatedOnUtc, DateTimeKind.Utc), font);
                cellOrderNote.HorizontalAlignment = Element.ALIGN_LEFT;
                notesTable.AddCell(cellOrderNote);

                cellOrderNote = GetPdfCell(_htmlFormatter.ConvertHtmlToPlainText(_orderService.FormatOrderNoteText(orderNote), true, true), font);
                cellOrderNote.HorizontalAlignment = Element.ALIGN_LEFT;
                notesTable.AddCell(cellOrderNote);

                //should we display a link to downloadable files here?
                //I think, no. Anyway, PDFs are printable documents and links (files) are useful here
            }

            doc.Add(notesTable);
        }


        /// <summary>
        /// Print totals
        /// </summary>
        /// <param name="vendorId">Vendor identifier</param>
        /// <param name="lang">Language</param>
        /// <param name="order">Order</param>
        /// <param name="font">Text font</param>
        /// <param name="titleFont">Title font</param>
        /// <param name="doc">PDF document</param>
        protected virtual async Task PrintTotalsAsync(int vendorId, Language lang, Order order, Font font, Font titleFont, Document doc)
        {
            //vendors cannot see totals
            if (vendorId != 0)
                return;

            //subtotal
            var totalsTable = new PdfPTable(1)
            {
                RunDirection = GetDirection(lang),
                WidthPercentage = 100f
            };
            totalsTable.DefaultCell.Border = Rectangle.NO_BORDER;

            var languageId = lang.Id;

            var orderSubtotalExclTaxInCustomerCurrency =
                _currencyService.ConvertCurrency(order.OrderSubtotalExclTax, order.CurrencyRate);
            var orderSubtotalExclTaxStr = await _priceFormatter.FormatPriceAsync(orderSubtotalExclTaxInCustomerCurrency, true,
                order.CustomerCurrencyCode, languageId, false);

            var pEx = GetPdfCell($"{await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Pdf.Sub-Total", languageId)} {orderSubtotalExclTaxStr}", font);
            pEx.HorizontalAlignment = Element.ALIGN_RIGHT;
            pEx.Border = Rectangle.NO_BORDER;
            totalsTable.AddCell(pEx);

            //discount (applied to order subtotal)
            if (order.OrderSubTotalDiscountExclTax > decimal.Zero)
            {
                //order subtotal
                if (order.CustomerTaxDisplayType == TaxDisplayType.IncludingTax &&
                    !_taxSettings.ForceTaxExclusionFromOrderSubtotal)
                {
                    //including tax

                    var orderSubTotalDiscountInclTaxInCustomerCurrency =
                        _currencyService.ConvertCurrency(order.OrderSubTotalDiscountInclTax, order.CurrencyRate);
                    var orderSubTotalDiscountInCustomerCurrencyStr = await _priceFormatter.FormatPriceAsync(
                        -orderSubTotalDiscountInclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, languageId, true);

                    var p = GetPdfCell($"{await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Pdf.Discount", languageId)} {orderSubTotalDiscountInCustomerCurrencyStr}", font);
                    p.HorizontalAlignment = Element.ALIGN_RIGHT;
                    p.Border = Rectangle.NO_BORDER;
                    totalsTable.AddCell(p);
                }
                else
                {
                    //excluding tax

                    var orderSubTotalDiscountExclTaxInCustomerCurrency =
                        _currencyService.ConvertCurrency(order.OrderSubTotalDiscountExclTax, order.CurrencyRate);
                    var orderSubTotalDiscountInCustomerCurrencyStr = await _priceFormatter.FormatPriceAsync(
                        -orderSubTotalDiscountExclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, languageId, false);

                    var p = GetPdfCell($"{await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Pdf.Discount", languageId)} {orderSubTotalDiscountInCustomerCurrencyStr}", font);
                    p.HorizontalAlignment = Element.ALIGN_RIGHT;
                    p.Border = Rectangle.NO_BORDER;
                    totalsTable.AddCell(p);
                }
            }

            //shipping
            if (order.ShippingStatus != ShippingStatus.ShippingNotRequired)
            {
                if (order.CustomerTaxDisplayType == TaxDisplayType.IncludingTax)
                {
                    //including tax
                    var orderShippingInclTaxInCustomerCurrency =
                        _currencyService.ConvertCurrency(order.OrderShippingInclTax, order.CurrencyRate);
                    var orderShippingInclTaxStr = await _priceFormatter.FormatShippingPriceAsync(
                        orderShippingInclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, languageId, true);

                    var p = GetPdfCell($"{await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Pdf.Shipping", languageId)} {orderShippingInclTaxStr}", font);
                    p.HorizontalAlignment = Element.ALIGN_RIGHT;
                    p.Border = Rectangle.NO_BORDER;
                    totalsTable.AddCell(p);
                }
                else
                {
                    //excluding tax
                    var orderShippingExclTaxInCustomerCurrency =
                        _currencyService.ConvertCurrency(order.OrderShippingExclTax, order.CurrencyRate);
                    var orderShippingExclTaxStr = await _priceFormatter.FormatShippingPriceAsync(
                        orderShippingExclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, languageId, false);

                    var p = GetPdfCell($"{await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Pdf.Shipping", languageId)} {orderShippingExclTaxStr}", font);
                    p.HorizontalAlignment = Element.ALIGN_RIGHT;
                    p.Border = Rectangle.NO_BORDER;
                    totalsTable.AddCell(p);
                }
            }

            //payment fee
            if (order.PaymentMethodAdditionalFeeExclTax > decimal.Zero)
            {
                if (order.CustomerTaxDisplayType == TaxDisplayType.IncludingTax)
                {
                    //including tax
                    var paymentMethodAdditionalFeeInclTaxInCustomerCurrency =
                        _currencyService.ConvertCurrency(order.PaymentMethodAdditionalFeeInclTax, order.CurrencyRate);
                    var paymentMethodAdditionalFeeInclTaxStr = await _priceFormatter.FormatPaymentMethodAdditionalFeeAsync(
                        paymentMethodAdditionalFeeInclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, languageId, true);

                    var p = GetPdfCell($"{await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Pdf.PaymentMethodAdditionalFee", languageId)} {paymentMethodAdditionalFeeInclTaxStr}", font);
                    p.HorizontalAlignment = Element.ALIGN_RIGHT;
                    p.Border = Rectangle.NO_BORDER;
                    totalsTable.AddCell(p);
                }
                else
                {
                    //excluding tax
                    var paymentMethodAdditionalFeeExclTaxInCustomerCurrency =
                        _currencyService.ConvertCurrency(order.PaymentMethodAdditionalFeeExclTax, order.CurrencyRate);
                    var paymentMethodAdditionalFeeExclTaxStr = await _priceFormatter.FormatPaymentMethodAdditionalFeeAsync(
                        paymentMethodAdditionalFeeExclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, languageId, false);

                    var p = GetPdfCell($"{await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Pdf.PaymentMethodAdditionalFee", languageId)} {paymentMethodAdditionalFeeExclTaxStr}", font);
                    p.HorizontalAlignment = Element.ALIGN_RIGHT;
                    p.Border = Rectangle.NO_BORDER;
                    totalsTable.AddCell(p);
                }
            }

            //tax
            var taxStr = string.Empty;
            var taxRates = new SortedDictionary<decimal, decimal>();
            bool displayTax;
            var displayTaxRates = true;
            if (_taxSettings.HideTaxInOrderSummary && order.CustomerTaxDisplayType == TaxDisplayType.IncludingTax)
            {
                displayTax = false;
            }
            else
            {
                if (order.OrderTax == 0 && _taxSettings.HideZeroTax)
                {
                    displayTax = false;
                    displayTaxRates = false;
                }
                else
                {
                    taxRates = _orderService.ParseTaxRates(order, order.TaxRates);

                    displayTaxRates = _taxSettings.DisplayTaxRates && taxRates.Any();
                    displayTax = !displayTaxRates;

                    var orderTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderTax, order.CurrencyRate);
                    taxStr = await _priceFormatter.FormatPriceAsync(orderTaxInCustomerCurrency, true, order.CustomerCurrencyCode,
                        false, languageId);
                }
            }

            if (displayTax)
            {
                var p = GetPdfCell($"{await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Pdf.Tax", languageId)} {taxStr}", font);
                p.HorizontalAlignment = Element.ALIGN_RIGHT;
                p.Border = Rectangle.NO_BORDER;
                totalsTable.AddCell(p);
            }

            if (displayTaxRates)
            {
                foreach (var item in taxRates)
                {
                    var taxRate = string.Format(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Pdf.TaxRate", languageId),
                        _priceFormatter.FormatTaxRate(item.Key));
                    var taxValue = await _priceFormatter.FormatPriceAsync(
                        _currencyService.ConvertCurrency(item.Value, order.CurrencyRate), true, order.CustomerCurrencyCode,
                        false, languageId);

                    var p = GetPdfCell($"{taxRate} {taxValue}", font);
                    p.HorizontalAlignment = Element.ALIGN_RIGHT;
                    p.Border = Rectangle.NO_BORDER;
                    totalsTable.AddCell(p);
                }
            }

            //discount (applied to order total)
            if (order.OrderDiscount > decimal.Zero)
            {
                var orderDiscountInCustomerCurrency =
                    _currencyService.ConvertCurrency(order.OrderDiscount, order.CurrencyRate);
                var orderDiscountInCustomerCurrencyStr = await _priceFormatter.FormatPriceAsync(-orderDiscountInCustomerCurrency,
                    true, order.CustomerCurrencyCode, false, languageId);

                var p = GetPdfCell($"{await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Pdf.Discount", languageId)} {orderDiscountInCustomerCurrencyStr}", font);
                p.HorizontalAlignment = Element.ALIGN_RIGHT;
                p.Border = Rectangle.NO_BORDER;
                totalsTable.AddCell(p);
            }

            //gift cards
            foreach (var gcuh in await _giftCardService.GetGiftCardUsageHistoryAsync(order))
            {
                var gcTitle = string.Format(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Pdf.GiftCardInfo", languageId),
                    (await _giftCardService.GetGiftCardByIdAsync(gcuh.GiftCardId))?.GiftCardCouponCode);
                var gcAmountStr = await _priceFormatter.FormatPriceAsync(
                    -_currencyService.ConvertCurrency(gcuh.UsedValue, order.CurrencyRate), true,
                    order.CustomerCurrencyCode, false, languageId);

                var p = GetPdfCell($"{gcTitle} {gcAmountStr}", font);
                p.HorizontalAlignment = Element.ALIGN_RIGHT;
                p.Border = Rectangle.NO_BORDER;
                totalsTable.AddCell(p);
            }

            //reward points
            if (order.RedeemedRewardPointsEntryId.HasValue &&
                await _rewardPointService.GetRewardPointsHistoryEntryByIdAsync(order.RedeemedRewardPointsEntryId.Value) is RewardPointsHistory redeemedRewardPointsEntry)
            {
                var rpTitle = string.Format(await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Pdf.RewardPoints", languageId),
                    -redeemedRewardPointsEntry.Points);
                var rpAmount = await _priceFormatter.FormatPriceAsync(
                    -_currencyService.ConvertCurrency(redeemedRewardPointsEntry.UsedAmount, order.CurrencyRate),
                    true, order.CustomerCurrencyCode, false, languageId);

                var p = GetPdfCell($"{rpTitle} {rpAmount}", font);
                p.HorizontalAlignment = Element.ALIGN_RIGHT;
                p.Border = Rectangle.NO_BORDER;
                totalsTable.AddCell(p);
            }

            //order total
            var orderTotalInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderTotal, order.CurrencyRate);
            var orderTotalStr = await _priceFormatter.FormatPriceAsync(orderTotalInCustomerCurrency, true, order.CustomerCurrencyCode, false, languageId);

            var pTotal = GetPdfCell($"{await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Pdf.OrderTotal", languageId)} {orderTotalStr}", titleFont);
            pTotal.HorizontalAlignment = Element.ALIGN_RIGHT;
            pTotal.Border = Rectangle.NO_BORDER;
            totalsTable.AddCell(pTotal);

            doc.Add(totalsTable);

        }

        /// <summary>
        /// Print billing info
        /// </summary>
        /// <param name="vendorId">Vendor identifier</param>
        /// <param name="lang">Language</param>
        /// <param name="titleFont">Title font</param>
        /// <param name="order">Order</param>
        /// <param name="font">Text font</param>
        /// <param name="addressTable">Address PDF table</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task PrintCompanyAdddess(Customer customer, Language lang, Font titleFont, Order order, Font font, PdfPCell addressCell)
        {
            //VAT number
            if (!string.IsNullOrEmpty(order.VatNumber))
                addressCell.Phrase.Add(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.VATNumber", lang, font, order.VatNumber));

            var companyAddress = (await _customerService.GetAddressesByCustomerIdAsync(customer.Id)).FirstOrDefault();
            if (companyAddress != null)
            {

                if (_addressSettings.CompanyEnabled && !string.IsNullOrEmpty(companyAddress.Company))
                {
                    addressCell.Phrase.Add(await GetParagraphAsync(companyAddress.Company, lang, font));
                    addressCell.Phrase.Add(new Phrase(Environment.NewLine));
                }

                if (_addressSettings.StreetAddressEnabled)
                {
                    addressCell.Phrase.Add(await GetParagraphAsync(companyAddress.Address1, lang, font));
                    addressCell.Phrase.Add(new Phrase(Environment.NewLine));
                }

                if (_addressSettings.StreetAddress2Enabled && !string.IsNullOrEmpty(companyAddress.Address2))
                {
                    addressCell.Phrase.Add(await GetParagraphAsync(companyAddress.Address2, lang, font));
                    addressCell.Phrase.Add(new Phrase(Environment.NewLine));
                }
                if (_addressSettings.CityEnabled || _addressSettings.StateProvinceEnabled ||
                    _addressSettings.CountyEnabled || _addressSettings.ZipPostalCodeEnabled)
                {
                    var addressLine = $"{companyAddress.City}, " +
                        $"{(!string.IsNullOrEmpty(companyAddress.County) ? $"{companyAddress.County}, " : string.Empty)}" +
                        $"{(await _stateProvinceService.GetStateProvinceByAddressAsync(companyAddress) is StateProvince stateProvince ? await _localizationService.GetLocalizedAsync(stateProvince, x => x.Name, lang.Id) : string.Empty)} " +
                        $"{companyAddress.ZipPostalCode}";
                    addressCell.Phrase.Add(new Paragraph(addressLine, font));
                    addressCell.Phrase.Add(new Phrase(Environment.NewLine));
                }

                if (_addressSettings.CountryEnabled && await _countryService.GetCountryByAddressAsync(companyAddress) is Country country)
                {
                    addressCell.Phrase.Add(new Paragraph(await _localizationService.GetLocalizedAsync(country, x => x.Name, lang.Id), font));
                    addressCell.Phrase.Add(new Phrase(Environment.NewLine));
                }
                if (_addressSettings.PhoneEnabled)
                {
                    addressCell.Phrase.Add(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.Phone", lang, font, companyAddress.PhoneNumber));
                    addressCell.Phrase.Add(new Phrase(Environment.NewLine));
                }
                if (_addressSettings.FaxEnabled && !string.IsNullOrEmpty(companyAddress.FaxNumber))
                {
                    addressCell.Phrase.Add(await GetParagraphAsync("Plugins.Apollo.Manager.Pdf.Fax", lang, font, companyAddress.FaxNumber));
                    addressCell.Phrase.Add(new Phrase(Environment.NewLine));
                }
            }
        }

        protected virtual async Task PrintInvoiceConditionsAsync(Document doc, Language lang, Font titleFont, Font bodyFont)
        {

            var conditionsHeader = new PdfPTable(1)
            {
                RunDirection = GetDirection(lang),
                WidthPercentage = 100f
            };

            var allTopcis = await _topicService.GetAllTopicsAsync((await _storeContext.GetCurrentStoreAsync()).Id, true);
            var ticketConditions = allTopcis.Where(x => x.SystemName != null && x.SystemName.Equals("InvoiceConditions")).FirstOrDefault();
            if (ticketConditions != null)
            {
                var cellTopics = GetPdfCell(ticketConditions.Title, titleFont); // No language translation
                cellTopics.Border = Rectangle.NO_BORDER;
                conditionsHeader.AddCell(cellTopics);
                doc.Add(cellTopics);
                doc.Add(new Paragraph(" "));

                string conditions = ticketConditions.Body.Replace("<p>", "");
                conditions = conditions.Replace("</p>", "");

                cellTopics = GetPdfCell(_htmlFormatter.ConvertHtmlToPlainText(conditions, true, true), bodyFont);
                cellTopics.Border = Rectangle.NO_BORDER;
                conditionsHeader.AddCell(cellTopics);
                doc.Add(conditionsHeader);
                doc.Add(new Paragraph(" "));
            }
        }

        public async Task PrintAccountsToPdf(Stream stream, IList<Account> accounts, DateTime? reportDate = null)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            if (accounts == null)
                throw new ArgumentNullException(nameof(accounts));

            var store = await _storeContext.GetCurrentStoreAsync();

            ReportTypeName = "AccountReport";

            //fonts
            TitleFont = GetFont();
            TitleFont.SetStyle(Font.BOLD);
            TitleFont.Color = BaseColor.Black;
            LargeTitleFont = GetFont();
            LargeTitleFont.SetStyle(Font.BOLD);
            LargeTitleFont.Color = BaseColor.Black;

            Font = GetFont();
            AttributesFont = GetFont();
            AttributesFont.SetStyle(Font.ITALIC);

            var fontBold = GetFont();
            fontBold.SetStyle(Font.BOLD);
            fontBold.Color = BaseColor.Black;

            int languageId = _orderSettings.GeneratePdfInvoiceInCustomerLanguage ? 0 : (await _workContext.GetWorkingLanguageAsync()).Id;
            var lang = await _languageService.GetLanguageByIdAsync(languageId == 0 ? 1 : languageId);

            if (lang == null || !lang.Published)
                lang = await _workContext.GetWorkingLanguageAsync();

            FooterDetails = "Address";
            if (store != null)
                FooterDetails = store.Name + " - ";

            var pageSize = PageSize.A4;
            if (_pdfSettings.LetterPageSizeEnabled)
                pageSize = PageSize.Letter;

            pageSize = pageSize.Rotate();

            if (_apolloManagerSettings.ReportType == "1")
            {
                FooterDetails += await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.PdfReport.Address", lang.Id);
            }
            else if (_apolloManagerSettings.ReportType == "2")
            {
                var formatText = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.PdfReport.ReportDate", lang.Id);
                FooterDetails = string.Format(formatText, await _apolloManagerService.GetLocalisedDateTimeAsync(DateTime.UtcNow, lang));
            }
            else
            {
                throw new ArgumentNullException("Invalid Report Type - Check Setting apolloManagerSettings.ReportType");
            }

            Document = new Document(pageSize);
            var pdfWriter = PdfWriter.GetInstance(Document, stream);

            Document.SetMargins(25, 25, 20, 40);

            Document.Open();

            pdfWriter.PageEvent = new PageHeaderFooter();

            var localReportDate = DateTime.UtcNow;
            if (reportDate.HasValue)
                localReportDate = reportDate.Value;

            await PrintAccountReportHeaderAsync("Plugins.Apollo.Manager.Account.Report", _pdfSettings, lang, localReportDate);
            await PrintAccountFormatedHeader(Document);

            foreach (var account in accounts)
            {
                var transactions = _accountService.GetAllAccountTransactionsAsync(account.Id);

                var headerTable = new PdfPTable(1)
                {
                    RunDirection = GetDirection(lang),
                    WidthPercentage = 100f
                };

                var count = 1;
                var widths = new Dictionary<int, int[]>
                {
                    { count, new[] { 8 } }
                };

                headerTable.DefaultCell.Border = Rectangle.NO_BORDER;
                headerTable.WidthPercentage = 100f;

                var details = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Account.Details", lang.Id);
                var cellItem = GetPdfCell(details, TitleFont);
                cellItem.VerticalAlignment = Element.ALIGN_MIDDLE;
                cellItem.HorizontalAlignment = Element.ALIGN_LEFT;
                cellItem.BackgroundColor = BaseColor.LightGray;
                cellItem.Phrase.Add(new Phrase(Environment.NewLine));
                headerTable.AddCell(cellItem);
                Document.Add(headerTable);

                count = 2;
                var detailsTable = new PdfPTable(count)
                {
                    RunDirection = GetDirection(lang),
                    WidthPercentage = 100f
                };

                widths = new Dictionary<int, int[]>
                {
                    { count, new[] { 8, 8 } }
                };

                var paragraph = await GetSentanceString("Plugins.Apollo.Manager.Fields.AccountNumber",
                    account.Name + " (" + account.AccountNumber + ")", lang);
                detailsTable.AddCell(paragraph);

                paragraph = await GetSentanceString("Plugins.Apollo.Manager.Account.ReconciliationDate",
                    await _apolloManagerService.GetLocalisedDateTimeAsync(DateTime.UtcNow, lang), lang);
                detailsTable.AddCell(paragraph);

                paragraph = await GetSentanceString("Plugins.Apollo.Manager.Fields.OpeningBalance",
                    await _priceFormatter.FormatPriceAsync(account.OpeningBalance, true, false), lang);
                detailsTable.AddCell(paragraph);

                if (account.Limit > 0)
                {
                    paragraph = await GetSentanceString("Plugins.Apollo.Manager.Fields.CreditLimit",
                        await _priceFormatter.FormatPriceAsync(account.Limit, true, false), lang);
                    detailsTable.AddCell(paragraph);
                }
                else
                {
                    cellItem = GetPdfCell(string.Empty, Font);
                    cellItem.Border = Rectangle.NO_BORDER;
                    cellItem.Phrase.Add(new Phrase(Environment.NewLine));
                    detailsTable.AddCell(cellItem);
                }

                cellItem = GetPdfCell(string.Empty, Font);
                cellItem.Border = Rectangle.NO_BORDER;
                cellItem.Phrase.Add(new Phrase(Environment.NewLine));
                detailsTable.AddCell(cellItem);

                cellItem = GetPdfCell(string.Empty, Font);
                cellItem.Border = Rectangle.NO_BORDER;
                cellItem.Phrase.Add(new Phrase(Environment.NewLine));
                detailsTable.AddCell(cellItem);

                Document.Add(detailsTable);

                count = 9;
                var printTable = new PdfPTable(count)
                {
                    RunDirection = GetDirection(lang),
                    WidthPercentage = 100f
                };

                widths = new Dictionary<int, int[]>
                {
                    { count, new[] { 8, 10, 5, 15, 5, 5, 5, 5, 5} }
                };

                printTable.SetWidths(lang.Rtl ? widths[count].Reverse().ToArray() : widths[count]);

                //Transaction date  
                cellItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Fields.TransactionDate", lang, fontBold);
                cellItem.BackgroundColor = BaseColor.LightGray;
                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                printTable.AddCell(cellItem);

                //Customer
                cellItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Company.Info", lang, fontBold);
                cellItem.BackgroundColor = BaseColor.LightGray;
                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                printTable.AddCell(cellItem);

                //Transaction type
                cellItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Fields.TransactionTypeId", lang, fontBold);
                cellItem.BackgroundColor = BaseColor.LightGray;
                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                printTable.AddCell(cellItem);

                //Description
                cellItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Fields.Description", lang, fontBold);
                cellItem.BackgroundColor = BaseColor.LightGray;
                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                printTable.AddCell(cellItem);

                //Order Id
                cellItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Fields.OrderId", lang, fontBold);
                cellItem.BackgroundColor = BaseColor.LightGray;
                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                printTable.AddCell(cellItem);

                //Payment Id
                cellItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Fields.PaymentId", lang, fontBold);
                cellItem.BackgroundColor = BaseColor.LightGray;
                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                printTable.AddCell(cellItem);

                // Credit
                cellItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Transaction.Credit", lang, fontBold);
                cellItem.BackgroundColor = BaseColor.LightGray;
                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                printTable.AddCell(cellItem);

                // Debit
                cellItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Transaction.Debit", lang, fontBold);
                cellItem.BackgroundColor = BaseColor.LightGray;
                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                printTable.AddCell(cellItem);

                // Balance
                cellItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Transaction.Balance", lang, fontBold);
                cellItem.BackgroundColor = BaseColor.LightGray;
                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                printTable.AddCell(cellItem);

                decimal balance = account.OpeningBalance;
                decimal sumCredit = decimal.Zero;
                decimal sumDebit = decimal.Zero;

                foreach (var transaction in transactions)
                {
                    //Date
                    var dateUtc = await _dateTimeHelper.ConvertToUserTimeAsync(transaction.Date, DateTimeKind.Utc);
                    var date = await _apolloManagerService.GetLocalisedDateTimeAsync(dateUtc, lang);
                    cellItem = GetPdfCell(date, Font);
                    cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                    printTable.AddCell(cellItem);

                    string customerName = string.Empty;
                    var order = await _orderService.GetOrderByIdAsync(transaction.OrderId);
                    if (order != null)
                    {
                        var pdfSettingsByStore = await _settingService.LoadSettingAsync<PdfSettings>(order.StoreId);

                        // Customer
                        customerName = await _apolloManagerService.GetOrderCustomerFullNameAsync(order);
                    }

                    cellItem = GetPdfCell(customerName, Font);
                    cellItem.HorizontalAlignment = Element.ALIGN_LEFT;
                    printTable.AddCell(cellItem);

                    // Transaction type                
                    var paymentStatus = await _localizationService.GetLocalizedEnumAsync(transaction.TransactionType);
                    cellItem = GetPdfCell(paymentStatus, Font);
                    cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                    printTable.AddCell(cellItem);

                    // Description             
                    cellItem = GetPdfCell(transaction.Description, Font);
                    cellItem.HorizontalAlignment = Element.ALIGN_LEFT;
                    printTable.AddCell(cellItem);

                    // OrderId             
                    cellItem = GetPdfCell(transaction.OrderId, Font);
                    cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                    printTable.AddCell(cellItem);

                    // PaymentId             
                    cellItem = GetPdfCell(transaction.PaymentId, Font);
                    cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                    printTable.AddCell(cellItem);

                    // Amount                
                    var amount = await _priceFormatter.FormatPriceAsync(transaction.Amount, true, false);
                    if (transaction.Amount > 0)
                    {
                        cellItem = GetPdfCell(amount, Font);
                        printTable.AddCell(cellItem);
                        cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                        cellItem = GetPdfCell(string.Empty, Font);
                        printTable.AddCell(cellItem);
                        sumCredit += transaction.Amount;
                    }
                    else
                    {
                        cellItem = GetPdfCell(string.Empty, Font);
                        printTable.AddCell(cellItem);
                        cellItem = GetPdfCell(amount, Font);
                        printTable.AddCell(cellItem);
                        cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                        sumDebit += transaction.Amount;
                    }

                    // Balance 
                    balance += transaction.Amount;
                    amount = await _priceFormatter.FormatPriceAsync(balance, true, false);
                    cellItem = GetPdfCell(amount, Font);
                    cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                    printTable.AddCell(cellItem);
                }

                Document.Add(printTable);
            }

            Document.Close();
        }

        public async Task PrintCompanyAccountToPdf(Stream stream, IList<Customer> customers, DateTime? reportDate = null)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            if (customers == null)
                throw new ArgumentNullException(nameof(customers));

            var store = await _storeContext.GetCurrentStoreAsync();

            ReportTypeName = "AccountReport";

            //fonts
            TitleFont = GetFont();
            TitleFont.SetStyle(Font.BOLD);
            TitleFont.Color = BaseColor.Black;
            LargeTitleFont = GetFont();
            LargeTitleFont.SetStyle(Font.BOLD);
            LargeTitleFont.Color = BaseColor.Black;

            Font = GetFont();
            AttributesFont = GetFont();
            AttributesFont.SetStyle(Font.ITALIC);

            var fontBold = GetFont();
            fontBold.SetStyle(Font.BOLD);
            fontBold.Color = BaseColor.Black;

            int languageId = _orderSettings.GeneratePdfInvoiceInCustomerLanguage ? 0 : (await _workContext.GetWorkingLanguageAsync()).Id;
            var lang = await _languageService.GetLanguageByIdAsync(languageId == 0 ? 1 : languageId);

            if (lang == null || !lang.Published)
                lang = await _workContext.GetWorkingLanguageAsync();

            FooterDetails = "Address";
            if (store != null)
                FooterDetails = store.Name + " - ";

            var pageSize = PageSize.A4;
            if (_pdfSettings.LetterPageSizeEnabled)
                pageSize = PageSize.Letter;

            if (_apolloManagerSettings.ReportType == "1")
            {
                FooterDetails += await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.PdfReport.Address", lang.Id);
            }
            else if (_apolloManagerSettings.ReportType == "2")
            {
                var formatText = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.PdfReport.ReportDate", lang.Id);
                FooterDetails = string.Format(formatText, await _apolloManagerService.GetLocalisedDateTimeAsync(DateTime.UtcNow, lang));
            }
            else
            {
                throw new ArgumentNullException("Invalid Report Type - Check Setting apolloManagerSettings.ReportType");
            }

            Document = new Document(pageSize);
            var pdfWriter = PdfWriter.GetInstance(Document, stream);

            Document.SetMargins(25, 25, 20, 40);

            Document.Open();

            pdfWriter.PageEvent = new PageHeaderFooter();

            var accountService = EngineContext.Current.Resolve<IAccountService>();

            foreach (var customer in customers)
            {
                var salesAccount = await accountService.GetDefaultSalesAccountAsync();
                var creditAccount = await accountService.GetDefaultCreditAccountAsync(customer.Id, false, false);
                var companyCreditAccount = await accountService.GetDefaultCreditAccountAsync(customer.Id, false);

                var orderTransactionList = new List<OrderTransaction>();

                var orders = await _orderService.SearchOrdersAsync(customerId: customer.Id);
                foreach (var o in orders)
                {
                    var orderTransaction = new OrderTransaction();

                    var transactions = accountService.GetAllOrderTransactions(o.Id);
                    if (transactions != null && transactions.Count() > 0)
                    {
                        orderTransaction.Order = o;
                        orderTransaction.TransactionList.AddRange(transactions);
                        orderTransactionList.Add(orderTransaction);
                    }
                }

                var localReportDate = DateTime.UtcNow;
                if (reportDate.HasValue)
                    localReportDate = reportDate.Value;

                await PrintAccountReportHeaderAsync("Plugins.Apollo.Manager.Company.Report", _pdfSettings, lang, localReportDate);
                await PrintAccountFormatedHeader(Document);

                var headerTable = new PdfPTable(1)
                {
                    RunDirection = GetDirection(lang),
                    WidthPercentage = 100f
                };

                var count = 1;
                var widths = new Dictionary<int, int[]>
                {
                    { count, new[] { 8 } }
                };

                headerTable.DefaultCell.Border = Rectangle.NO_BORDER;
                headerTable.WidthPercentage = 100f;

                var details = await _localizationService.GetResourceAsync("Plugins.Apollo.Manager.Company.Info", lang.Id);
                var cellItem = GetPdfCell(details, TitleFont);
                cellItem.VerticalAlignment = Element.ALIGN_MIDDLE;
                cellItem.HorizontalAlignment = Element.ALIGN_LEFT;
                cellItem.BackgroundColor = BaseColor.LightGray;
                cellItem.Phrase.Add(new Phrase(Environment.NewLine));
                headerTable.AddCell(cellItem);
                Document.Add(headerTable);

                count = 2;
                var detailsTable = new PdfPTable(count)
                {
                    RunDirection = GetDirection(lang),
                    WidthPercentage = 100f
                };

                widths = new Dictionary<int, int[]>
                {
                    { count, new[] { 8, 8 } }
                };

                var paragraph = await GetSentanceString("Plugins.Apollo.Manager.CompanyName",
                    await _apolloManagerService.GetCompanyNameForCustomerAsync(customer), lang);
                detailsTable.AddCell(paragraph);

                if (creditAccount != null)
                {
                    paragraph = await GetSentanceString("Plugins.Apollo.Manager.Fields.AccountNumber",
                        creditAccount.Name + " (" + creditAccount.AccountNumber + ")", lang);
                    detailsTable.AddCell(paragraph);
                }
                else
                {
                    cellItem = GetPdfCell(string.Empty, Font);
                    cellItem.Border = Rectangle.NO_BORDER;
                    cellItem.Phrase.Add(new Phrase(Environment.NewLine));
                    detailsTable.AddCell(cellItem);
                }

                paragraph = await GetSentanceString("Plugins.Apollo.Manager.Company.Contact",
                    await _apolloManagerService.GetCompanyContactCustomerAsync(customer), lang);
                detailsTable.AddCell(paragraph);

                if (creditAccount != null)
                {
                    paragraph = await GetSentanceString("Plugins.Apollo.Manager.Fields.OpeningBalance",
                        await _priceFormatter.FormatPriceAsync(creditAccount.OpeningBalance, true, false), lang);
                    detailsTable.AddCell(paragraph);
                }
                else
                {
                    cellItem = GetPdfCell(string.Empty, Font);
                    cellItem.Border = Rectangle.NO_BORDER;
                    cellItem.Phrase.Add(new Phrase(Environment.NewLine));
                    detailsTable.AddCell(cellItem);
                }

                //Terms
                (string paymentTerms, int paymentDays) = await accountService.GetPaymentTermsForCustomer(customer);
                paragraph = await GetSentanceString("Plugins.Apollo.Manager.PaymentTerms", paymentTerms, lang);
                detailsTable.AddCell(paragraph);

                if (creditAccount != null && creditAccount.Limit > 0)
                {
                    paragraph = await GetSentanceString("Plugins.Apollo.Manager.Fields.CreditLimit",
                            await _priceFormatter.FormatPriceAsync(creditAccount.Limit, true, false), lang);
                    detailsTable.AddCell(paragraph);
                }
                else
                {
                    cellItem = GetPdfCell(string.Empty, Font);
                    cellItem.Border = Rectangle.NO_BORDER;
                    cellItem.Phrase.Add(new Phrase(Environment.NewLine));
                    detailsTable.AddCell(cellItem);
                }

                cellItem = GetPdfCell(string.Empty, Font);
                cellItem.Border = Rectangle.NO_BORDER;
                cellItem.Phrase.Add(new Phrase(Environment.NewLine));
                detailsTable.AddCell(cellItem);

                cellItem = GetPdfCell(string.Empty, Font);
                cellItem.Border = Rectangle.NO_BORDER;
                cellItem.Phrase.Add(new Phrase(Environment.NewLine));
                detailsTable.AddCell(cellItem);

                Document.Add(detailsTable);

                count = 6;
                var printTable = new PdfPTable(count)
                {
                    RunDirection = GetDirection(lang),
                    WidthPercentage = 100f
                };

                widths = new Dictionary<int, int[]>
                {
                    { count, new[] { 7, 6, 12, 4, 4, 4} }
                };

                printTable.SetWidths(lang.Rtl ? widths[count].Reverse().ToArray() : widths[count]);

                //Transaction date  
                cellItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Fields.TransactionDate", lang, fontBold);
                cellItem.BackgroundColor = BaseColor.LightGray;
                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                printTable.AddCell(cellItem);

                //Order Id
                cellItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Fields.OrderId", lang, fontBold);
                cellItem.BackgroundColor = BaseColor.LightGray;
                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                printTable.AddCell(cellItem);

                //Description
                cellItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Fields.Description", lang, fontBold);
                cellItem.BackgroundColor = BaseColor.LightGray;
                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                printTable.AddCell(cellItem);

                // Credit
                cellItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Transaction.Credit", lang, fontBold);
                cellItem.BackgroundColor = BaseColor.LightGray;
                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                printTable.AddCell(cellItem);

                // Debit
                cellItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Transaction.Debit", lang, fontBold);
                cellItem.BackgroundColor = BaseColor.LightGray;
                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                printTable.AddCell(cellItem);

                // Balance
                cellItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Transaction.Balance", lang, fontBold);
                cellItem.BackgroundColor = BaseColor.LightGray;
                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                printTable.AddCell(cellItem);

                decimal balance = decimal.Zero;
                if (creditAccount != null)
                    balance = creditAccount.OpeningBalance;

                decimal sumCredit = decimal.Zero;
                decimal sumDebit = decimal.Zero;

                foreach (var orderTransaction in orderTransactionList)
                {
                    bool first = true;

                    foreach (var otlt in orderTransaction.TransactionList)
                    {
                        if (otlt.AccountId == creditAccount.Id || 
                            otlt.AccountId == salesAccount.Id ||
                            otlt.AccountId == companyCreditAccount.Id)
                        {
                            // Date
                            var date = await _apolloManagerService.GetLocalisedDateTimeAsync(otlt.Date, lang);
                            cellItem = GetPdfCell(date, Font);
                            cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                            printTable.AddCell(cellItem);

                            if (first)
                            {
                                // OrderId             
                                cellItem = GetPdfCell(orderTransaction.Order.Id, Font);
                                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                                printTable.AddCell(cellItem);
                                first = false;
                            }
                            else
                            {
                                // Blank OrderId             
                                cellItem = GetPdfCell(" ", Font);
                                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                                printTable.AddCell(cellItem);
                            }

                            // Description               
                            cellItem = GetPdfCell(otlt.Description, Font);
                            cellItem.HorizontalAlignment = Element.ALIGN_LEFT;
                            printTable.AddCell(cellItem);

                            // Amount                
                            var amount = await _priceFormatter.FormatPriceAsync(otlt.Amount, true, false);
                            if (otlt.Amount > 0)
                            {
                                cellItem = GetPdfCell(amount, Font);
                                cellItem.HorizontalAlignment = Element.ALIGN_LEFT;
                                printTable.AddCell(cellItem);

                                cellItem = GetPdfCell(string.Empty, Font);
                                printTable.AddCell(cellItem);
                                sumCredit += otlt.Amount;
                            }
                            else
                            {
                                cellItem = GetPdfCell(string.Empty, Font);
                                printTable.AddCell(cellItem);

                                cellItem = GetPdfCell(amount, Font);
                                cellItem.HorizontalAlignment = Element.ALIGN_LEFT;
                                printTable.AddCell(cellItem);
                                sumDebit += otlt.Amount;
                            }

                            // Balance 
                            balance += otlt.Amount;
                            amount = await _priceFormatter.FormatPriceAsync(balance, true, false);
                            cellItem = GetPdfCell(amount, Font);
                            cellItem.HorizontalAlignment = Element.ALIGN_LEFT;
                            printTable.AddCell(cellItem);
                        }
                    }
                }

                // Date
                var dateTotal = await _apolloManagerService.GetLocalisedDateTimeAsync(DateTime.UtcNow, lang);
                cellItem = GetPdfCell(dateTotal, fontBold);
                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                printTable.AddCell(cellItem);

                // Blank OrderId             
                cellItem = GetPdfCell(" ", fontBold);
                cellItem.HorizontalAlignment = Element.ALIGN_CENTER;
                printTable.AddCell(cellItem);

                // Description               
                cellItem = await GetPdfCellAsync("Plugins.Apollo.Manager.Transaction.Balance.Outstanding", lang, fontBold);
                cellItem.HorizontalAlignment = Element.ALIGN_LEFT;
                printTable.AddCell(cellItem);

                //Sum Credit
                var amountTotal = await _priceFormatter.FormatPriceAsync(sumCredit, true, false);
                cellItem = GetPdfCell(amountTotal, fontBold);
                cellItem.HorizontalAlignment = Element.ALIGN_LEFT;
                printTable.AddCell(cellItem);

                //Sum Debit
                amountTotal = await _priceFormatter.FormatPriceAsync(sumDebit, true, false);
                cellItem = GetPdfCell(amountTotal, fontBold);
                cellItem.HorizontalAlignment = Element.ALIGN_LEFT;
                printTable.AddCell(cellItem);

                // Balance 
                balance = sumCredit + sumDebit;
                amountTotal = await _priceFormatter.FormatPriceAsync(balance, true, false);
                cellItem = GetPdfCell(amountTotal, fontBold);
                cellItem.HorizontalAlignment = Element.ALIGN_LEFT;
                printTable.AddCell(cellItem);

                Document.Add(printTable);
            }

            Document.Close();
        }

        #endregion

    }
}
