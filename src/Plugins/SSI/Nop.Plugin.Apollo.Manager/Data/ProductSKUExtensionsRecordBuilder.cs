using System.Data;

using FluentMigrator.Builders.Create.Table;
using Nop.Core.Domain.Catalog;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Mapping.Builders;

using Nop.Plugin.Apollo.Manager.Domain;

namespace Nop.Plugin.Apollo.Manager.Data
{
    public partial class ProductSKUExtensionRecordBuilder : NopEntityBuilder<ProductSKUExtension>
    {
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                .WithColumn(nameof(ProductSKUExtension.CategoryCustomerRoleId)).AsInt32().ForeignKey<CategoryCustomerRole>(onDelete: Rule.SetNull).Nullable()
                .WithColumn(nameof(ProductSKUExtension.Sku)).AsString(400).Nullable()
                .WithColumn(nameof(ProductSKUExtension.PromotionTag)).AsString(400).Nullable(); 
        }
    }
}