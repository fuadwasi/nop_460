using FluentMigrator.Builders.Create.Table;

using Nop.Data.Mapping.Builders;

using Nop.Plugin.Apollo.Manager.Domain.Company;

namespace Nop.Plugin.Apollo.Manager.Data
{
    /// <summary>
    /// Represents a customer attribute entity builder
    /// </summary>
    public partial class CustomerAttributeBuilder : NopEntityBuilder<CompanyAttribute>
    {
        #region Methods

        /// <summary>
        /// Apply entity configuration
        /// </summary>
        /// <param name="table">Create table expression builder</param>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table.WithColumn(nameof(CompanyAttribute.Name)).AsString(400).NotNullable();
        }

        #endregion
    }
}