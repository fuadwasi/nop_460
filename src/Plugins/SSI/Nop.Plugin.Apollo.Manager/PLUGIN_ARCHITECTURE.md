# Apollo Manager Plugin - Architecture Overview

## System Architecture

```
┌─────────────────────────────────────────────────────────────────────┐
│                     Apollo Manager Plugin (v4.60.6.12)              │
│                    Select Systems International                      │
└─────────────────────────────────────────────────────────────────────┘
                                    │
                                    │ Extends
                                    ▼
┌─────────────────────────────────────────────────────────────────────┐
│                        nopCommerce 4.60                              │
│                        (.NET 7.0)                                    │
└─────────────────────────────────────────────────────────────────────┘
```

## Plugin Component Structure

```
Apollo Manager Plugin
│
├── Domain Layer (Entities)
│   ├── Organization
│   │   ├── Company
│   │   ├── Department
│   │   ├── Position
│   │   └── EntityGroup
│   │
│   ├── Accounting
│   │   ├── Account (Chart of Accounts)
│   │   ├── Transaction (Financial Transactions)
│   │   └── PaymentTerms
│   │
│   └── Orders
│       └── CustomOrderStatus (Extended Status)
│
├── Services Layer
│   ├── IApolloManagerService (Core Service)
│   ├── Company Management Services
│   ├── Department Management Services
│   ├── Position Management Services
│   ├── Account Management Services
│   ├── Transaction Services
│   ├── Payment Services
│   ├── Report Generation Services
│   └── Entity Group Services
│
├── Controllers (Admin)
│   ├── ApolloManagerController (Configuration)
│   ├── CompanyController
│   ├── DepartmentController
│   ├── PositionController
│   ├── AccountController
│   ├── TransactionController
│   ├── PaymentController
│   ├── PaymentTermsController
│   ├── EntityGroupController
│   ├── CompanyAttributeController
│   └── Custom Customer/Order Controllers
│
├── Views (Admin UI)
│   ├── Configure (Settings)
│   ├── Company Management
│   ├── Department Management
│   ├── Position Management
│   ├── Accounting Views
│   └── Report Views
│
├── Components (UI Widgets)
│   ├── ButtonsViewComponent (Checkout)
│   └── CustomerMergeButtonViewComponent
│
└── Infrastructure
    ├── ApolloManagerSettings
    ├── Data Builders (Entity Framework)
    ├── Dependency Registration
    └── Route Configuration
```

## Data Flow Architecture

### Order Creation Flow (Company Order)

```
Customer/Employee
      │
      ├─ Initiates Order
      ▼
┌─────────────────┐
│  Checkout Page  │◄──── Quote Order Option
└─────────────────┘       Credit Order Option
      │
      ├─ Order Placement
      ▼
┌─────────────────┐
│  Order Created  │──────► Assigned to Company
└─────────────────┘        (if CreateCompanyOrders = true)
      │
      ├─ Order Processing
      ▼
┌──────────────────────┐
│ Custom Order Status  │
│  - Pending           │
│  - Quote             │
│  - Processing        │
│  - Pick              │
│  - Pack              │
│  - Dispatch          │
│  - Complete          │
└──────────────────────┘
      │
      ├─ Financial Processing
      ▼
┌──────────────────────┐
│  Accounting System   │
│  - Sales Transaction │
│  - Payment/Receipt   │
│  - Account Updates   │
└──────────────────────┘
```

### Accounting Transaction Flow

```
Order/Payment Event
      │
      ▼
┌─────────────────────────┐
│  Transaction Creation   │
│  - Type (Sale/Payment)  │
│  - Amount               │
│  - Account Link         │
└─────────────────────────┘
      │
      ├─ Post to Accounts
      ▼
┌─────────────────────────┐
│   Chart of Accounts     │
│   ├─ 1-xxxx (Assets)    │
│   │  ├─ 1-1000 (Credit) │
│   │  └─ 1-2000 (Debtors)│
│   ├─ 2-xxxx (Liability) │
│   │  └─ 2-1000 (Creditors)
│   ├─ 4-xxxx (Revenue)   │
│   │  └─ 4-1000 (Sales)  │
│   └─ 6-xxxx (Expenses)  │
│      └─ 6-1000 (Default)│
└─────────────────────────┘
      │
      ├─ Balance Updates
      ▼
┌─────────────────────────┐
│  Account Balances       │
│  - Opening Balance      │
│  - Current Balance      │
│  - Available Credit     │
└─────────────────────────┘
```

## Admin Menu Structure

```
Apollo Manager (Admin Menu)
│
├── Organisation
│   ├── Companies
│   ├── Departments (requires Manage permission)
│   └── Positions (requires Manage permission)
│
├── Orders
│   └── Custom Order List (with extended statuses)
│
├── Accounting
│   ├── Accounts (Chart of Accounts)
│   ├── Transactions
│   ├── Payments
│   └── Payment Terms (requires Manage permission)
│
└── Configuration (requires Configure permission)
    ├── Configure (Plugin Settings)
    ├── Entity Groups
    └── Company Attributes
```

## Security & Permissions

The plugin implements three-tier access control:

```
┌─────────────────────────────────────┐
│   Access Levels                     │
├─────────────────────────────────────┤
│  1. Operate (View & Basic Ops)      │◄─── Basic Users
│  2. Manage (CRUD Operations)        │◄─── Managers
│  3. Configure (System Settings)     │◄─── Administrators
└─────────────────────────────────────┘
```

## Integration Points

### Widget Zones
```
nopCommerce Widget Zones
│
├── PublicWidgetZones.CheckoutPaymentMethodTop
│   └── ButtonsViewComponent
│       ├── Quote Order Button
│       └── Credit Order Button
│
├── PublicWidgetZones.OpCheckoutPaymentMethodTop
│   └── ButtonsViewComponent (One Page Checkout)
│
└── AdminWidgetZones.CustomerDetailsButtons
    └── CustomerMergeButtonViewComponent
        └── Merge Customer Button
```

### Payment Processing
```
nopCommerce Payment Gateway
│
└── ManagerPaymentOrderPaymentProcessor
    ├── Handles Credit Orders
    ├── Handles Quote Orders
    └── Integrates with Account System
```

## Database Schema Overview

### Core Tables (Created by Plugin)

```
ApolloManager_Account
├─ Id (PK)
├─ Name
├─ AccountNumber
├─ AccountTypeId
├─ ParentId (Self-referencing FK)
├─ InitialBalance
├─ OpeningBalance
├─ Limit
└─ Rate

ApolloManager_Transaction
├─ Id (PK)
├─ AccountId (FK)
├─ OrderId (FK - Optional)
├─ PaymentId (FK - Optional)
├─ TransactionTypeId
├─ Amount
├─ Date
└─ Reconciled

ApolloManager_Department
├─ Id (PK)
├─ Name
├─ Description
└─ Active

ApolloManager_Position
├─ Id (PK)
├─ Name
├─ Description
└─ Active

ApolloManager_PaymentTerms
├─ Id (PK)
├─ Name
├─ Period (Days)
├─ Description
└─ Active

ApolloManager_EntityGroup
├─ Id (PK)
├─ Name
├─ Description
└─ Configuration

ApolloManager_CompanyAttribute
├─ Id (PK)
├─ Name
├─ Description
└─ Type

ApolloManager_CompanyAttributeValue
├─ Id (PK)
├─ CompanyAttributeId (FK)
├─ Name
└─ Value
```

## Configuration Flow

```
Plugin Installation
      │
      ├─ Install Settings
      ▼
┌─────────────────────────────┐
│  Default Configuration      │
│  - System Email             │
│  - Company Name             │
│  - Default Account Numbers  │
│  - Feature Flags            │
└─────────────────────────────┘
      │
      ├─ Admin Configuration
      ▼
┌─────────────────────────────┐
│  Admin → Configure          │
│  - Enable Plugin            │
│  - Test Mode                │
│  - Order Options            │
│  - Accounting Setup         │
│  - Report Settings          │
└─────────────────────────────┘
      │
      ├─ Localization
      ▼
┌─────────────────────────────┐
│  Locale Resources           │
│  (60+ resource strings)     │
└─────────────────────────────┘
```

## Reporting & Document Generation

```
Order/Transaction Data
      │
      ▼
┌─────────────────────────────┐
│  Report Service             │
│  - Invoice Generation       │
│  - Account Statements       │
│  - Transaction Reports      │
└─────────────────────────────┘
      │
      ├─ PDF Generation
      ▼
┌─────────────────────────────┐
│  iTextSharp Library         │
│  - Custom Fonts             │
│  - Logo Embedding           │
│  - Configurable Layouts     │
└─────────────────────────────┘
      │
      ├─ Output
      ▼
   PDF Documents
```

## Technology Stack

```
┌──────────────────────────────────┐
│  Presentation Layer              │
│  - ASP.NET Core MVC              │
│  - Razor Views                   │
│  - JavaScript/jQuery             │
└──────────────────────────────────┘
           │
┌──────────────────────────────────┐
│  Application Layer               │
│  - Controllers                   │
│  - View Components               │
│  - Factories                     │
└──────────────────────────────────┘
           │
┌──────────────────────────────────┐
│  Business Logic Layer            │
│  - Services                      │
│  - Domain Logic                  │
│  - Authorization                 │
└──────────────────────────────────┘
           │
┌──────────────────────────────────┐
│  Data Access Layer               │
│  - Entity Framework Core         │
│  - Repository Pattern            │
│  - Caching                       │
└──────────────────────────────────┘
           │
┌──────────────────────────────────┐
│  Database                        │
│  - SQL Server                    │
│  - MySQL (supported)             │
│  - PostgreSQL (supported)        │
└──────────────────────────────────┘
```

## External Dependencies

```
Apollo Manager Plugin
      │
      ├─ iTextSharp.LGPLv2.Core (v3.0.0)
      │  └── PDF Generation
      │
      ├─ Nop.Web.Framework
      │  └── Plugin Infrastructure
      │
      └─ Nop.Web
         └── Core nopCommerce Features
```

## Deployment Structure

```
/Presentation/Nop.Web/Plugins/SSI.Apollo.Manager/
│
├── Nop.Plugin.Apollo.Manager.dll (Main Assembly)
├── plugin.json (Plugin Metadata)
├── logo.jpg (Plugin Logo)
├── iTextSharp.LGPLv2.Core.dll (PDF Library)
│
├── Views/ (Admin Views)
│   ├── Admin/
│   └── FrontView/
│
└── Content/ (Static Resources)
    ├── CSS/
    ├── JavaScript/
    └── Images/
```

## Key Design Patterns Used

1. **Repository Pattern**: Data access abstraction
2. **Service Pattern**: Business logic encapsulation
3. **Factory Pattern**: Model creation and mapping
4. **Dependency Injection**: Loose coupling
5. **Plugin Pattern**: nopCommerce plugin architecture
6. **Widget Pattern**: UI extension points
7. **Settings Pattern**: Configuration management

## Performance Considerations

```
Caching Strategy
│
├── Account Caching
│   └── Frequently accessed accounts cached
│
├── Company Data Caching
│   └── Company information cached per store
│
└── Transaction Caching
    └── Recent transactions cached for quick access
```

---

**Last Updated**: 2025-10-23  
**Plugin Version**: 4.60.6.12  
**nopCommerce Version**: 4.60  
**Author**: Select Systems International
