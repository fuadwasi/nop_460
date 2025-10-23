using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;

using Nop.Plugin.Apollo.Manager.Domain.Accounts;

namespace Nop.Plugin.Apollo.Manager.Data
{
    /// <summary>
    /// Represents a account record building configuration
    /// </summary>
    public class AccountRecordBuilder : NopEntityBuilder<Account>
    {
        #region Methods


        /// <summary>
        /// Configures the entity
        /// </summary>
        /// <param name="builder">The builder to be used to configure the entity</param>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                .WithColumn(nameof(Account.Name)).AsString(256).Nullable()
                .WithColumn(nameof(Account.Description)).AsString(256).Nullable()
                .WithColumn(nameof(Account.Active)).AsBoolean().Nullable()
                .WithColumn(nameof(Account.InitialBalance)).AsDecimal(18, 4)
                .WithColumn(nameof(Account.OpeningBalance)).AsDecimal(18, 4)
                .WithColumn(nameof(Account.Limit)).AsDecimal(18, 4)
                .WithColumn(nameof(Account.Rate)).AsDecimal(18, 4)
                .WithColumn(nameof(Account.AccountNumber)).AsString(256).Nullable()
                .WithColumn(nameof(Account.AccountTypeId)).AsString(256).Nullable()
                .WithColumn(nameof(Account.ParentId)).AsString(256).Nullable()
                .WithColumn(nameof(Account.ReconciliationDate)).AsDateTime2().Nullable()
                .WithColumn(nameof(Account.Deleted)).AsBoolean().NotNullable();
        }

        #endregion
    }
}