using FluentMigrator.Builders.Create.Table;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;

using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Stores;
using Nop.Core.Domain.Vendors;
using Nop.Core.Domain.Shipping;

using Nop.Plugin.Apollo.Integrator.Domain;

namespace Nop.Plugin.Apollo.Integrator.Data
{
    /// <summary>
    /// Represents a entity group record building configuration
    /// </summary>
    public class EntityGroupRecordBuilder : NopEntityBuilder<EntityGroup>
    {
        #region Methods


        /// <summary>
        /// Configures the entity
        /// </summary>
        /// <param name="builder">The builder to be used to configure the entity</param>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                .WithColumn(nameof(EntityGroup.EntityId)).AsInt32()
                .WithColumn(nameof(EntityGroup.StoreId)).AsInt32()
                .WithColumn(nameof(EntityGroup.CustomerId)).AsInt32()
                .WithColumn(nameof(EntityGroup.VendorId)).AsInt32()
                .WithColumn(nameof(EntityGroup.WarehouseId)).AsInt32()
                .WithColumn(nameof(EntityGroup.KeyGroup)).AsString(256).Nullable()
                .WithColumn(nameof(EntityGroup.Key)).AsString(256).Nullable()
                .WithColumn(nameof(EntityGroup.Value)).AsString(256).Nullable()
                .WithColumn(nameof(EntityGroup.CreatedOrUpdatedDateUTC)).AsDateTime2();
        }

        #endregion
    }
}