
namespace Nop.Plugin.Apollo.Integrator
{
    /// <summary>
    /// Represents constants of the "Fixed or by weight" shipping plugin
    /// </summary>
    public static class EntityGroupDefaults
    {

        #region Customer 

        /// <summary>
        /// Gets a name of generic attribute to store the value of 'AdminAreaCustomerScopeConfiguration'
        /// </summary>
        public static string AdminAreaCustomerScopeConfigurationAttribute => "AdminAreaCustomerScopeConfiguration";

        /// <summary>
        /// Gets a name of generic attribute to store the value of 'AdminAreaCustomerScopeConfiguration'
        /// </summary>
        public static string AdminAreaGroupCustomerScopeConfigurationAttribute => "AdminAreaGroupCustomerScopeConfiguration";

        #endregion

        #region Vendor


        /// <summary>
        /// Gets a name of generic attribute to store the value of 'AdminAreaVendorScopeConfiguration'
        /// </summary>
        public static string AdminAreaVendorScopeConfigurationAttribute => "AdminAreaVendorScopeConfiguration";

        /// <summary>
        /// Gets a name of generic attribute to store the value of 'AdminAreaVendorScopeConfiguration'
        /// </summary>
        public static string AdminAreaGroupVendorScopeConfigurationAttribute => "AdminAreaGroupVendorScopeConfiguration";

        #endregion

        #region Account

        /// <summary>
        /// Gets a key pattern to clear cache
        /// </summary>
        public static string AccountsPrefixCacheKey => "Nop.accounts.";

        /// <summary>
        /// Gets a key for caching
        /// </summary>
        /// <remarks>
        /// {0} : account ID
        /// </remarks>
        public static string AccountsByIdCacheKey => "Nop.account.id-{0}";

        #endregion

        #region Department

        /// <summary>
        /// Gets a key pattern to clear cache
        /// </summary>
        public static string DepartmentsPrefixCacheKey => "Nop.departments.";

        /// <summary>
        /// Gets a key for caching
        /// </summary>
        /// <remarks>
        /// {0} : department ID
        /// </remarks>
        public static string DepartmentsByIdCacheKey => "Nop.department.id-{0}";

        #endregion

        #region Entity Groups

        /// <summary>
        /// Gets a key for caching
        /// </summary>
        /// <remarks>
        /// {0} : entity ID
        /// {1} : key group
        /// </remarks>
        public static string EntityGroupCacheKey => "Nop.genericattribute.{0}-{1}";

        /// <summary>
        /// Gets a key pattern to clear cache
        /// </summary>
        public static string EntityGroupPrefixCacheKey => "Nop.genericattribute.";

        #endregion
    }

    public class EntityGroupTypes
    {
        public enum KeyGroup { EntityGroup, Account, Carrier, Category, Customer, CutOffTime, 
            Department, DeliveryDate, Product, ProductAvailabilityRange, 
            ShippingMethod, Vendor, Warehouse };

        public enum Key { Member, AccountGroup, CarrierGroup, CategoryGroup, CustomerGroup, CutOffTimeGroup,
            DepartmentGroup, DeliveryDateGroup, ProductGroup, ProductAvailabilityRangeGroup, 
            ShippingMethodGroup, VendorGroup, WarehouseGroup };

    };

}
