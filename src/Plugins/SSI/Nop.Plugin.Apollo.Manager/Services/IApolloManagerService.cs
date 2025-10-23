using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Localization;
using Nop.Core.Domain.Logging;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Vendors;
using Nop.Web.Models.ShoppingCart;

using Nop.Plugin.Apollo.Manager.Domain;
using Nop.Plugin.Apollo.Manager.Models;
using Nop.Plugin.Apollo.Manager.Settings;
using System.Globalization;
using Nop.Plugin.Apollo.Manager.Domain.Orders;

namespace Nop.Plugin.Apollo.Manager.Services
{
    public partial interface IApolloManagerService
    {

        #region Custom properties

        #endregion

        #region Utilities

        /// <summary>
        /// Gets a value indicating whether customer has a role
        /// </summary>
        /// <param name="customer">Customer</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the result
        /// </returns>
        /// 
        public Task<bool> IsOperatorAsync();

        public Task<bool> IsManagerAsync();

        public Task<bool> IsSupervisorAsync();

        public Task<bool> IsStoreTheme(string theme, string defaultValue = "DefaultClean");

        public Task<string> GetStoreTheme(string defaultValue = "DefaultClean");

        public Task<string> GetSupportedStoreTheme(string defaultValue = "DefaultClean");

        /// <summary>
        /// Get full name
        /// </summary>
        /// <param name="order">Order</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the customer full name
        /// </returns>
        public Task<string> GetOrderCustomerFullNameAsync(Order order, int orderId = 0, bool addEmail = false);

        /// Prepare default item
        /// </summary>
        /// <param name="items">Available items</param>
        /// <param name="withSpecialDefaultItem">Whether to insert the first special item for the default value</param>
        /// <param name="defaultItemText">Default item text; pass null to use "All" text</param>
        /// <returns>A task that represents the asynchronous operation</returns> 
        public Task PrepareDefaultItemAsync(IList<SelectListItem> items, bool withSpecialDefaultItem, string defaultItemText = null);

        /// Get localised date format
        /// </summary>
        /// <returns>A task that represents the string format</returns> 
        public Task<string> GetLocalisedDisplayTimeFormatAsync();

        public Task<string> GetLocalisedDisplayShortDateFormatAsync();

        public Task<string> GetLocalisedDisplayLongDateFormatAsync();

        public Task<string> GetLocalisedDateTimeAsync(DateTime datetime, Language lang = null, bool full = false);

        #endregion

        #region Methods

        public Task<bool> AuthorizeAsync(SystemHelper.AccessMode requestedAccess, string publicKey = "", string privateKey = "");

        /// <summary>
        /// Get custom order status
        /// </summary>
        /// <param name="order">Order</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public Task<string> GetCustomOrderStatusAsync(int status);

        /// <summary>
        /// Checks order status
        /// </summary>
        /// <param name="order">Order</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public Task CheckOrderStatusAsync(Order order, bool direction);

        /// <summary>
        /// Sets an order status
        /// </summary>
        /// <param name="order">Order</param>
        /// <param name="os">New order status</param>
        /// <param name="notifyCustomer">True to notify customer</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public Task SetOrderStatusAsync(Order order, CustomOrderStatus os, bool notifyCustomer);

        /// <summary>
        /// Add order note
        /// </summary>
        /// <param name="order">Order</param>
        /// <param name="note">Note text</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public Task AddOrderNoteAsync(Order order, string note);

        /// <summary>
        /// Gets built-in system record used for system tasks
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains a customer object
        /// </returns>
        public Task<Customer> GetOrCreateSystemManagerAsync(string email = null, string companyName = null, int storeId = 0);

        /// <summary>
        /// Get Company Name for Customer
        /// </summary>
        /// <returns>A string that represents the company name</returns> 
        public Task<string> GetCompanyNameForCustomerAsync(Customer customer);

        /// <summary>
        /// Get Company Name for Customer
        /// </summary>
        /// <returns>A string that represents the company name</returns> 
        public Task<string> GetCompanyNameForCustomerAsync(int customerId);

        /// <summary>
        /// Get Company Name for Employee
        /// </summary>
        /// <returns>A string that represents the company contact name</returns> 
        public Task<string> GetCompanyContactCustomerAsync(Customer customer);


        /// <summary>
        /// Get CustomerRole Name for Customer
        /// </summary>
        /// <returns>A string that represents the customer role</returns> 
        public Task<string> GetCustomerRoleNameForCustomerAsync(int customerRoleId);

        #endregion

    }
}
