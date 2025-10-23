using AutoMapper;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Infrastructure.Mapper;
using Nop.Web.Areas.Admin.Models.Customers;
using Nop.Web.Models.Customer;

using Nop.Plugin.Apollo.Manager.Domain.Accounts;
using Nop.Plugin.Apollo.Manager.Domain.Company;
using Nop.Plugin.Apollo.Manager.Domain.Customers;
using Nop.Plugin.Apollo.Manager.Models.Accounts;
using Nop.Plugin.Apollo.Manager.Models.Company;
using Nop.Plugin.Apollo.Manager.Models.Customers;
using Nop.Plugin.Apollo.Manager.Models.Departments;
using Nop.Plugin.Apollo.Manager.Models.Payments;
using Nop.Plugin.Apollo.Manager.Models.PaymentTerms;
using Nop.Plugin.Apollo.Manager.Models.Positions;
using Nop.Plugin.Apollo.Manager.Data;
using Nop.Plugin.Apollo.Manager.Models.CategoryCustomerRole;

namespace Nop.Plugin.Apollo.Manager.Infrastructure.Mapper
{
    /// <summary>
    /// AutoMapper configuration for admin area models
    /// </summary>
    public class ApolloManagerMapperConfiguration : Profile, IOrderedMapperProfile
    {
        #region Ctor

        public ApolloManagerMapperConfiguration()
        {
            //create specific maps
            CreateMaps();

        }

        #endregion

        #region Utilities

        /// <summary>
        /// Create shipping maps 
        /// </summary>
        protected virtual void CreateMaps()
        {
            CreateMap<Account, AccountModel>();
            CreateMap<AccountModel, Account>();

            CreateMap<Department, DepartmentModel>();
            CreateMap<DepartmentModel, Department>();

            CreateMap<Customer, PaymentModel>();
            CreateMap<PaymentModel, Customer>();

            CreateMap<PaymentTerms, PaymentTermsModel>();
            CreateMap<PaymentTermsModel, PaymentTerms>();

            CreateMap<Position, PositionModel>();
            CreateMap<PositionModel, Position>();

            CreateMap<Transaction, TransactionModel>();
            CreateMap<TransactionModel, Transaction>();

            CreateMap<Customer, CompanyModel>();
            CreateMap<CompanyModel, Customer>();

            CreateMap<CustomerModel, CompanyModel>();
            CreateMap<CompanyModel, CustomerModel>();

            CreateMap<CompanyAttribute, CompanyAttributeModel>();
            CreateMap<CompanyAttributeModel, CompanyAttribute>();

            CreateMap<CompanyAttributeValue, CompanyAttributeValueModel>();
            CreateMap<CompanyAttributeValueModel, CompanyAttributeValue>();

            CreateMap<Order, CompanyOrderModel>()
                .ForMember(model => model.CreatedOn, options => options.Ignore())
                .ForMember(model => model.OrderStatus, options => options.Ignore())
                .ForMember(model => model.PaymentStatus, options => options.Ignore())
                .ForMember(model => model.ShippingStatus, options => options.Ignore())
                .ForMember(model => model.OrderTotal, options => options.Ignore())
                .ForMember(model => model.StoreName, options => options.Ignore())
                .ForMember(model => model.FullName, options => options.Ignore());

            CreateMap<CustomerInfoModel, CompanyInfoModel>();
            CreateMap<CompanyInfoModel, CustomerInfoModel>();

            //CreateMap<CategoryCustomerRole, CategoryCustomerRoleModel>();
            //CreateMap<CategoryCustomerRoleModel, CategoryCustomerRole>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Order of this mapper implementation
        /// </summary>
        public int Order => 0;

        #endregion
    }
}