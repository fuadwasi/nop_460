using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Media;
using Nop.Core.Domain.Security;
using Nop.Core.Domain.Seo;
using Nop.Core.Domain.Stores;
using Nop.Core.Domain.Tax;
using Nop.Core.Infrastructure;
using Nop.Core.Domain.Messages;
using Nop.Data;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Security;
using Nop.Services.Seo;

using Nop.Plugin.Apollo.Manager.Domain.Company;
using Nop.Services.Plugins;

namespace Nop.Plugin.Apollo.Manager.Services
{
    public class ApolloManagerInstallService : IApolloManagerInstallService
    {

        #region Fields

        private readonly ILocalizationService _localizationService;
        private readonly ISettingService _settingService;
        private readonly INopFileProvider _fileProvider;
        private readonly IStoreContext _storeContext;
        private readonly IRepository<EmailAccount> _emailAccountRepository;
        private readonly IRepository<MessageTemplate> _messageTemplateRepository;
        private readonly IRepository<Store> _storeRepository;
        private readonly IRepository<Picture> _pictureRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<ProductAttribute> _productAttributeRepository;
        private readonly IRepository<ProductTag> _productTagRepository;
        private readonly IRepository<ProductTemplate> _productTemplateRepository;
        private readonly IRepository<Category> _categoryRepository;
        private readonly IRepository<CategoryTemplate> _categoryTemplateRepository;
        private readonly IRepository<TaxCategory> _taxCategoryRepository;
        private readonly IRepository<UrlRecord> _urlRecordRepository;
        private readonly IApolloManagerService _apolloManagerService;
        private readonly IProductAttributeService _productAttributeService;
        private readonly IPermissionService _permissionService;
        private readonly IRepository<PermissionRecord> _permissionRecordRepository;
        private readonly INopDataProvider _dataProvider;
        private readonly ICustomerService _customerService;
        private readonly IStaticCacheManager _cacheManager;
        private readonly IRepository<CompanyAttribute> _companyAttributeRepository;
        private readonly IRepository<CompanyAttributeValue> _companyAttributeValueRepository;

        SystemHelper _systemHelper = new SystemHelper();

        #endregion

        #region Ctor
        public ApolloManagerInstallService(ILocalizationService localizationService,
            ISettingService settingService,
            INopFileProvider fileProvider,
            IStoreContext storeContext,
            IRepository<EmailAccount> emailAccountRepository,
            IRepository<MessageTemplate> messageTemplateRepository,
            IRepository<Store> storeRepository,
            IRepository<Picture> pictureRepository,
            IRepository<Product> productRepository,
            IRepository<ProductAttribute> productAttributeRepository,
            IRepository<ProductTag> productTagRepository,
            IRepository<ProductTemplate> productTemplateRepository,
            IRepository<Category> categoryRepository,
            IRepository<CategoryTemplate> categoryTemplateRepository,
            IRepository<TaxCategory> taxCategoryRepository,
            IRepository<UrlRecord> urlRecordRepository,
            IApolloManagerService apolloManagerService,
            IProductAttributeService productAttributeService,
            IPermissionService permissionService,
            IRepository<PermissionRecord> permissionRecordRepository,
            INopDataProvider dataProvider,
            ICustomerService customerService,
            IStaticCacheManager cacheManager,
            IRepository<CompanyAttribute> companyAttributeRepository,
            IRepository<CompanyAttributeValue> companyAttributeValueRepository)
        {
            _localizationService = localizationService;
            _settingService = settingService;
            _fileProvider = fileProvider;
            _emailAccountRepository = emailAccountRepository;
            _messageTemplateRepository = messageTemplateRepository;
            _storeContext = storeContext;
            _storeRepository = storeRepository;
            _pictureRepository = pictureRepository;
            _productRepository = productRepository;
            _productAttributeRepository = productAttributeRepository;
            _productTagRepository = productTagRepository;
            _productTemplateRepository = productTemplateRepository;
            _categoryRepository = categoryRepository;
            _categoryTemplateRepository = categoryTemplateRepository;
            _taxCategoryRepository = taxCategoryRepository;
            _urlRecordRepository = urlRecordRepository;
            _apolloManagerService = apolloManagerService;
            _productAttributeService = productAttributeService;
            _permissionService = permissionService;
            _permissionRecordRepository = permissionRecordRepository;
            _dataProvider = dataProvider;
            _customerService = customerService;
            _cacheManager = cacheManager;
            _companyAttributeRepository = companyAttributeRepository;
            _companyAttributeValueRepository = companyAttributeValueRepository;
        }

        #endregion

        #region Utility

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task<T> InsertInstallationDataAsync<T>(T entity) where T : BaseEntity
        {
            return await _dataProvider.InsertEntityAsync(entity);
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task InsertInstallationDataAsync<T>(params T[] entities) where T : BaseEntity
        {
            await _dataProvider.BulkInsertEntitiesAsync(entities);
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task InsertInstallationDataAsync<T>(IList<T> entities) where T : BaseEntity
        {
            if (!entities.Any())
                return;

            await InsertInstallationDataAsync(entities.ToArray());
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task UpdateInstallationDataAsync<T>(T entity) where T : BaseEntity
        {
            await _dataProvider.UpdateEntityAsync(entity);
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task UpdateInstallationDataAsync<T>(IList<T> entities) where T : BaseEntity
        {
            if (!entities.Any())
                return;

            foreach (var entity in entities)
                await _dataProvider.UpdateEntityAsync(entity);
        }

        protected virtual string GetSamplesPath()
        {
            string filePath = _fileProvider.MapPath("~/Plugins/SSI.Apollo.Manager/Images/");
            return filePath;
        }

        static DateTime GetNextWeekday(DayOfWeek day)
        {
            DateTime result = DateTime.Now.AddDays(1);
            while (result.DayOfWeek != day)
                result = result.AddDays(1);
            return result;
        }

        protected virtual string ValidateSeName<T>(T entity, string name) where T : BaseEntity
        {
            //simplified and very fast (no DB calls) version of "ValidateSeName" method of UrlRecordService
            //we know that there's no same names of entities in sample data

            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            //validation
            var okChars = "abcdefghijklmnopqrstuvwxyz1234567890 _-";
            name = name.Trim().ToLowerInvariant();

            var sb = new StringBuilder();
            foreach (var c in name.ToCharArray())
            {
                var c2 = c.ToString();
                if (okChars.Contains(c2))
                {
                    sb.Append(c2);
                }
            }

            name = sb.ToString();
            name = name.Replace(" ", "-");
            while (name.Contains("--"))
                name = name.Replace("--", "-");
            while (name.Contains("__"))
                name = name.Replace("__", "_");

            //max length
            name = CommonHelper.EnsureMaximumLength(name, NopSeoDefaults.SearchEngineNameLength);

            return name;
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        private async Task AddProductTagAsync(Product product, string tag)
        {
            var productTag = _productTagRepository.Table.FirstOrDefault(pt => pt.Name == tag);

            if (productTag is null)
            {
                productTag = new ProductTag
                {
                    Name = tag
                };

                await InsertInstallationDataAsync(productTag);

                //search engine name
                await InsertInstallationDataAsync(new UrlRecord
                {
                    EntityId = productTag.Id,
                    EntityName = nameof(ProductTag),
                    LanguageId = 0,
                    IsActive = true,
                    Slug = ValidateSeName(productTag, productTag.Name)
                });
            }

            await InsertInstallationDataAsync(new ProductProductTagMapping { ProductTagId = productTag.Id, ProductId = product.Id });
        }

        private async Task DeleteProductTagAsync(string tag)
        {
            var productTag = _productTagRepository.Table.FirstOrDefault(pt => pt.Name == tag);
            if (productTag != null)
            {
                var urlRecord = _urlRecordRepository.Table.FirstOrDefault(u => u.Slug == ValidateSeName(productTag, productTag.Name));
                if (urlRecord != null)
                    await _urlRecordRepository.DeleteAsync(urlRecord);

                await _productTagRepository.DeleteAsync(productTag);
            }
        }

        #endregion

        #region Methods

        public virtual async Task InstallPermissionsAsync(bool install)
        {

            if (install)
            {
                var permissions = new List<PermissionRecord>();

                PermissionRecord operateSystem = _systemHelper.GetAccessPermission(SystemHelper.AccessMode.Operate);
                var permissionRecord = (await _permissionService.GetAllPermissionRecordsAsync()).Where(x => x.Name == operateSystem.Name);
                if (permissionRecord == null || permissionRecord.Count() == 0)
                {
                    await _permissionRecordRepository.InsertAsync(operateSystem);
                    permissions.Add(operateSystem);
                }

                PermissionRecord superviseSystem = _systemHelper.GetAccessPermission(SystemHelper.AccessMode.Supervisor);
                permissionRecord = (await _permissionService.GetAllPermissionRecordsAsync()).Where(x => x.Name == superviseSystem.Name);
                if (permissionRecord == null || permissionRecord.Count() == 0)
                {
                    await _permissionRecordRepository.InsertAsync(superviseSystem);
                    permissions.Add(superviseSystem);
                }

                PermissionRecord manageSystem = _systemHelper.GetAccessPermission(SystemHelper.AccessMode.Manage);
                permissionRecord = (await _permissionService.GetAllPermissionRecordsAsync()).Where(x => x.Name == manageSystem.Name);
                if (permissionRecord == null || permissionRecord.Count() == 0)
                {
                    await _permissionRecordRepository.InsertAsync(manageSystem);
                    permissions.Add(manageSystem);
                }

                var customerRole = (await _customerService.GetAllCustomerRolesAsync()).Where(cr => cr.Name == "Administrators").FirstOrDefault();
                if (customerRole != null)
                {
                    foreach (var permission in permissions)
                    {
                        var mapping = await _permissionService.GetMappingByPermissionRecordIdAsync(permission.Id);
                        if (mapping != null && mapping.Count() == 0)
                        {
                            var prcrm = new PermissionRecordCustomerRoleMapping { CustomerRoleId = customerRole.Id, PermissionRecordId = permission.Id };
                            await _permissionService.InsertPermissionRecordCustomerRoleMappingAsync(prcrm);
                        }
                    }

                    await _cacheManager.ClearAsync();
                }
            }
            else
            {
                PermissionRecord superviseShipping = _systemHelper.GetAccessPermission(SystemHelper.AccessMode.Supervisor);
                var permissionRecords = (await _permissionService.GetAllPermissionRecordsAsync()).Where(x => x.Name == superviseShipping.Name);
                foreach (var record in permissionRecords)
                    await _permissionRecordRepository.DeleteAsync(record);

                PermissionRecord manageShipping = _systemHelper.GetAccessPermission(SystemHelper.AccessMode.Manage);
                permissionRecords = (await _permissionService.GetAllPermissionRecordsAsync()).Where(x => x.Name == manageShipping.Name);
                foreach (var record in permissionRecords)
                    await _permissionRecordRepository.DeleteAsync(record);

                PermissionRecord operateShipping = _systemHelper.GetAccessPermission(SystemHelper.AccessMode.Operate);
                permissionRecords = (await _permissionService.GetAllPermissionRecordsAsync()).Where(x => x.Name == operateShipping.Name);
                foreach (var record in permissionRecords)
                    await _permissionRecordRepository.DeleteAsync(record);
            }
        }

        public virtual async Task InstallLocalisationAsync(bool install)
        {
            //locales
            var resourcesList = new Dictionary<string, string>
            {
                ["Plugins.Apollo.Manager.Position.AddNew"] = "Add new Position",
                ["Plugins.Apollo.Manager.Position.Edit"] = "Edit Position",
                ["Plugins.Apollo.Manager.Position.BackToList"] = "Back to position list",
                ["Plugins.Apollo.Manager.Position.Updated"] = "The position has been updated successfully.",
                ["Plugins.Apollo.Manager.Position.Added"] = "The new position has been added successfully.",
                ["Plugins.Apollo.Manager.Position.Deleted"] = "The new position has been deleted successfully.",

                ["Activitylog.AddNewPosition"] = "Add new Position",
                ["Activitylog.EditPosition"] = "Edit Position",

                ["Plugins.Apollo.Manager.Company.Info"] = "Company info",
                ["Plugins.Apollo.Manager.Company.Account"] = "Account",
                ["Plugins.Apollo.Manager.Company.Edit"] = "Edit company details",
                ["Plugins.Apollo.Manager.Company.AddNew"] = "Add a new company",
                ["Plugins.Apollo.Manager.Company.BackToList"] = "back to company list",
                ["Plugins.Apollo.Manager.Company.BackToDetails"] = "back to company details",
                ["Plugins.Apollo.Manager.Company.Employees"] = "Employee list",
                ["Plugins.Apollo.Manager.Company.CustomerAttributes"] = "Company Attributes",
                ["Plugins.Apollo.Manager.Company.NoCompanySelected"] = "No company selected",
                ["Plugins.Apollo.Manager.Company.Contact"] = "Contact Name",

                ["Plugins.Apollo.Manager.Company.SearchCustomers"] = "Search Customers",
                ["Plugins.Apollo.Manager.Company.SearchCustomers.Hint"] = "Search for all Customers registered in the system",
                ["Plugins.Apollo.Manager.Company.SearchActive"] = "Search Active",
                ["Plugins.Apollo.Manager.Company.SearchActive.Hint"] = "Search for only active companies",

                ["Plugins.Apollo.Manager.Company.Credit.Add"] = "Add Credit",
                ["Plugins.Apollo.Manager.Company.Credit.Add.Hint"] = "Manually add credit limit to the account",
                ["Plugins.Apollo.Manager.Company.Credit.Update.Error"] = "Cannot create or update Credit Account",

                ["Plugins.Apollo.Manager.Company.LastOrder"] = "Last Order",
                ["Plugins.Apollo.Manager.Company.LastOrder.Hint"] = "The date the Last Order was created",

                ["Plugins.Apollo.Manager.Company.LastInvoice"] = "Last Invoice",
                ["Plugins.Apollo.Manager.Company.LastInvoice.Hint"] = "The date the Last Invoice was created",

                ["Plugins.Apollo.Manager.Company.LastYearSales"] = "Last Year Sales",
                ["Plugins.Apollo.Manager.Company.LastYearSales.Hint"] = "The total sales for last year",

                ["Plugins.Apollo.Manager.Company.YearToDateSales"] = "Year To Date",
                ["Plugins.Apollo.Manager.Company.YearToDateSales.Hint"] = "The total sales for this current year",

                ["Plugins.Apollo.Manager.Company.BalanceUnpaid"] = "Balance Unpaid",
                ["Plugins.Apollo.Manager.Company.BalanceUnpaid.Hint"] = "The balance of all orders unpaid",

                ["Plugins.Apollo.Manager.Company.AvailableCredit"] = "Available Credit",
                ["Plugins.Apollo.Manager.Company.AvailableCredit.Hint"] = "The available credit on this account",

                ["Plugins.Apollo.Manager.Company.CreditLimit"] = "Credit Limit",
                ["Plugins.Apollo.Manager.Company.CreditLimit.Hint"] = "This is the Credit Limit for this comapny",

                ["Plugins.Apollo.Manager.Company.CreditLimit.Error"] = "Error updating Credit Account",
                ["Plugins.Apollo.Manager.Company.CreditLimit.Setup"] = "Set the Credit Limit for the this Company before adding Credit",
                ["Plugins.Apollo.Manager.Company.SelectPaymentTerms"] = "Select the Account payment Terms",

                ["Plugins.Apollo.Manager.Employees"] = "Employees",
                ["Plugins.Apollo.Manager.Employee.AddNew"] = "Add new employee",
                ["Plugins.Apollo.Manager.Employee.Edit"] = "Edit Employee",
                ["Plugins.Apollo.Manager.Employee.BackToList"] = "Back to company",
                ["Plugins.Apollo.Manager.Employee.BackToDetails"] = "Back to employee details",

                ["Plugins.Apollo.Manager.Employee.CompanyInfo"] = "Company info",
                ["Plugins.Apollo.Manager.Employee.Info"] = "Employee info",

                ["Plugins.Apollo.Manager.EntityGroup"] = "Entity Groups",
                ["Plugins.Apollo.Manager.VendorScope.VendorScope"] = "Group Supervisor",
                ["Plugins.Apollo.Manager.VendorScope.SelectVendor"] = "Select the Group Vendor",
                ["Plugins.Apollo.Manager.VendorScope.SelectGroupVendor"] = "Select the Vendor",
                ["Plugins.Apollo.Manager.VendorScope.AllVendors"] = "All Vendors",
                ["Plugins.Apollo.Manager.VendorScope.CheckAll.Hint"] = "Select the vendor to display the associated entities",
                ["Plugins.Apollo.Manager.VendorScope.CheckAll"] = "Select the Group Vendor",
                ["Plugins.Apollo.Manager.Supervisor"] = "Supervisor",

                ["Plugins.Apollo.Manager.Fields.Keygroup"] = "Key Group",
                ["Plugins.Apollo.Manager.Fields.Keygroup.Hint"] = "Key Group",
                ["Plugins.Apollo.Manager.Fields.Key"] = "Key",
                ["Plugins.Apollo.Manager.Fields.Key.Hint"] = "Key",
                ["Plugins.Apollo.Manager.Fields.Value"] = "Value",
                ["Plugins.Apollo.Manager.Fields.Value.Hint"] = "Value",
                ["Plugins.Apollo.Manager.Fields.Entity"] = "Entity Id",
                ["Plugins.Apollo.Manager.Fields.Entity.Hint"] = "Entity Id",
                ["Plugins.Apollo.Manager.Fields.Warehouse"] = "Warehouse",
                ["Plugins.Apollo.Manager.Fields.Vendor"] = "Vendor",
                ["Plugins.Apollo.Manager.Fields.Store"] = "Store",
                ["Plugins.Apollo.Manager.Fields.Customer"] = "Customer",
                ["Plugins.Apollo.Manager.Fields.Vendor"] = "Vendor",
                ["Plugins.Apollo.Manager.Fields.Vendor"] = "Vendor",
                ["Plugins.Apollo.Manager.EntityGroup.Instruction"] = "Instructions:",
                ["Plugins.Apollo.Manager.EntityGroup.Instruction.Hint"] = "Enter Instruction Hint",
                
                ["Plugins.Apollo.Manager.AddRecord"] = "Add Record",

                ["Plugins.Apollo.Manager.CustomerScope.CustomerScope"] = "Administrator",
                ["Plugins.Apollo.Manager.CustomerScope.SelectCustomer"] = "Select the Company",
                ["Plugins.Apollo.Manager.CustomerScope.SelectGroupCustomer"] = "Select the Employee",
                ["Plugins.Apollo.Manager.CustomerScope.AllCustomers"] = "All Companies",
                ["Plugins.Apollo.Manager.CustomerScope.CheckAll.Hint"] = "Select the company to display the associated entities",
                ["Plugins.Apollo.Manager.CustomerScope.CheckAll"] = "Select the Group Company",

                ["Plugins.Apollo.Manager.Customers.Fields.Department"] = "Department",
                ["Plugins.Apollo.Manager.Customers.Fields.Department.Hint"] = "Select the Department for this Employee",
                ["Plugins.Apollo.Manager.Customers.SelectDepartment"] = "Select Department",

                ["Plugins.Apollo.Manager.Customers.Fields.Position"] = "Position",
                ["Plugins.Apollo.Manager.Customers.Fields.Position.Hint"] = "Select the Department for this Employee",

                ["Plugins.Apollo.Manager.Customers.Fields.PaymentTerms"] = "Payment Terms",
                ["Plugins.Apollo.Manager.Customers.Fields.PaymentTerms.Hint"] = "Select the PaymentTerms for this Company",

                ["Plugins.Apollo.Manager.Customers.SelectPosition"] = "Select Position",
                ["Plugins.Apollo.Manager.Customers.MergeCustomers"] = "Merge Customers",
                ["Plugins.Apollo.Manager.Customers.SelectMerge"] = "Select Customers to Merge",
                ["Plugins.Apollo.manager.Customers.MergeConfirmation"] = "Are you sure you want to merge these customers?",
                ["Plugins.Apollo.Manager.Customers.Merge"] = "Merge",

                ["Plugins.Apollo.Manager.Customers.CustomerAttributes"] = "Customer Attributes",

                ["Plugins.Apollo.Manager.PaymentList.SearchOrderId"] = "Search Order",
                ["Plugins.Apollo.Manager.PaymentList.SearchOrderId.Hint"] = "Enter the Order number to search",

                ["Plugins.Apollo.Manager.PaymentList.SearchPaymentId"] = "Search Payment",
                ["Plugins.Apollo.Manager.PaymentList.SearchPaymentId.Hint"] = "Enter the Payment Id to search",

                ["Plugins.Apollo.Manager.PaymentList.HasCreditAccount"] = "Has Credit Account",
                ["Plugins.Apollo.Manager.PaymentList.HasCreditAccount.Hint"] = "Select to search for Companies with a Credit Account",

                ["Plugins.Apollo.Manager.PaymentList.HasAccountCredit"] = "Has Credit",
                ["Plugins.Apollo.Manager.PaymentList.HasAccountCredit.Hint"] = "Select to search for Companies with Account Credit",

                ["Plugins.Apollo.Manager.PaymentList.CreditLimitExceeded"] = "Credit Limit Exceeded",
                ["Plugins.Apollo.Manager.PaymentList.CreditLimitExceeded.Hint"] = "Select to search for Companies with Credit Limit Exceeded",

                ["Plugins.Apollo.Manager.Account.Details"] = "Account Details",
                ["Plugins.Apollo.Manager.Account.Transactions"] = "Account Transactions",
                ["Plugins.Apollo.Manager.Account.Report"] = "Account Report",
                ["Plugins.Apollo.Manager.Account.ReconciliationDate"] = "Reconciliation Date",
                ["Plugins.Apollo.Manager.Company.Report"] = "Company Report",
                
                ["Plugins.Apollo.Manager.PdfReport.ReportDate"] = "Report Date {0}",
                ["Plugins.Apollo.Manager.PdfReport.Address"] = "Please enter Company name and Address",


                ["Plugins.Apollo.Manager.Transaction.AddNew"] = "Add new transaction",
                ["Plugins.Apollo.Manager.Transaction.Edit"] = "Edit transaction",
                ["Plugins.Apollo.Manager.Transaction.Reconcile"] = "Reconcile",
                ["Plugins.Apollo.Manager.Transaction.Reconciled"] = "Show Reconciled",
                ["Plugins.Apollo.Manager.Transaction.Credit"] = "Credit",
                ["Plugins.Apollo.Manager.Transaction.Debit"] = "Debit",
                ["Plugins.Apollo.Manager.Transaction.Balance"] = "Balance",
                ["Plugins.Apollo.Manager.Transaction.Balance.Outstanding"] = "Balance Outstanding",

                ["Plugins.Apollo.Manager.Transaction.AccountId"] = "Select Account",
                ["Plugins.Apollo.Manager.Transaction.AccountId.Hint"] = "Select the Account for the search",

                ["Plugins.Apollo.Manager.Transaction.OrderId"] = "Search Order No.",
                ["Plugins.Apollo.Manager.Transaction.OrderId.Hint"] = "Enter the Order Id for the search",

                ["Plugins.Apollo.Manager.Transaction.SearchTransactionTypeId"] = "Search Transaction Type",
                ["Plugins.Apollo.Manager.Transaction.SearchTransactionTypeId.Hint"] = "Select the Transaction Type for the search",

                ["Plugins.Apollo.Manager.Transaction.SearchReconcileTypeId"] = "Search Reconcile Type",
                ["Plugins.Apollo.Manager.Transaction.SearchReconcileTypeId.Hint"] = "Select the Reconcile Type for the search",

                ["Plugins.Apollo.Manager.Transaction.SearchTransactionDate"] = "Search Transaction Date",
                ["Plugins.Apollo.Manager.Transaction.SearchTransactionDate.Hint"] = "Select the Transaction Date for the search",

                ["Plugins.Apollo.Manager.Transaction.SearchAmountRange"] = "Search Amount Range",
                ["Plugins.Apollo.Manager.Transaction.SearchAmountRange.Hint"] = "Enter the Amount Range for the search",

                ["Plugins.Apollo.Manager.Transaction.SearchOrderId"] = "Search Order No.",
                ["Plugins.Apollo.Manager.Transaction.SearchOrderId.Hint"] = "Enter the order number for the search",

                ["Plugins.Apollo.Manager.Fields.TransactionTypeId"] = "Transaction Type",
                ["Plugins.Apollo.Manager.Fields.TransactionTypeId.Hint"] = "Select the Transaction Type",

                ["Plugins.Apollo.Manager.Fields.TransactionStatus"] = "Transaction Status",
                ["Plugins.Apollo.Manager.Fields.TransactionStatus.Hint"] = "Select the Transaction Type",

                ["Plugins.Apollo.Manager.Fields.OrderId"] = "Order No.",
                ["Plugins.Apollo.Manager.Fields.OrderId.Hint"] = "Enter the Order Id for the transaction",

                ["Plugins.Apollo.Manager.Fields.PaymentId"] = "Payment Id",
                ["Plugins.Apollo.Manager.Fields.PaymentId.Hint"] = "Enter the Payment Id for the transaction",

                ["Plugins.Apollo.Manager.Fields.Amount"] = "Amount",
                ["Plugins.Apollo.Manager.Fields.Amount.Hint"] = "Enter the Transaction Amount",

                ["Plugins.Apollo.Manager.Fields.Reconciled"] = "Reconciled",
                ["Plugins.Apollo.Manager.Fields.Reconciled.Hint"] = "Select if the transaction has been Reconciled",

                ["Plugins.Apollo.Manager.Fields.Deleted"] = "Delete",
                ["Plugins.Apollo.Manager.Fields.Deleted.Hint"] = "Select if the transaction is to be deleted",

                ["Plugins.Apollo.Manager.Fields.AccountName"] = "Account",
                ["Plugins.Apollo.Manager.Fields.AccountName.Hint"] = "Select the Account",

                ["Plugins.Apollo.Manager.Fields.TransactionDate"] = "Transaction Date",
                ["Plugins.Apollo.Manager.Fields.TransactionDate.Hint"] = "Select the Transaction Date",

                ["Plugins.Apollo.Manager.Fields.AccountTypeId"] = "Account Type",
                ["Plugins.Apollo.Manager.Fields.AccountTypeId.Hint"] = "Please select the Account Type",

                ["Plugins.Apollo.Manager.Fields.AccountNumber"] = "Account Number",
                ["Plugins.Apollo.Manager.Fields.AccountNumber.Hint"] = "Please enter the Account Number",

                ["Plugins.Apollo.Manager.Fields.InitialBalance"] = "Initial Balance",
                ["Plugins.Apollo.Manager.Fields.InitialBalance.Hint"] = "Please enter the Initial Account Balance",

                ["Plugins.Apollo.Manager.Fields.OpeningBalance"] = "Opening Balance",
                ["Plugins.Apollo.Manager.Fields.OpeningBalance.Hint"] = "The opening balance of the account for this period",

                ["Plugins.Apollo.Manager.Fields.CurrentBalance"] = "Current Balance",
                ["Plugins.Apollo.Manager.Fields.CurrentBalance.Hint"] = "The current balance of the account",

                ["Plugins.Apollo.Manager.Fields.CreditLimit"] = "Credit Limit",
                ["Plugins.Apollo.Manager.Fields.CreditLimit.Hint"] = "The credit limit for the account",

                ["Plugins.Apollo.Manager.Fields.LastReconciled"] = "Reconciled Date",
                ["Plugins.Apollo.Manager.Fields.LastReconciled.Hint"] = "The date the account was last reconciled",

                ["Plugins.Apollo.Manager.Fields.ParentId"] = "Parent Account",
                ["Plugins.Apollo.Manager.Fields.ParentId.Hint"] = "Please select the Parent Account for this account",

                ["Plugins.Apollo.Manager.Fields.PaymentAmount"] = "Payment Amount",
                ["Plugins.Apollo.Manager.Fields.PaymentAmount.Hint"] = "Please enter the amount to be allocated to Orders",
                ["Plugins.Apollo.Manager.PayOrders.Error"] = "Payment Amount entered does not match the Order Total selected",

                ["Plugins.Apollo.Manager.Fields.PaymentTerms"] = "Payment Terms",
                ["Plugins.Apollo.Manager.Fields.PaymentTerms.Hint"] = "The defined Payment Terms for this Company",
                ["Plugins.Apollo.Manager.CustomerInstructions"] = "To create a Quote please click the Create Quote button, To create an Order on Credit click the Credit Order button, alternatively to purchase the products now click the required payment option",
                ["Plugins.Apollo.Manager.Quote.Button"] = "Create Quote",
                ["Plugins.Apollo.Manager.CreditOrder.Button"] = "Create Credit Order",

                ["Plugins.Apollo.Manager.Quote.Number"] = "Quote number",
                ["Plugins.Apollo.Manager.Quote.Processed"] = "Your quote has been successfully created!",
                ["Plugins.Apollo.Manager.QuoteDetails"] = "Click here for Quote Details",
                ["Plugins.Apollo.Manager.Quote.Details"] = "Quote Details",
                ["Plugins.Apollo.Manager.OrderStatus.Quote"] = "Quote",
                ["Plugins.Apollo.Manager.CreateOrder.Button"] = "Create Order",
                ["Plugins.Apollo.Manager.Quote.Date"] = "Quote Date",
                ["Plugins.Apollo.Manager.Quote.Total"] = "Quote Total",
                ["Plugins.Apollo.Manager.Quote.GetPDFQuote"] = "PDF Quote",
                ["Plugins.Apollo.Manager.Orders.NextStatus"] = "Next Status",
                ["Plugins.Apollo.Manager.Orders.PrevStatus"] = "Previous Status",

                ["Plugins.Apollo.Manager.CustomerOrders.CustomerName"] = "Customer Name:",

                ["Plugins.Apollo.Manager.Orders.PDFQuote"] = "Quote (PDF)",
                ["Plugins.Apollo.Manager.Orders.PDFOrder"] = "Order (PDF)",

                ["Plugins.Apollo.Manager.Orders.Backorder"] = "Backorder",
                ["Plugins.Apollo.Manager.Orders.Backorder.Paid"] = "You cannot Backorder Items on a Paid Order",
                ["Plugins.Apollo.Manager.Orders.Backorder.InventoryNote"] = "The quantity has been changed for backorder on order #{0}",
                ["Plugins.Apollo.Manager.Orders.Backorder.ToNote"] = "Order item {0} has been placed on Backorder for quantity {1} on Order {2}",
                ["Plugins.Apollo.Manager.Orders.Backorder.FromNote"] = "Order item {0} has been placed on Backorder for quantity {1} from Order {2}",

                ["Plugins.Apollo.Manager.Orders.InvoiceDue"] = "Invoice Due",

                ["Plugins.Apollo.Manager.Orders.DueNow"] = "Due Now",
                ["Plugins.Apollo.Manager.Orders.DueNow.Hint"] = "Select to display only the Orders now due for Payment",

                ["Plugins.Apollo.Manager.Orders.Approve"] = "Approve",
                ["Plugins.Apollo.Manager.Orders.UnApprove"] = "Unapprove",
                ["Plugins.Apollo.Manager.Orders.Approved.Date"] = "Approved On",
                ["Plugins.Apollo.Manager.Orders.Approved.Date.Hint"] = "The date this order was approved",

                ["Admin.Orders.Fields.PaymentMethodAdditionalFee"] = "Payment fee",
                ["Admin.Orders.Fields.CustomerIp"] = "Ip Address",

                ["Plugins.Apollo.Manager.Fields.Company"] = "Company Name",

                ["Plugins.Apollo.Manager.SelectList.None"] = "Please select",

                ["Plugins.Apollo.Manager.Fields.AdminComment"] = "AdminComment",
                ["Plugins.Apollo.Manager.Fields.AdminComment.Hint"] = "Please enter the administration comment",

                ["Plugins.Apollo.Manager.Fields.Description"] = "Description",
                ["Plugins.Apollo.Manager.Fields.Description.Hint"] = "Please enter the description for this item",

                ["Plugins.Apollo.Manager.Fields.Name"] = "Name",
                ["Plugins.Apollo.Manager.Fields.Name.Hint"] = "Please enter the Name",

                ["Plugins.Apollo.Manager.Fields.Period"] = "Period",
                ["Plugins.Apollo.Manager.Fields.Period.Hint"] = "Enter the Payement Period in days",

                ["Plugins.Apollo.Manager.Active"] = "Search Active Only",
                ["Plugins.Apollo.Manager.Fields.Active"] = "Active",
                ["Plugins.Apollo.Manager.Fields.Active.Hint"] = "Only items that are marked as Active will be displayed",

                ["Plugins.Apollo.Manager.SearchName"] = "Search Name",
                ["Plugins.Apollo.Manager.SearchName.Hint"] = "Enter the name or part name and click Search",

                ["Plugins.Apollo.Manager.Department.AddNew"] = "Add new Department",
                ["Plugins.Apollo.Manager.Department.Edit"] = "Edit Department",
                ["Plugins.Apollo.Manager.Department.BackToList"] = "Back to department list",
                ["Plugins.Apollo.Manager.Department.Updated"] = "The department has been updated successfully.",
                ["Plugins.Apollo.Manager.Department.Added"] = "The new department has been added successfully.",
                ["Plugins.Apollo.Manager.Department.Deleted"] = "The new department has been deleted successfully.",

                ["Activitylog.AddNewDepartment"] = "Add new Department",
                ["Activitylog.EditDepartment"] = "Edit Department",

                ["Plugins.Apollo.Manager.PaymentTerms.AddNew"] = "Add new Payment Terms",
                ["Plugins.Apollo.Manager.PaymentTerms.Edit"] = "Edit Payment Terms",
                ["Plugins.Apollo.Manager.PaymentTerms.BackToList"] = "Back to payment terms list",
                ["Plugins.Apollo.Manager.PaymentTerms.Updated"] = "The payment terms has been updated successfully.",
                ["Plugins.Apollo.Manager.PaymentTerms.Added"] = "The new payment terms has been added successfully.",
                ["Plugins.Apollo.Manager.PaymentTerms.Deleted"] = "The new payment terms has been deleted successfully.",

                ["Activitylog.AddNewPaymentTerms"] = "Add new PaymentTerms",
                ["Activitylog.EditPaymentTerms"] = "Edit PaymentTerms",

                ["Plugins.Apollo.Manager.Account.AddNew"] = "Add new Account",
                ["Plugins.Apollo.Manager.Account.Edit"] = "Edit Account",
                ["Plugins.Apollo.Manager.Account.BackToList"] = "Back to account list",
                ["Plugins.Apollo.Manager.Account.Updated"] = "The account has been updated successfully.",
                ["Plugins.Apollo.Manager.Account.Added"] = "The new account has been added successfully.",
                ["Plugins.Apollo.Manager.Account.Deleted"] = "The new account has been deleted successfully.",

                ["Activitylog.AddNewAccount"] = "Add new account",
                ["Activitylog.EditAccount"] = "Edit account",

                ["Plugins.Apollo.Manager.CompanyAttributes"] = "Company attributes",
                ["Plugins.Apollo.Manager.CompanyAttributes.Added"] = "The new attribute has been added successfully.",
                ["Plugins.Apollo.Manager.CompanyAttributes.AddNew"] = "Add a new company attribute",
                ["Plugins.Apollo.Manager.CompanyAttributes.BackToList"] = "back to company attribute list",

                ["Plugins.Apollo.Manager.CompanyAttributes.Deleted"] = "The attribute has been deleted successfully.",
                ["Plugins.Apollo.Manager.CompanyAttributes.Description"] = "If the default form fields are not enough for your needs, then you can manage additional company attributes below.",
                ["Plugins.Apollo.Manager.CompanyAttributes.EditAttributeDetails"] = "Edit company attribute details",
                ["Plugins.Apollo.Manager.CompanyAttributes.Fields.AttributeControlType"] = "Control type",
                ["Plugins.Apollo.Manager.CompanyAttributes.Fields.AttributeControlType.Hint"] = "Choose how to display your attribute values.",
                ["Plugins.Apollo.Manager.CompanyAttributes.Fields.DisplayOrder"] = "Display order",
                ["Plugins.Apollo.Manager.CompanyAttributes.Fields.DisplayOrder.Hint"] = "The company attribute display order. 1 represents the first item in the list.",
                ["Plugins.Apollo.Manager.CompanyAttributes.Fields.IsRequired"] = "Required",
                ["Plugins.Apollo.Manager.CompanyAttributes.Fields.IsRequired.Hint"] = "When an attribute is required, the company must choose an appropriate attribute value before they can continue.",
                ["Plugins.Apollo.Manager.CompanyAttributes.Fields.Name"] = "Name",
                ["Plugins.Apollo.Manager.CompanyAttributes.Fields.Name.Hint"] = "The name of the company attribute.",
                ["Plugins.Apollo.Manager.CompanyAttributes.Fields.Name.Required"] = "Please provide a name.",
                ["Plugins.Apollo.Manager.CompanyAttributes.Info"] = "Attribute info",
                ["Plugins.Apollo.Manager.CompanyAttributes.Updated"] = "The attribute has been updated successfully.",
                ["Plugins.Apollo.Manager.CompanyAttributes.Values"] = "Attribute values",
                ["Plugins.Apollo.Manager.CompanyAttributes.Values.AddNew"] = "Add a new company value",
                ["Plugins.Apollo.Manager.CompanyAttributes.Values.EditValueDetails"] = "Edit company value details",
                ["Plugins.Apollo.Manager.CompanyAttributes.Values.Fields.DisplayOrder"] = "Display order",
                ["Plugins.Apollo.Manager.CompanyAttributes.Values.Fields.DisplayOrder.Hint"] = "The display order of the attribute value. 1 represents the first item in attribute value list.",
                ["Plugins.Apollo.Manager.CompanyAttributes.Values.Fields.IsPreSelected"] = "Pre-selected",
                ["Plugins.Apollo.Manager.CompanyAttributes.Values.Fields.IsPreSelected.Hint"] = "Determines whether this attribute value is pre-selected for the company.",
                ["Plugins.Apollo.Manager.CompanyAttributes.Values.Fields.Name"] = "Name",
                ["Plugins.Apollo.Manager.CompanyAttributes.Values.Fields.Name.Hint"] = "The name of the company value.",
                ["Plugins.Apollo.Manager.CompanyAttributes.Values.Fields.Name.Required"] = "Please provide a name.",
                ["Plugins.Apollo.Manager.CompanyAttributes.Values.SaveBeforeEdit"] = "You need to save the company attribute before you can add values for this company attribute page.",

                ["Enums.Nop.Plugin.Apollo.Manager.Domain.Orders.CustomOrderStatus.Pending"] = "Pending",

                ["Enums.Nop.Plugin.Apollo.Manager.Domain.Orders.CustomOrderStatus.Processing"] = "Processing",
                ["Enums.Nop.Plugin.Apollo.Manager.Domain.Orders.CustomOrderStatus.Complete"] = "Complete",
                ["Enums.Nop.Plugin.Apollo.Manager.Domain.Orders.CustomOrderStatus.Cancelled"] = "Cancelled",
                ["Enums.Nop.Plugin.Apollo.Manager.Domain.Orders.CustomOrderStatus.Quote"] = "Quote",
                ["Enums.Nop.Core.Domain.Orders.OrderStatus.200"] = "Quote",
                ["Enums.Nop.Plugin.Apollo.Manager.Domain.Orders.CustomOrderStatus.Pick"] = "Pick",
                ["Enums.Nop.Core.Domain.Orders.OrderStatus.210"] = "Pick",
                ["Enums.Nop.Plugin.Apollo.Manager.Domain.Orders.CustomOrderStatus.Pack"] = "Pack",
                ["Enums.Nop.Core.Domain.Orders.OrderStatus.220"] = "Pack",
                ["Enums.Nop.Plugin.Apollo.Manager.Domain.Orders.CustomOrderStatus.PendingPickup"] = "Pending Pickup",
                ["Enums.Nop.Core.Domain.Orders.OrderStatus.230"] = "Pending Pickup",
                ["Enums.Nop.Plugin.Apollo.Manager.Domain.Orders.CustomOrderStatus.PendingDispatch"] = "Pending Dispatch",
                ["Enums.Nop.Core.Domain.Orders.OrderStatus.240"] = "Pending Dispatch",
                ["Enums.Nop.Plugin.Apollo.Manager.Domain.Orders.CustomOrderStatus.Dispatch"] = "Dispatch",
                ["Enums.Nop.Core.Domain.Orders.OrderStatus.250"] = "Dispatch",
                ["Enums.Nop.Plugin.Apollo.Manager.Domain.Orders.CustomOrderStatus.OnHold"] = "On Hold",
                ["Enums.Nop.Core.Domain.Orders.OrderStatus.260"] = "On Hold",
                ["Enums.Nop.Plugin.Apollo.Manager.Domain.Orders.CustomOrderStatus.NewBackorder"] = "New Backorder",
                ["Enums.Nop.Core.Domain.Orders.OrderStatus.270"] = "New Backorder",
                ["Enums.Nop.Plugin.Apollo.Manager.Domain.Orders.CustomOrderStatus.Backorder"] = "Backorder",
                ["Enums.Nop.Core.Domain.Orders.OrderStatus.280"] = "Backorder",

                ["Plugins.Apollo.Manager.Pdf.Orders"] = "Print PDF Orders (selected)",
                ["Plugins.Apollo.Manager.Pdf.Invoice"] = "Invoice",
                ["Plugins.Apollo.Manager.Pdf.Order"] = "Order",
                ["Plugins.Apollo.Manager.Pdf.Quote"] = "Quote",
                ["Plugins.Apollo.Manager.Pdf.DocumentNumber"] = "number: {0}",
                ["Plugins.Apollo.Manager.Pdf.CompanyName"] = "Company Name: {0}",
                ["Plugins.Apollo.Manager.Pdf.OrderCreated"] = "Order Created: {0}",
                ["Plugins.Apollo.Manager.Pdf.OrderInvoiced"] = "Invoiced: {0}",
                ["Plugins.Apollo.Manager.Pdf.InvoiceDue"] = "Due: {0}",
                ["Plugins.Apollo.Manager.Pdf.InvoiceDueNow"] = "Invoice: Due Now",

                ["Plugins.Apollo.Manager.Pdf.Address"] = "Address: {0}",
                ["Plugins.Apollo.Manager.Pdf.Address2"] = "Address 2: {0}",
                ["Plugins.Apollo.Manager.Pdf.BillingInformation"] = "Billing Information:",
                ["Plugins.Apollo.Manager.Pdf.Company"] = "Company: {0}",

                ["Plugins.Apollo.Manager.Pdf.Discount"] = "Discount:",
                ["Plugins.Apollo.Manager.Pdf.Fax"] = "Fax: { 0}",
                ["Plugins.Apollo.Manager.Pdf.FileName"] = "order ",
                ["Plugins.Apollo.Manager.Pdf.GiftCardInfo"] = "Gift card({0}):",
                ["Plugins.Apollo.Manager.Pdf.Name"] = "Name: {0}",
                ["Plugins.Apollo.Manager.Pdf.Order#"] = "Order# {0}",
                ["Plugins.Apollo.Manager.Pdf.OrderDate"] = "Date: {0}",
                ["Plugins.Apollo.Manager.Pdf.OrderNotes"] = "Order notes:",
                ["Plugins.Apollo.Manager.Pdf.OrderNotes.CreatedOn"] = "Created on",
                ["Plugins.Apollo.Manager.Pdf.OrderNotes.Note"] = "Note",
                ["Plugins.Apollo.Manager.Pdf.OrderTotal"] = "Order total:",
                ["Plugins.Apollo.Manager.Pdf.PaymentMethod"] = "Payment method: {0}",
                ["Plugins.Apollo.Manager.Pdf.PaymentMethodAdditionalFee"] = "Payment Method Additional Fee:",
                ["Plugins.Apollo.Manager.Pdf.Phone"] = "Phone: {0}",
                ["Plugins.Apollo.Manager.Pdf.Pickup"] = "Pickup point:",
                ["Plugins.Apollo.Manager.Pdf.OrderItems"] = "Order Items",
                ["Plugins.Apollo.Manager.Pdf.ProductName"] = "Name",
                ["Plugins.Apollo.Manager.Pdf.ProductPrice"] = "Price",
                ["Plugins.Apollo.Manager.Pdf.ProductQuantity"] = "Qty",
                ["Plugins.Apollo.Manager.Pdf.ProductTotal"] = "Total",
                ["Plugins.Apollo.Manager.Pdf.RewardPoints"] = "{0} reward points:",
                ["Plugins.Apollo.Manager.Pdf.Shipping"] = "Shipping:",
                ["Plugins.Apollo.Manager.Pdf.ShippingInformation"] = "Shipping Information:",
                ["Plugins.Apollo.Manager.Pdf.ShippingMethod"] = "Shipping method: {0}",
                ["Plugins.Apollo.Manager.Pdf.SKU"] = "SKU",
                ["Plugins.Apollo.Manager.Pdf.Sub-Total"] = "Sub-total:",
                ["Plugins.Apollo.Manager.Pdf.Tax"] = "Tax:",
                ["Plugins.Apollo.Manager.Pdf.TaxRate"] = "Tax {0}%",
                ["Plugins.Apollo.Manager.Pdf.VATNumber"] = "VAT number: {0}",
                ["Plugins.Apollo.Manager.Pdf.VendorName"] = "Vendor name",

                ["Plugins.Apollo.Manager.CategoryCustomerRoles"] = "Category Customer Roles",

                ["Admin.Orders.List.GoDirectlyToNumber"] = "Search PO or Go to order #",
                ["Admin.Orders.List.GoDirectlyToNumber.Hint"] = "Enter the order PO number and click Search or Enter the Order Number and click Go",

            };



            if (install)
            {
                //add or update locales

                await _localizationService.AddOrUpdateLocaleResourceAsync(resourcesList);

            }
            else
            {
                foreach (var item in resourcesList)
                    await _localizationService.DeleteLocaleResourceAsync(item.Key);
            }
        }

        public virtual async Task InstallMessageTemaplatesAsync(bool install)
        {

            var eaGeneral = _emailAccountRepository.Table.FirstOrDefault();
            if (eaGeneral == null)
                throw new Exception("Default email account cannot be loaded");

            var messageTemplates = new List<MessageTemplate>
            {
                new MessageTemplate
                {
                    Name = "ApolloManager.OrderShippmentCreated.VendorNotification",
                    Subject = "%Store.Name%. Your Order shippment has been created",
                    Body = $"<p>{Environment.NewLine}<a href=\"%Store.URL%\">%Store.Name%</a>{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}Hello %Order.CustomerFullName%,{Environment.NewLine}<br />{Environment.NewLine}Thanks for buying from <a href=\"%Store.URL%\">%Store.Name%</a>. Below is the summary of the order.{Environment.NewLine}Your order has ben approved for payment - To make payment click this link <a href=\"%Store.URL%plugins/multisafepay/deferredpayment/%Order.OrderNumber%\">Make Payment</a>{ Environment.NewLine }<br />{Environment.NewLine}<br />{Environment.NewLine}Order Number: %Order.OrderNumber%{Environment.NewLine}<br />{Environment.NewLine}Order Details: <a target=\"_blank\" href=\"%Order.OrderURLForCustomer%\">%Order.OrderURLForCustomer%</a>{Environment.NewLine}<br />{Environment.NewLine}Date Ordered: %Order.CreatedOn%{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}Billing Address{Environment.NewLine}<br />{Environment.NewLine}%Order.BillingFirstName% %Order.BillingLastName%{Environment.NewLine}<br />{Environment.NewLine}%Order.BillingAddress1%{Environment.NewLine}<br />{Environment.NewLine}%Order.BillingCity% %Order.BillingZipPostalCode%{Environment.NewLine}<br />{Environment.NewLine}%Order.BillingStateProvince% %Order.BillingCountry%{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}%if (%Order.Shippable%) Shipping Address{Environment.NewLine}<br />{Environment.NewLine}%Order.ShippingFirstName% %Order.ShippingLastName%{Environment.NewLine}<br />{Environment.NewLine}%Order.ShippingAddress1%{Environment.NewLine}<br />{Environment.NewLine}%Order.ShippingCity% %Order.ShippingZipPostalCode%{Environment.NewLine}<br />{Environment.NewLine}%Order.ShippingStateProvince% %Order.ShippingCountry%{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}Shipping Method: %Order.ShippingMethod%{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine} endif% %Order.Product(s)%{Environment.NewLine}</p>{Environment.NewLine}",
                    IsActive = true,
                    EmailAccountId = eaGeneral.Id
                }
            };

            if (install)
                await _messageTemplateRepository.InsertAsync(messageTemplates);
            else
            {
                var template = _messageTemplateRepository.Table.FirstOrDefault(pt => pt.Name == "ApolloManager.OrderShippmentCreated.VendorNotification");
                if (template != null)
                    await _messageTemplateRepository.DeleteAsync(template);
            }
        }

        public virtual async Task InstallCompanyAttributesAsync(bool install)
        {

            if (install)
            {
                //Industry

                var attribute1 = _companyAttributeRepository.Table.FirstOrDefault(ca => ca.Name == "Industry");
                if (attribute1 == null)
                {
                    attribute1 = new CompanyAttribute
                    {
                        Name = "Industry",
                        AttributeControlTypeId = 3,
                        DisplayOrder = 1,
                    };

                    await InsertInstallationDataAsync(attribute1);

                    string[] attributeList1 = { "Agriculture", "Automotive", "Building", "Chemical", "Computer & IT", "Construction",
                            "Consumer Electronics", "Education", "Electric Power", "Food and Commodities", "General Manufacturing",
                            "Healthcare", "Logistics", "Machine Manufacturing", "Marine & Offshore", "Medical", "Mining Oil & Gas",
                            "Pharmaceutical", "Plastics", "Professional Services", "Public/Govt.Bodies", "Public/Govt.Agencies", "Pulp & Paper",
                            "Rail & Transport", "Recycling", "Renewable Energy & Solar", "Steel & Wood Fabrication", "Telecommunications",
                            "Water & Wastewater", "Other"
                    };

                    foreach (var av in attributeList1)
                    {
                        var attributeValue = new CompanyAttributeValue
                        {
                            CompanyAttributeId = attribute1.Id,
                            Name = av,
                            DisplayOrder = 1
                        };

                        await InsertInstallationDataAsync(attributeValue);
                    }
                }

                //Interests

                var attribute2 = _companyAttributeRepository.Table.FirstOrDefault(ca => ca.Name == "Interests");
                if (attribute2 == null)
                {

                    attribute2 = new CompanyAttribute
                    {
                        Name = "Interests",
                        AttributeControlTypeId = 3,
                        DisplayOrder = 2,
                    };

                    await InsertInstallationDataAsync(attribute2);

                    string[] attributeList2 = { "Collaborative Robots", "Control", "Safety", "Service", "Spares", "Mobile Robots",
                                "Vision", "Sensing", "Industrial Robots", "Motion", "Components", "Other"
                        };

                    foreach (var av in attributeList2)
                    {
                        var attributeValue = new CompanyAttributeValue
                        {
                            CompanyAttributeId = attribute2.Id,
                            Name = av,
                            DisplayOrder = 1
                        };

                        await InsertInstallationDataAsync(attributeValue);
                    }
                }

                await _cacheManager.ClearAsync();
            }
            else
            {
                
            }
        }

        #endregion

    }
}
