using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;

using Nop.Plugin.Apollo.Manager.Domain.Customers;

namespace Nop.Plugin.Apollo.Manager.Data
{
    /// <summary>
    /// Represents a position record building configuration
    /// </summary>
    public class PaymentTermsRecordBuilder : NopEntityBuilder<PaymentTerms>
    {
        #region Methods


        /// <summary>
        /// Configures the entity
        /// </summary>
        /// <param name="builder">The builder to be used to configure the entity</param>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                .WithColumn(nameof(PaymentTerms.Name)).AsString(256).Nullable()
                .WithColumn(nameof(PaymentTerms.Period)).AsInt32()
                .WithColumn(nameof(PaymentTerms.Description)).AsString(256).Nullable()
                .WithColumn(nameof(PaymentTerms.Active)).AsBoolean().Nullable();
        }

        #endregion
    }
}