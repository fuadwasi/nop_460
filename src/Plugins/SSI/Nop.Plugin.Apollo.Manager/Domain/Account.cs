using System;
using Nop.Core;
using Nop.Core.Domain.Common;

namespace Nop.Plugin.Apollo.Manager.Domain.Accounts
{
    /// <summary>
    /// Represents a account record
    /// </summary>
    public partial class Account : BaseEntity, ISoftDeletedEntity
    {

        /// <summary>
        /// Gets or sets the department name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the addmininstration comment
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the entity is active
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets a value for the initial balance 
        /// </summary>
        public decimal InitialBalance { get; set; }

        /// <summary>
        /// Gets or sets a value for the opening balance 
        /// </summary>
        public decimal OpeningBalance { get; set; }

        /// <summary>
        /// Gets or sets a value for the account limit
        /// </summary>
        public decimal Limit { get; set; }

        /// <summary>
        /// Gets or sets a value for the account rate
        /// </summary>
        public decimal Rate { get; set; }

        /// <summary>
        /// Gets or sets a value for the account number
        /// </summary>
        public string AccountNumber { get; set; }

        /// <summary>
        /// Gets or sets a value for the account type
        /// </summary>
        public int AccountTypeId { get; set; }

        /// <summary>
        /// Gets or sets the id for the parent account
        /// </summary>
        public int ParentId { get; set; }

        /// <summary>
        /// Gets or sets the date of the last reconciliation
        /// </summary>
        public DateTime ReconciliationDate { get; set; }

        /// <summary>
        /// Gets or sets the deleted flag
        /// </summary>
        public bool Deleted { get; set; }

        /// <summary>
        /// Gets or sets the account type status
        /// </summary>
        public AccountTypes AccountType
        {
            get => (AccountTypes)AccountTypeId;
            set => AccountType = (AccountTypes)(int)value;
        }

    }
}