using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;

using Nop.Plugin.Apollo.Manager.Domain.Accounts;
using Nop.Plugin.Apollo.Manager.Models.Accounts;

namespace Nop.Plugin.Apollo.Manager.Services
{
    /// <summary>
    /// Shipping service interface
    /// </summary>
    public partial interface IAccountService
    {

        #region Utilities

        /// <summary>
        /// Approve an Order
        /// </summary>
        /// <param name="orderId">Order identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns>
        public Task ApproveOrder(int orderId);

        /// <summary>
        /// UnApprove an Order
        /// </summary>
        /// <param name="orderId">Order identifier</param>
        /// <param name="amount">The account value</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns>
        public Task UnApproveOrder(int orderId);

        /// <summary>
        /// Check if order is approved
        /// </summary>
        /// <param name="orderId">Order identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if order is approved
        /// </returns>
        public bool IsOrderApproved(int orderId);

        /// <summary>
        /// Gate the date if Approved
        /// </summary>
        /// <param name="orderId">Order identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the date if order is approved otherwise returns null
        /// </returns>
        public DateTime? GetDateApproved(int orderId);

        /// <summary>
        /// Gate the date if Approved
        /// </summary>
        /// <param name="orderId">Order identifier</param>
        /// <param name="customer">Customer</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the date if order is approved otherwise null
        /// </returns>
        public Task<DateTime?> GetInvoiceDueDate(int orderId, Customer customer);

        /// <summary>
        /// Get the next available credit Id
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the order totals model
        /// </returns>
        public Task<int> GetCreditId();

        /// <summary>
        /// Get the company payment terms
        /// </summary>
        /// <param name="customer">Customer</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the payment terms name and days
        /// </returns>
        public Task<(string PaymentTerms, int PaymentDays)> GetPaymentTermsForCustomer(Customer customer);

        #endregion

        #region Methods

        #region Accounts

        /// <summary>
        /// Gets a account
        /// </summary>
        /// <param name="accountId">The account identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
    public Task<Account> GetAccountByIdAsync(int accountId);

        /// <summary>
        /// Gets a account
        /// </summary>
        /// <param name="accountId">The account identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public Task<Account> GetAccountByNameAsync(string name);

        /// <summary>
        /// Create a credit account by name
        /// </summary>
        /// <param name="name">The account name</param>
        /// <param name="amount">The account value</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public Task<Account> UpdateCreditAccountAsync(int customerId, decimal amount);

        /// <summary>
        /// Add credit to an account by name
        /// </summary>
        /// <param name="name">The account name</param>
        /// <param name="amount">The account value</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public Task<Account> AddCreditToAccountAsync(int customerId, decimal amount);

        /// <summary>
        /// Get credit account balance
        /// </summary>
        /// <param name="name">The account name</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public Task<decimal> GetCreditAccountBalanceAsync(int customerId);

        /// <summary>
        /// Allow credit purchase
        /// </summary>
        /// <param name="name">The account name</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true for approved or false if not approved
        /// </returns>
        public Task<bool> AllowCreditPurchase();

        /// <summary>
        /// Get company credit account
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public Task<Account> GetCreditAccountAsync(int customerId, bool create = false);

        /// <summary>
        /// Get system default credit account
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public Task<Account> GetDefaultCreditAccountAsync(int customerId, bool create = false, bool useSystem = true);

        /// <summary>
        /// Get system trade debtors account
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public Task<Account> GetTradeDebtorsAccountAsync(bool create = false);

        /// <summary>
        /// Get company trade creditors account
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public Task<Account> GetTradeCreditorsAccountAsync(bool create = false);

        /// <summary>
        /// Get system default sales account
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public Task<Account> GetDefaultSalesAccountAsync(bool create = false);

        /// <summary>
        /// Get company trade creditors account
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the account
        /// </returns>
        public Task<Account> GetDefaultExpencesAccountAsync(bool create = false);

        /// <summary>
        /// Gets all accounts
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of accounts
        /// </returns>
        public Task<IList<Account>> GetAllAccountsAsync(bool showHidden = false, bool showDeleted = false);

        /// <summary>
        /// Gets all accounts
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of accounts
        /// </returns>
        public Task<IList<Account>> GetAllAccountsAsync(AccountSearchModel searchModel);

        /// <summary>
        /// Inserts a account
        /// </summary>
        /// <param name="account">Account</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public Task InsertAccountAsync(Account account, bool useSystem = false, int customerId = 0);

        /// <summary>
        /// Updates the account
        /// </summary>
        /// <param name="account">Account</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns>  
        public Task UpdateAccountAsync(Account account);

        /// <summary>
        /// Deletes a account
        /// </summary>
        /// <param name="account">The account</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public Task DeleteAccountAsync(Account account);

        #endregion

        #region Transactions

        /// <summary>
        /// Gets a transaction
        /// </summary>
        /// <param name="transactionId">The transaction identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the transaction
        /// </returns>
        public Task<Transaction> GetTransactionByIdAsync(int transactionId);

        /// <summary>
        /// Gets all transactions
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of transactions
        /// </returns>
        public IList<Transaction> GetAllTransactionsAsync(bool showHidden = false);

        /// <summary>
        /// Gets all transactions for an account
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of transactions
        /// </returns>
        public IList<Transaction> GetAllAccountTransactionsAsync(int accountId = 0, bool showHidden = false);

        /// <summary>
        /// Gets all transactions for an order
        /// </summary>
        /// <returns>
        /// The result contains the list of transactions
        /// </returns>
        public IList<Transaction> GetAllOrderTransactions(int orderId = 0, bool showHidden = false);

        /// <summary>
        /// Gets all transactions
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of transactions
        /// </returns>
        public Task<IList<Transaction>> GetAllTransactionsAsync(TransactionSearchModel searchModel);

        /// <summary>
        /// Gets the total of all unreconcilled transactions
        /// </summary>
        /// <returns>
        /// decimal total
        /// </returns>
        public decimal GetTotalTransactionsNotRecociledAsync(int accountId = 0);

        /// <summary>
        /// Inserts a transaction
        /// </summary>
        /// <param name="transaction">Transaction</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public Task InsertTransactionAsync(Transaction transaction);

        /// <summary>
        /// Inserts a sale transaction
        /// </summary>
        /// <param name="transaction">Transaction</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public Task<List<Transaction>> InsertSaleTransactionAsync(Order order);

        /// <summary>
        /// Reverse a sale transaction
        /// </summary>
        /// <param name="transaction">Transaction</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public Task<List<Transaction>> ReverseSaleTransactionAsync(Order order);

        /// <summary>
        /// Inserts a credit transaction
        /// </summary>
        /// <param name="transaction">Transaction</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public Task<List<Transaction>> InsertCreditTransactionAsync(Order order);

        /// <summary>
        /// Inserts a credit transaction
        /// </summary>
        /// <param name="transaction">Transaction</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public Task<List<Transaction>> ReverseCreditTransactionAsync(Order order);

        /// <summary>
        /// Reverse a  transaction
        /// </summary>
        /// <param name="transaction">Transaction</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public Task<Transaction> ReverseTransactionAsync(Transaction transaction);

        /// <summary>
        /// Updates the transaction
        /// </summary>
        /// <param name="transaction">Transaction</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns>  
        public Task UpdateTransactionAsync(Transaction transaction);

        /// <summary>
        /// Deletes a transaction
        /// </summary>
        /// <param name="transaction">The transaction</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns> 
        public Task DeleteTransactionAsync(Transaction transaction);

        #endregion

        #region Orders

        public IList<Order> GetAllOrdersInCreditProcessing(int customerId = 0, int orderStatus = 0);

        public Decimal GetCompanyAccountCredit(int customerId = 0);

        #endregion

        #endregion

    }
}