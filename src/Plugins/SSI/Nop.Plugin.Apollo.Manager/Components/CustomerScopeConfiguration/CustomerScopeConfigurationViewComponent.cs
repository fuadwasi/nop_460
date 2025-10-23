using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Services.Common;
using Nop.Web.Areas.Admin.Factories;
using Nop.Web.Framework.Components;

using Nop.Core.Domain.Customers;
using Nop.Services.Customers;
using Nop.Web.Areas.Admin.Models.Customers;
using Nop.Web.Areas.Admin.Infrastructure.Mapper.Extensions;

using Nop.Plugin.Apollo.Manager.Services;
using Nop.Plugin.Apollo.Integrator;
using Nop.Plugin.Apollo.Integrator.Models.EntityGroup;
using Nop.Core.Domain.Security;
using Nop.Services.Security;

namespace Nop.Plugin.Apollo.Manager.Components
{
    /// <summary>
    /// Represents a view component that displays the store scope configuration
    /// </summary>
    public class CustomerScopeConfigurationViewComponent : NopViewComponent
    {

        #region Fields

        private readonly ISettingModelFactory _settingModelFactory;
        private readonly ICustomerService _customerService;
        private readonly IEntityGroupService _entityGroupService;
        private readonly IWorkContext _workContext;
        private readonly IStoreContext _storeContext;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IPermissionService _permissionService;

        SystemHelper _systemHelper = new SystemHelper();

        #endregion

        #region Ctor

        public CustomerScopeConfigurationViewComponent(ISettingModelFactory settingModelFactory,
            ICustomerService customerService,
            IEntityGroupService entityGroupService,
            IWorkContext workContext,
            IStoreContext storeContext,
            IGenericAttributeService genericAttributeService,
            IPermissionService permissionService)
        {
            _settingModelFactory = settingModelFactory;
            _customerService = customerService;
            _entityGroupService = entityGroupService;
            _workContext = workContext;
            _storeContext = storeContext;
            _genericAttributeService = genericAttributeService;
            _permissionService = permissionService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Invoke view component
        /// </summary>
        /// <returns>View component result</returns>
        public async Task<IViewComponentResult> InvokeAsync()
        {
            //prepare model
            var model = await PrepareCustomerScopeConfigurationModelAsync();
            
            return View("~/Plugins/SSI.Apollo.Manager/Views/Shared/CustomerScopeConfiguration/Default.cshtml", model);    
        }

        /// <summary>
        /// Prepare store scope configuration model
        /// </summary>
        /// <returns>Store scope configuration model</returns>
        public async virtual Task<CustomerScopeConfigurationModel> PrepareCustomerScopeConfigurationModelAsync()
        {
            var storeId = await _entityGroupService.GetActiveStoreScopeConfiguration();
            var customer = await _workContext.GetCurrentCustomerAsync();
            var allCustomers = await _entityGroupService.GetActiveCustomerListAsync();

            PermissionRecord acesss = _systemHelper.GetAccessPermission(SystemHelper.AccessMode.Supervisor);
            bool isSupervisor = await _permissionService.AuthorizeAsync(acesss);

            var model = new CustomerScopeConfigurationModel();

            if (allCustomers.Count() != 0)
            {

                int customerId = 0;
                int groupCustomerId = 0, searchCustomerId = 0;
                var customerGroups = new List<CustomerList>();

                int selectedCustomerId = await _entityGroupService.GetActiveCustomerScopeAsync();
                int selectedGroupCustomerId = await _entityGroupService.GetActiveGroupCustomerScopeAsync();

                if (selectedGroupCustomerId != 0)
                    searchCustomerId = selectedGroupCustomerId;
                else
                    searchCustomerId = selectedCustomerId;

                var searchCustomer = await _customerService.GetCustomerByIdAsync(searchCustomerId);
                if (searchCustomer != null)
                {
                    var entityGroup = _entityGroupService.GetAllEntityGroups("EntityGroup", 0, "CustomerGroup", "0", storeId, searchCustomerId).FirstOrDefault();
                    if (entityGroup != null)
                    {
                        var entitryGroups = await _entityGroupService.GetEntityGroupMembersAsync(entityGroup);
                        foreach (var eg in entitryGroups)
                        {
                            customer = await _customerService.GetCustomerByIdAsync(eg.EntityId);
                            if (customer != null && !customer.Deleted)
                            {
                                groupCustomerId = searchCustomerId;

                                var companyName = await _entityGroupService.GetCompanyNameForCustomerAsync(customer);
                                customerGroups.Add(new CustomerList
                                {
                                    CustomerId = customer.Id,
                                    //EntityName = companyName + " : " + await _entityGroupService.GetEmployeeNameAsync(customer)
                                    EntityName = await _entityGroupService.GetEmployeeNameAsync(customer)
                                });
                            }
                        }
                    }
                }

                model = new CustomerScopeConfigurationModel
                {
                    IsSupervisor = isSupervisor,
                    Customers = allCustomers,
                    CustomerGroupMembers = customerGroups,
                    CustomerId = searchCustomerId,
                    GroupCustomerId = selectedCustomerId,
                    DisplayControl = (customerId == 0 || groupCustomerId != 0) && !(allCustomers.Count == 0),
                    DisplayControlCustomerGroups = groupCustomerId != 0
                };
            }

            return model;
        }

        #endregion
    }
}