using System;
using System.Collections.Generic;
using Nop.Core;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Orders;

namespace Nop.Plugin.Apollo.Manager.Domain.Accounts
{
    /// <summary>
    /// Represents a transaction record
    /// </summary>
    public partial class Transaction : BaseEntity, ISoftDeletedEntity
    {

        /// <summary>
        /// Gets or sets the description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets a value for the amount
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Gets or sets a value for the account identifier
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// Gets or sets a value for the order identifier
        /// </summary>
        public int OrderId { get; set; }

        /// <summary>
        /// Gets or sets a value for the payment identifier
        /// </summary>
        public int PaymentId { get; set; }

        /// <summary>
        /// Gets or sets a value for the account type
        /// </summary>
        public int TransactionTypeId { get; set; }

        /// <summary>
        /// Gets or sets the date of the transaction
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Gets or sets the reconciled flag
        /// </summary>
        public bool Reconciled { get; set; }

        /// <summary>
        /// Gets or sets the deleted flag
        /// </summary>
        public bool Deleted { get; set; }

        /// <summary>
        /// Gets or sets the account type status
        /// </summary>
        public TransactionTypes TransactionType
        {
            get => (TransactionTypes)TransactionTypeId;
            set => TransactionType = (TransactionTypes)(int)value;
        }

    }

    public partial class OrderTransaction
    {

        public OrderTransaction()
        {
            Order = new Order();
            TransactionList = new List<Transaction>();
        }

        /// <summary>
        /// Gets or sets the Transaction
        /// </summary>
        public Order Order { get; set; }

        /// <summary>
        /// Gets or sets the Transaction List
        /// </summary>
        public List<Transaction> TransactionList { get; set; }

    }

}