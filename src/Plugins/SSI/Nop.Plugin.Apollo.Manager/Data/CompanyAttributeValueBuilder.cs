using FluentMigrator.Builders.Create.Table;

using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;

using Nop.Plugin.Apollo.Manager.Domain.Company;

namespace Nop.Plugin.Apollo.Manager.Data
{
    /// <summary>
    /// Represents a customer attribute value entity builder
    /// </summary>
    public partial class CompanyAttributeValueBuilder : NopEntityBuilder<CompanyAttributeValue>
    {
        #region Methods

        /// <summary>
        /// Apply entity configuration
        /// </summary>
        /// <param name="table">Create table expression builder</param>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                .WithColumn(nameof(CompanyAttributeValue.Name)).AsString(400).NotNullable()
                .WithColumn(nameof(CompanyAttributeValue.CompanyAttributeId)).AsInt32().ForeignKey<CompanyAttribute>();
        }

        #endregion
    }
}