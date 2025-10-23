using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Localization;
using Nop.Core.Domain.Orders;

using iTextSharp.text;
using Nop.Plugin.Apollo.Manager.Domain.Accounts;
using Nop.Core.Domain.Vendors;

namespace Nop.Plugin.Apollo.Manager.Services
{
    public interface IApolloManagerPdfService
    {

        /// <summary>
        /// Print an order to PDF
        /// </summary>
        /// <param name="order">Order</param>
        /// <param name="languageId">Language identifier; 0 to use a language used when placing an order</param>
        /// <param name="vendorId">Vendor identifier to limit products; 0 to print all products. If specified, then totals won't be printed</param>
        /// <returns>A path of generated file</returns>
        public Task PrintOrdersToPdfAsync(Stream stream, IList<Order> orders, Language language, Vendor vendor);

        /// <summary>
        /// Print formated header for Account
        /// </summary>
        /// <param name="document">Document</param>
        /// <returns>A path of generated file</returns>
        public Task PrintAccountFormatedHeader(Document document);

        /// <summary>
        /// Print an account to PDF
        /// </summary>
        /// <param name="order">Order</param>
        /// <param name="languageId">Language identifier; 0 to use a language used when placing an order</param>
        /// <param name="vendorId">Vendor identifier to limit products; 0 to print all products. If specified, then totals won't be printed</param>
        /// <returns>A path of generated file</returns>
        public Task PrintAccountsToPdf(Stream stream, IList<Account> accounts, DateTime? reportDate = null);

        public Task PrintCompanyAccountToPdf(Stream stream, IList<Customer> customers, DateTime? reportDate = null);


    }
}