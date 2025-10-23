using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Domain.Blogs;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Forums;
using Nop.Core.Domain.News;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Polls;
using Nop.Core.Domain.Shipping;
using Nop.Core.Domain.Tax;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Services.Common;
using Nop.Services.Localization;
using Nop.Services.Customers;

using Nop.Plugin.Apollo.Integrator.Domain;
using Nop.Plugin.Apollo.Manager.Domain.Company;
using Nop.Plugin.Apollo.Manager.Domain.Accounts;

namespace Nop.Plugin.Apollo.Manager.Services
{
    /// <summary>
    /// Customer service
    /// </summary>
    public partial class CompanyService : ICompanyService
    {

        #region Fields

        private readonly CustomerSettings _customerSettings;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly INopDataProvider _dataProvider;
        private readonly IRepository<Address> _customerAddressRepository;
        private readonly IRepository<BlogComment> _blogCommentRepository;
        private readonly IRepository<Customer> _customerRepository;
        private readonly IRepository<CustomerAddressMapping> _customerAddressMappingRepository;
        private readonly IRepository<CustomerCustomerRoleMapping> _customerCustomerRoleMappingRepository;
        private readonly IRepository<CustomerPassword> _customerPasswordRepository;
        private readonly IRepository<CustomerRole> _customerRoleRepository;
        private readonly IRepository<ForumPost> _forumPostRepository;
        private readonly IRepository<ForumTopic> _forumTopicRepository;
        private readonly IRepository<GenericAttribute> _gaRepository;
        private readonly IRepository<NewsComment> _newsCommentRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<ProductReview> _productReviewRepository;
        private readonly IRepository<ProductReviewHelpfulness> _productReviewHelpfulnessRepository;
        private readonly IRepository<PollVotingRecord> _pollVotingRecordRepository;
        private readonly IRepository<ShoppingCartItem> _shoppingCartRepository;
        private readonly IRepository<Transaction> _transactionRepository;
        private readonly IStaticCacheManager _staticCacheManager;
        private readonly IStoreContext _storeContext;
        private readonly ShoppingCartSettings _shoppingCartSettings;
        private readonly IRepository<EntityGroup> _entityGroupRepository;
        private readonly IEntityGroupService _entityGroupService;

        #endregion

        #region Ctor

        public CompanyService(CustomerSettings customerSettings,
            IGenericAttributeService genericAttributeService,
            INopDataProvider dataProvider,
            IRepository<Address> customerAddressRepository,
            IRepository<BlogComment> blogCommentRepository,
            IRepository<Customer> customerRepository,
            IRepository<CustomerAddressMapping> customerAddressMappingRepository,
            IRepository<CustomerCustomerRoleMapping> customerCustomerRoleMappingRepository,
            IRepository<CustomerPassword> customerPasswordRepository,
            IRepository<CustomerRole> customerRoleRepository,
            IRepository<ForumPost> forumPostRepository,
            IRepository<ForumTopic> forumTopicRepository,
            IRepository<GenericAttribute> gaRepository,
            IRepository<NewsComment> newsCommentRepository,
            IRepository<Order> orderRepository,
            IRepository<ProductReview> productReviewRepository,
            IRepository<ProductReviewHelpfulness> productReviewHelpfulnessRepository,
            IRepository<PollVotingRecord> pollVotingRecordRepository,
            IRepository<ShoppingCartItem> shoppingCartRepository,
            IRepository<Transaction> transactionRepository,
            IStaticCacheManager staticCacheManager,
            IStoreContext storeContext,
            ShoppingCartSettings shoppingCartSettings,
            IRepository<EntityGroup> entityGroupRepository,
            IEntityGroupService entityGroupService)
        {
            _customerSettings = customerSettings;
            _genericAttributeService = genericAttributeService;
            _dataProvider = dataProvider;
            _customerAddressRepository = customerAddressRepository;
            _blogCommentRepository = blogCommentRepository;
            _customerRepository = customerRepository;
            _customerAddressMappingRepository = customerAddressMappingRepository;
            _customerCustomerRoleMappingRepository = customerCustomerRoleMappingRepository;
            _customerPasswordRepository = customerPasswordRepository;
            _customerRoleRepository = customerRoleRepository;
            _forumPostRepository = forumPostRepository;
            _forumTopicRepository = forumTopicRepository;
            _gaRepository = gaRepository;
            _newsCommentRepository = newsCommentRepository;
            _orderRepository = orderRepository;
            _productReviewRepository = productReviewRepository;
            _productReviewHelpfulnessRepository = productReviewHelpfulnessRepository;
            _pollVotingRecordRepository = pollVotingRecordRepository;
            _shoppingCartRepository = shoppingCartRepository;
            _transactionRepository = transactionRepository;
            _staticCacheManager = staticCacheManager;
            _storeContext = storeContext;
            _shoppingCartSettings = shoppingCartSettings;
            _entityGroupRepository = entityGroupRepository;
            _entityGroupService = entityGroupService;
        }

        #endregion

        #region Utility

        /// <summary>
        /// Gets all valid customer roles
        /// </summary>
        /// <param name="showHidden">A value indicating whether to show hidden records</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The result list contains the customer roles
        /// </returns>
        public virtual IList<CustomerRole> GetAllCustomerRolesAsync(bool showHidden = false)
        {

            var customerRoleList = "Registered,Vendors";

            var query = from cr in _customerRoleRepository.Table
                        orderby cr.Name
                        where showHidden || cr.Active &&
                             customerRoleList.Contains(cr.Name)
                        select cr;

            var customerRoles = query.ToList();

            return customerRoles;
        }

        /// <summary>
        /// Gets the company customer scope
        /// </summary>
        /// <param name="showHidden">A value indicating whether to show hidden records</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The result contains the comapny
        /// </returns>
        public virtual async Task<Customer> GetActiveCompanyScopeAsync(Customer customer)
        {
            var companyId = await _entityGroupService.GetActiveCompanyScopeAsync(customer);
            var company = await _customerRepository.GetByIdAsync(companyId);
            return company;
        }

        #endregion

        #region Methods

        #region Companies

        /// <summary>
        /// Gets all customers
        /// </summary>
        /// <param name="createdFromUtc">Created date from (UTC); null to load all records</param>
        /// <param name="createdToUtc">Created date to (UTC); null to load all records</param>
        /// <param name="affiliateId">Affiliate identifier</param>
        /// <param name="vendorId">Vendor identifier</param>
        /// <param name="customerRoleIds">A list of customer role identifiers to filter by (at least one match); pass null or empty list in order to load all customers; </param>
        /// <param name="email">Email; null to load all customers</param>
        /// <param name="username">Username; null to load all customers</param>
        /// <param name="firstName">First name; null to load all customers</param>
        /// <param name="lastName">Last name; null to load all customers</param>
        /// <param name="company">Company; null to load all customers</param>
        /// <param name="phone">Phone; null to load all customers</param>
        /// <param name="zipPostalCode">Phone; null to load all customers</param>
        /// <param name="ipAddress">IP address; null to load all customers</param>
        /// <param name="orderId">Order identifier</param>        
        /// <param name="paymentId">Payment identifier</param>        
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="getOnlyTotalCount">A value in indicating whether you want to load only total number of records. Set to "true" if you don't want to load data from database</param>
        /// <param name="searchCustomers">Set to "true" if you want to load customers</param>
        /// <param name="searchActive">Set to "true" if you want to search only active companies</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the customers
        /// </returns>
        public virtual async Task<IPagedList<Customer>> GetAllCompaniesAsync(DateTime? createdFromUtc = null, DateTime? createdToUtc = null,
            int affiliateId = 0, int vendorId = 0, int[] customerRoleIds = null,
            string email = null, string username = null, string firstName = null, string lastName = null,
            string company = null, string phone = null, string zipPostalCode = null, string ipAddress = null,
            int orderId = 0, int paymentId = 0,
            int pageIndex = 0, int pageSize = int.MaxValue, bool getOnlyTotalCount = false,
            bool searchCustomers = false, bool searchActive = true)
        {
            var customers = await _customerRepository.GetAllPagedAsync(query =>
            {
                query = query.Where(c => searchActive == c.Active);

                if (orderId != 0)
                {
                    query = (from c in query
                             join o in _orderRepository.Table on c.Id equals o.CustomerId
                             where o.Id == orderId
                             select c).Distinct();
                }
                else if (paymentId != 0)
                {
                    query = (from c in query
                             join o in _orderRepository.Table on c.Id equals o.CustomerId
                             join t in _transactionRepository.Table on o.Id equals t.OrderId
                             where t.PaymentId == paymentId
                             select c).Distinct();
                }
                else
                {

                    if (createdFromUtc.HasValue)
                        query = query.Where(c => createdFromUtc.Value <= c.CreatedOnUtc);
                    if (createdToUtc.HasValue)
                        query = query.Where(c => createdToUtc.Value >= c.CreatedOnUtc);
                    if (affiliateId > 0)
                        query = query.Where(c => affiliateId == c.AffiliateId);
                    if (vendorId > 0)
                        query = query.Where(c => vendorId == c.VendorId);

                    query = query.Where(c => !c.Deleted);

                    if (customerRoleIds != null && customerRoleIds.Length > 0)
                    {
                        query = query.Join(_customerCustomerRoleMappingRepository.Table, x => x.Id, y => y.CustomerId,
                                (x, y) => new { Customer = x, Mapping = y })
                            .Where(z => customerRoleIds.Contains(z.Mapping.CustomerRoleId))
                            .Select(z => z.Customer)
                            .Distinct();
                    }

                    if (!string.IsNullOrWhiteSpace(email))
                        query = query.Where(c => c.Email.Contains(email));
                    if (!string.IsNullOrWhiteSpace(username))
                        query = query.Where(c => c.Username.Contains(username));
                    if (!string.IsNullOrWhiteSpace(firstName))
                        query = query.Where(c => c.FirstName.Contains(firstName));
                    if (!string.IsNullOrWhiteSpace(lastName))
                        query = query.Where(c => c.LastName.Contains(lastName));
                    if (!string.IsNullOrWhiteSpace(company))
                        query = query.Where(c => c.Company.Contains(company));
                    if (!string.IsNullOrWhiteSpace(phone))
                        query = query.Where(c => c.Phone.Contains(phone));
                    if (!string.IsNullOrWhiteSpace(zipPostalCode))
                        query = query.Where(c => c.ZipPostalCode.Contains(zipPostalCode));

                    //search by IpAddress
                    if (!string.IsNullOrWhiteSpace(ipAddress) && CommonHelper.IsValidIpAddress(ipAddress))
                    {
                        query = query.Where(w => w.LastIpAddress == ipAddress);
                    }

                    int selectedCustomerId = _entityGroupService.GetActiveCustomerScopeAsync().Result;
                    int selectedGroupCustomerId = _entityGroupService.GetActiveGroupCustomerScopeAsync().Result;

                    int searchCustomerId = 0;
                    if (selectedGroupCustomerId != 0)
                        searchCustomerId = selectedGroupCustomerId;
                    else
                        searchCustomerId = selectedCustomerId;

                    if (!searchCustomers)
                    {
                        query = (from c in query
                                 join eg in _entityGroupRepository.Table on c.Id equals eg.CustomerId
                                 where (searchCustomerId == 0 ||
                                       (searchCustomerId != 0 && eg.CustomerId == searchCustomerId)) &&
                                       eg.Key.Contains("CustomerGroup")
                                 select c);
                    }
                }

                query = query.OrderByDescending(c => c.CreatedOnUtc);

                return query;

            }, pageIndex, pageSize, getOnlyTotalCount);

            return customers;
        }

        /// <summary>
        /// Delete a company
        /// </summary>
        /// <param name="customer">Customer</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task DeleteCompanyAsync(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            if (customer.IsSystemAccount)
                throw new NopException($"System customer account ({customer.SystemName}) could not be deleted");

            customer.Deleted = true;

            if (_customerSettings.SuffixDeletedCustomers)
            {
                if (!string.IsNullOrEmpty(customer.Email))
                    customer.Email += "-DELETED";
                if (!string.IsNullOrEmpty(customer.Username))
                    customer.Username += "-DELETED";
            }

            await _customerRepository.UpdateAsync(customer, false);
            await _customerRepository.DeleteAsync(customer);
        }

        /// <summary>
        /// Insert a company
        /// </summary>
        /// <param name="customer">Customer</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task InsertCompanyAsync(Customer customer)
        {
            await _customerRepository.InsertAsync(customer);

            await _staticCacheManager.RemoveByPrefixAsync(ApolloManagerDefaults.CompaniesByPatternKey);

            //Update entity groups
            await _entityGroupService.CreateOrUpdateEntityGroupingAsync<Customer>(customer, customer.Id, false);
        }

        /// <summary>
        /// Updates the company
        /// </summary>
        /// <param name="customer">Customer</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task UpdateCompanyAsync(Customer customer)
        {
            await _customerRepository.UpdateAsync(customer);

            await _staticCacheManager.RemoveByPrefixAsync(ApolloManagerDefaults.CompaniesByPatternKey);

            //Update entity groups
            await _entityGroupService.CreateOrUpdateEntityGroupingAsync<Customer>(customer, customer.Id, false);
        }

         /// <summary>
        /// Get company full name
        /// </summary>
        /// <param name="customer">Customer</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the customer full name
        /// </returns>
        public virtual async Task<string> GetCompanyFullNameAsync(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            var firstName = customer.FirstName;
            var lastName = customer.LastName;

            var fullName = string.Empty;
            if (!string.IsNullOrWhiteSpace(firstName) && !string.IsNullOrWhiteSpace(lastName))
                fullName = $"{firstName} {lastName}";
            else
            {
                if (!string.IsNullOrWhiteSpace(firstName))
                    fullName = firstName;

                if (!string.IsNullOrWhiteSpace(lastName))
                    fullName = lastName;
            }

            return fullName;
        }

        #endregion

        #region Employees

        /// <summary>
        /// Gets all companies
        /// </summary>
        /// <param name="createdFromUtc">Created date from (UTC); null to load all records</param>
        /// <param name="createdToUtc">Created date to (UTC); null to load all records</param>
        /// <param name="affiliateId">Affiliate identifier</param>
        /// <param name="vendorId">Vendor identifier</param>
        /// <param name="customerRoleIds">A list of customer role identifiers to filter by (at least one match); pass null or empty list in order to load all customers; </param>
        /// <param name="email">Email; null to load all customers</param>
        /// <param name="username">Username; null to load all customers</param>
        /// <param name="firstName">First name; null to load all customers</param>
        /// <param name="lastName">Last name; null to load all customers</param>
        /// <param name="company">Company; null to load all customers</param>
        /// <param name="phone">Phone; null to load all customers</param>
        /// <param name="zipPostalCode">Phone; null to load all customers</param>
        /// <param name="ipAddress">IP address; null to load all customers</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="getOnlyTotalCount">A value in indicating whether you want to load only total number of records. Set to "true" if you don't want to load data from database</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the customers
        /// </returns>
        public virtual async Task<IPagedList<Customer>> GetAllEmployeesAsync(DateTime? createdFromUtc = null, DateTime? createdToUtc = null,
            int affiliateId = 0, int vendorId = 0, int[] customerRoleIds = null,
            string email = null, string username = null, string firstName = null, string lastName = null,
            string company = null, string phone = null, string zipPostalCode = null, string ipAddress = null,
            int pageIndex = 0, int pageSize = int.MaxValue, bool getOnlyTotalCount = false)
        {

            var customers = await _customerRepository.GetAllPagedAsync(query =>
            {
                if (createdFromUtc.HasValue)
                    query = query.Where(c => createdFromUtc.Value <= c.CreatedOnUtc);
                if (createdToUtc.HasValue)
                    query = query.Where(c => createdToUtc.Value >= c.CreatedOnUtc);
                if (affiliateId > 0)
                    query = query.Where(c => affiliateId == c.AffiliateId);
                if (vendorId > 0)
                    query = query.Where(c => vendorId == c.VendorId);

                query = query.Where(c => !c.Deleted);

                if (customerRoleIds != null && customerRoleIds.Length > 0)
                {
                    query = query.Join(_customerCustomerRoleMappingRepository.Table, x => x.Id, y => y.CustomerId,
                            (x, y) => new { Customer = x, Mapping = y })
                        .Where(z => customerRoleIds.Contains(z.Mapping.CustomerRoleId))
                        .Select(z => z.Customer)
                        .Distinct();
                }

                if (!string.IsNullOrWhiteSpace(email))
                    query = query.Where(c => c.Email.Contains(email));
                if (!string.IsNullOrWhiteSpace(username))
                    query = query.Where(c => c.Username.Contains(username));
                if (!string.IsNullOrWhiteSpace(firstName))
                    query = query.Where(c => c.FirstName.Contains(firstName));
                if (!string.IsNullOrWhiteSpace(lastName))
                    query = query.Where(c => c.LastName.Contains(lastName));
                if (!string.IsNullOrWhiteSpace(company))
                    query = query.Where(c => c.Company.Contains(company));
                if (!string.IsNullOrWhiteSpace(phone))
                    query = query.Where(c => c.Phone.Contains(phone));
                if (!string.IsNullOrWhiteSpace(zipPostalCode))
                    query = query.Where(c => c.ZipPostalCode.Contains(zipPostalCode));

                //search by IpAddress
                if (!string.IsNullOrWhiteSpace(ipAddress) && CommonHelper.IsValidIpAddress(ipAddress))
                {
                    query = query.Where(w => w.LastIpAddress == ipAddress);
                }

                int searchCustomerId = 0;
                int selectedCustomerId = _entityGroupService.GetActiveCustomerScopeAsync().Result;
                int selectedGroupCustomerId = _entityGroupService.GetActiveGroupCustomerScopeAsync().Result;

                if (selectedGroupCustomerId != 0)
                    searchCustomerId = selectedGroupCustomerId;
                else
                    searchCustomerId = selectedCustomerId;

                query = (from c in query
                         join eg in _entityGroupRepository.Table on c.Id equals eg.EntityId
                         where (eg.CustomerId == searchCustomerId) &&
                                eg.KeyGroup.Contains("Customer") &&
                                eg.Key.Contains("Member")
                         select c);

                query = query.OrderByDescending(c => c.CreatedOnUtc);

                return query;
            }, pageIndex, pageSize, getOnlyTotalCount);

            return customers;
        }

        /// <summary>
        /// Insert a company
        /// </summary>
        /// <param name="customer">Customer</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task InsertEmployeeAsync(Customer customer)
        {
            await _customerRepository.InsertAsync(customer);

            await _staticCacheManager.RemoveByPrefixAsync(ApolloManagerDefaults.CompaniesByPatternKey);

            //Update entity groups
            await _entityGroupService.CreateOrUpdateEntityGroupingAsync<Customer>(customer);
        }

        /// <summary>
        /// Updates the company
        /// </summary>
        /// <param name="customer">Customer</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task UpdateEmployeeAsync(Customer customer)
        {
            await _customerRepository.UpdateAsync(customer);

            await _staticCacheManager.RemoveByPrefixAsync(ApolloManagerDefaults.CompaniesByPatternKey);

            //Update entity groups
            await _entityGroupService.CreateOrUpdateEntityGroupingAsync<Customer>(customer);
        }

        /// <summary>
        /// Delete a company
        /// </summary>
        /// <param name="customer">Customer</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task DeleteEmployeeAsync(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            if (customer.IsSystemAccount)
                throw new NopException($"System customer account ({customer.SystemName}) could not be deleted");

            customer.Deleted = true;

            if (_customerSettings.SuffixDeletedCustomers)
            {
                if (!string.IsNullOrEmpty(customer.Email))
                    customer.Email += "-DELETED";
                if (!string.IsNullOrEmpty(customer.Username))
                    customer.Username += "-DELETED";
            }

            await _customerRepository.UpdateAsync(customer, false);
            await _customerRepository.DeleteAsync(customer);
        }

        /// <summary>
        /// Get company full name
        /// </summary>
        /// <param name="customer">Customer</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the customer full name
        /// </returns>
        public virtual string GetEmployeeFullNameAsync(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            var firstName = customer.FirstName;
            var lastName = customer.LastName;

            var fullName = string.Empty;
            if (!string.IsNullOrWhiteSpace(firstName) && !string.IsNullOrWhiteSpace(lastName))
                fullName = $"{firstName} {lastName}";
            else
            {
                if (!string.IsNullOrWhiteSpace(firstName))
                    fullName = firstName;

                if (!string.IsNullOrWhiteSpace(lastName))
                    fullName = lastName;
            }

            return fullName;
        }

        #endregion

        #endregion

    }
}