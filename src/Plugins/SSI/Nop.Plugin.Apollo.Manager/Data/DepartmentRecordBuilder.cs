using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;

using Nop.Plugin.Apollo.Manager.Domain.Customers;

namespace Nop.Plugin.Apollo.Manager.Data
{
    /// <summary>
    /// Represents a department record building configuration
    /// </summary>
    public class DepartmentRecordBuilder : NopEntityBuilder<Department>
    {
        #region Methods


        /// <summary>
        /// Configures the entity
        /// </summary>
        /// <param name="builder">The builder to be used to configure the entity</param>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                .WithColumn(nameof(Department.Name)).AsString(256).Nullable()
                .WithColumn(nameof(Department.Description)).AsString(256).Nullable()
                .WithColumn(nameof(Department.Active)).AsBoolean().Nullable();
        }

        #endregion
    }
}