# Nop.Plugin.Apollo.Manager

## Overview

The **Apollo Manager Plugin** is a comprehensive organizational and financial management plugin for nopCommerce 4.60. Developed by Select Systems International (www.selectsystems.com.au), this plugin extends nopCommerce with B2B (Business-to-Business) functionality, allowing organizations to manage companies, departments, employees, orders, and accounting operations within an e-commerce environment.

## Key Features

### 1. **Organization Management**
The plugin provides a complete hierarchical organizational structure:

- **Companies**: Manage multiple companies within the system
  - Company profiles and attributes
  - Custom company-specific settings
  - Company-level ordering capabilities
  
- **Departments**: Organize companies into departments
  - Department hierarchies
  - Department-specific management
  
- **Positions**: Define employee positions and roles
  - Position management
  - Role-based access control

- **Entity Groups**: Group and categorize entities
  - Flexible entity grouping
  - Custom group management

### 2. **Advanced Order Management**

The plugin extends nopCommerce's order management with B2B-specific features:

- **Quote Orders**: Allow customers to create order quotes before purchasing
- **Credit Orders**: Enable customers to place orders on credit terms
- **Company Orders vs. Employee Orders**: Choose whether orders are placed at the company or individual employee level
- **Custom Order Status Workflow**: Extended order status system including:
  - Pending
  - Processing
  - Complete
  - Cancelled
  - Quote
  - Pick
  - Pack
  - Pending Dispatch
  - Pending Pickup
  - Dispatch
  - On Hold
  - New Backorder
  - Backorder

### 3. **Accounting & Financial Management**

Complete accounting module for managing financial transactions:

- **Chart of Accounts**: Manage a hierarchical chart of accounts
  - Account types (Assets, Liabilities, Equity, Revenue, Expenses)
  - Account numbers with parent-child relationships
  - Initial and opening balances
  - Account limits and rates
  
- **Transactions**: Track all financial transactions
  - Multiple transaction types (Adjustment, Cancel, Credit, Debit, Discount, Payment, Purchase, Receipt, Refund, Sale, Tax, Transfer, Void)
  - Transaction reconciliation
  - Link transactions to orders and payments
  
- **Payments**: Manage payment processing
  - Payment tracking
  - Payment term definitions (e.g., Net 30, Net 60)
  - Credit account management
  
- **Default Accounting Structure**: Pre-configured account numbers
  - Default Credit Account: 1-1000
  - Trade Debtors: 1-2000
  - Trade Creditors: 2-1000
  - Default Sales: 4-1000
  - Default Expenses: 6-1000

### 4. **Reporting & Documentation**

- **PDF Invoice Generation**: Uses iTextSharp library for PDF generation
- **Customizable Reports**: Configure report types and formats
- **Font Customization**: Custom font support for invoices (default: Calibri Regular.ttf)
- **Logo Support**: Configurable logo size for invoices

### 5. **Customer Management Extensions**

- **Customer Merge**: Ability to merge duplicate customers
  - Optional deletion of merged customers
- **Company Attributes**: Custom attributes for company profiles
- **Category-Customer Role Mapping**: Control access to categories based on customer roles

### 6. **Admin Interface Integration**

The plugin integrates seamlessly with nopCommerce's admin panel:

- **Custom Menu System**: Dedicated "Apollo Manager" menu in admin area with:
  - Organisation submenu (Companies, Departments, Positions)
  - Orders management
  - Accounting submenu (Accounts, Transactions, Payments, Payment Terms)
  - Configuration and settings
  
- **Widget Zones**: Extends nopCommerce UI in strategic locations:
  - Checkout payment method area
  - Customer details page (admin)

### 7. **Multi-Store Support**

- Store-specific configuration
- System customer per store
- Store-level settings management

## Technical Architecture

### Domain Models

The plugin defines several core domain entities:

1. **Account**: Financial accounts with hierarchical structure
2. **Transaction**: Financial transactions linked to orders and payments
3. **Department**: Organizational departments
4. **Position**: Employee positions
5. **PaymentTerms**: Payment term definitions
6. **EntityGroup**: Flexible entity grouping
7. **CompanyAttribute**: Custom company attributes
8. **CustomOrderStatus**: Extended order status system

### Configuration Settings

Key configuration options include:

- **Enable/Disable**: Turn plugin functionality on/off
- **Test Mode**: Enable detailed logging for debugging
- **Order Options**:
  - Create Company Orders vs. Employee Orders
  - Allow Quote Orders
  - Allow Credit Orders
- **Accounting Configuration**:
  - Default account numbers
  - System email and company name
- **Reporting**:
  - Report type selection
  - Font and logo customization
- **Uninstall Options**:
  - Delete tables on uninstall
  - Delete configuration data on uninstall

### Integration Points

- **IWidgetPlugin**: Integrates with nopCommerce widget zones
- **IAdminMenuPlugin**: Extends admin menu structure
- **Payment Processing**: Custom payment processor for credit/quote orders
- **View Components**: Custom UI components for checkout and customer management

## Installation

1. The plugin is located in: `src/Plugins/SSI/Nop.Plugin.Apollo.Manager/`
2. Build the plugin project
3. The plugin outputs to: `Presentation\Nop.Web\Plugins\SSI.Apollo.Manager`
4. Install through nopCommerce admin panel
5. Configure settings via Admin → Apollo Manager → Configure

## Version Information

- **Current Version**: 4.60.6.12
- **Supported nopCommerce Version**: 4.60
- **Target Framework**: .NET 7.0
- **Author**: Select Systems International
- **Repository**: https://github.com/SelectSystemsInternational/Nop.Plugin.Apollo.Manager.v44

## Dependencies

- **iTextSharp.LGPLv2.Core** (v3.0.0): For PDF generation
- **Nop.Web.Framework**: nopCommerce framework
- **Nop.Web**: nopCommerce web application

## Use Cases

This plugin is ideal for:

1. **B2B E-commerce**: Companies selling to other businesses
2. **Wholesale Operations**: Managing bulk orders and credit accounts
3. **Multi-company Operations**: Organizations with multiple subsidiary companies
4. **Complex Order Workflows**: Businesses requiring quote-to-order processes
5. **Financial Integration**: Businesses needing tight integration between e-commerce and accounting

## License

Licensed under LGPL v2 (for iTextSharp component). Company copyright held by Select Systems International.

## Support

For support and more information, visit:
- Website: https://www.selectsystems.com.au/apollo_manager-plugin
- Company: Select Systems International (www.selectsystems.com.au)
