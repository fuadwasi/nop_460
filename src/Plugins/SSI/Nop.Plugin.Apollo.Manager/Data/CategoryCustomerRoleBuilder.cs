using System.Data;
using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;

using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Data.Extensions;

namespace Nop.Plugin.Apollo.Manager.Data
{
    /// <summary>
    /// Represents a product category entity builder
    /// </summary>
    public partial class CategoryCustomerRoleBuilder : NopEntityBuilder<CategoryCustomerRole>
    {
        #region Methods

        /// <summary>
        /// Apply entity configuration
        /// </summary>
        /// <param name="table">Create table expression builder</param>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                .WithColumn(nameof(CategoryCustomerRole.CategoryId)).AsInt32().ForeignKey<Category>(onDelete: Rule.SetNull).Nullable()
                .WithColumn(nameof(CategoryCustomerRole.CustomerId)).AsInt32().ForeignKey<Customer>(onDelete: Rule.SetNull).Nullable()
                .WithColumn(nameof(CategoryCustomerRole.CustomerRoleId)).AsInt32().ForeignKey<CustomerRole>(onDelete: Rule.SetNull).Nullable()
                .WithColumn(nameof(CategoryCustomerRole.Description)).AsString(256).Nullable()
                .WithColumn(nameof(CategoryCustomerRole.Active)).AsBoolean().Nullable();
        }

        #endregion
    }
}