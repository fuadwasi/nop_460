using FluentMigrator.Builders.Create.Table;
using Nop.Core.Domain.Shipping;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;

using Nop.Plugin.Apollo.Manager.Domain.Accounts;

namespace Nop.Plugin.Apollo.Manager.Data
{
    /// <summary>
    /// Represents a account record building configuration
    /// </summary>
    public class TransactionRecordBuilder : NopEntityBuilder<Transaction>
    {
        #region Methods


        /// <summary>
        /// Configures the entity
        /// </summary>
        /// <param name="builder">The builder to be used to configure the entity</param>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                .WithColumn(nameof(Transaction.Description)).AsString(256).Nullable()
                .WithColumn(nameof(Transaction.Amount)).AsDecimal(18, 4)
                .WithColumn(nameof(Transaction.AccountId)).AsInt32()
                .WithColumn(nameof(Transaction.OrderId)).AsInt32()
                .WithColumn(nameof(Transaction.PaymentId)).AsInt32()
                .WithColumn(nameof(Transaction.TransactionTypeId)).AsInt32()
                .WithColumn(nameof(Transaction.Reconciled)).AsBoolean().NotNullable()
                .WithColumn(nameof(Transaction.Deleted)).AsBoolean().NotNullable()
                .WithColumn(nameof(Transaction.Date)).AsDateTime2();
        }

        #endregion
    }
}