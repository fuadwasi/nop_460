# Apollo Manager Plugin - Quick Start Guide

## Table of Contents
1. [Installation & Setup](#installation--setup)
2. [Configuration](#configuration)
3. [Common Use Cases](#common-use-cases)
4. [Admin Operations](#admin-operations)
5. [Development Guide](#development-guide)
6. [Troubleshooting](#troubleshooting)

---

## Installation & Setup

### Prerequisites
- nopCommerce 4.60 installed and running
- .NET 7.0 SDK
- SQL Server, MySQL, or PostgreSQL database

### Installation Steps

1. **Build the Plugin**
   ```bash
   cd src/Plugins/SSI/Nop.Plugin.Apollo.Manager
   dotnet build
   ```

2. **Install via Admin Panel**
   - Navigate to: Admin → Configuration → Local Plugins
   - Find "ApolloManager" in the plugin list
   - Click "Install"
   - Restart the application when prompted

3. **Configure the Plugin**
   - Navigate to: Admin → Apollo Manager → Configure
   - Enable the plugin
   - Set up basic configuration (see Configuration section)

---

## Configuration

### Initial Configuration Settings

After installation, configure the following settings:

#### Basic Settings
```
Enable Plugin: ✓ Checked
Test Mode: ✓ Checked (for development/testing)
System Email: system@yourcompany.com
Company Name: Your Company Name
```

#### Order Settings
```
Create Company Orders: ✓ Checked (orders assigned to company, not individual)
Allow Quote Orders: ✓ Checked (enable quote functionality)
Allow Credit Orders: ✓ Checked (enable credit account orders)
```

#### Accounting Settings
```
Default Credit Account Number: 1-1000
Trade Debtors Account Number: 1-2000
Trade Creditors Account Number: 2-1000
Default Sales Account Number: 4-1000
Default Expenses Account Number: 6-1000
```

#### Report Settings
```
Report Type: 1 (default)
Font File Name: Calibri Regular.ttf
```

#### Uninstall Options
```
Delete Tables on Uninstall: ☐ Unchecked (keep data)
Delete Configuration Data on Uninstall: ☐ Unchecked (keep settings)
```

---

## Common Use Cases

### Use Case 1: Setting Up a New Company

1. **Create Company Account**
   - Go to: Admin → Apollo Manager → Organisation → Companies
   - Click "Add New Company"
   - Fill in company details
   - Set credit limit (if applicable)
   - Assign payment terms

2. **Configure Company Attributes**
   - Go to: Admin → Apollo Manager → Company Attributes
   - Create custom attributes (e.g., Industry, Tax ID, Credit Status)
   - Apply attributes to the company

3. **Set Up Company Structure**
   - Create departments: Admin → Apollo Manager → Organisation → Departments
   - Define positions: Admin → Apollo Manager → Organisation → Positions
   - Link employees to departments and positions

### Use Case 2: Processing a Credit Order

1. **Customer Setup**
   - Ensure customer is associated with a company
   - Verify company has credit account set up
   - Check credit limit availability

2. **Order Creation**
   - Customer browses and adds products to cart
   - At checkout, "Pay by Credit Account" option appears
   - Customer selects credit payment
   - Order is created with status "Pending"

3. **Order Processing**
   - Admin reviews order: Admin → Apollo Manager → Orders
   - Approve and process order (status changes: Processing → Pick → Pack → Dispatch)
   - Financial transactions automatically created

4. **Financial Recording**
   - View transaction: Admin → Apollo Manager → Accounting → Transactions
   - Transaction automatically created:
     - Debit: Trade Debtors (1-2000)
     - Credit: Sales (4-1000)

### Use Case 3: Creating a Quote Order

1. **Quote Creation**
   - Customer adds products to cart
   - At checkout, selects "Request Quote" option
   - Order created with status "Quote"

2. **Quote Review**
   - Admin reviews quote: Admin → Apollo Manager → Orders
   - Adjust pricing if needed
   - Send quote to customer

3. **Quote Conversion**
   - If customer accepts, change status from "Quote" to "Pending"
   - Process as normal order

### Use Case 4: Managing Chart of Accounts

1. **Set Up Account Structure**
   - Go to: Admin → Apollo Manager → Accounting → Accounts
   - Create parent accounts:
     ```
     1-0000: Assets (Parent)
       1-1000: Bank Account
       1-2000: Trade Debtors
     2-0000: Liabilities (Parent)
       2-1000: Trade Creditors
     4-0000: Revenue (Parent)
       4-1000: Sales
     6-0000: Expenses (Parent)
       6-1000: Operating Expenses
     ```

2. **Configure Account Properties**
   - Set account type (Asset, Liability, Revenue, Expense)
   - Set initial/opening balance
   - Define limits (for credit accounts)
   - Set rates (for interest-bearing accounts)

3. **Manage Transactions**
   - View all transactions: Admin → Apollo Manager → Accounting → Transactions
   - Filter by account, date, type
   - Reconcile accounts monthly

---

## Admin Operations

### Daily Operations

#### Processing Orders
1. Navigate to: Admin → Apollo Manager → Orders
2. View pending orders
3. Update order status as items are processed:
   - Pending → Processing → Pick → Pack → Dispatch → Complete

#### Managing Payments
1. Navigate to: Admin → Apollo Manager → Accounting → Payments
2. Record customer payments
3. Payment automatically creates transaction:
   - Debit: Bank Account (1-1000)
   - Credit: Trade Debtors (1-2000)

### Monthly Operations

#### Account Reconciliation
1. Navigate to: Admin → Apollo Manager → Accounting → Accounts
2. Select account to reconcile
3. Review transactions for the period
4. Mark as reconciled
5. Update reconciliation date

#### Generate Reports
1. Navigate to: Admin → Apollo Manager → Accounting
2. Select report type (invoices, statements, transaction reports)
3. Set date range and filters
4. Generate PDF report

### Administrative Operations

#### User Permission Management
The plugin uses three permission levels:
- **Operate**: View and basic operations (all authenticated users)
- **Manage**: Create, update, delete operations (managers)
- **Configure**: System configuration (administrators only)

#### Managing Payment Terms
1. Navigate to: Admin → Apollo Manager → Accounting → Payment Terms
2. Create standard terms:
   - Net 30 (30 days)
   - Net 60 (60 days)
   - Net 90 (90 days)
   - Cash on Delivery (0 days)

---

## Development Guide

### Extending the Plugin

#### Adding Custom Company Attributes

```csharp
// 1. Define new attribute
var attribute = new CompanyAttribute
{
    Name = "Industry Type",
    Description = "Type of industry the company operates in"
};

// 2. Register attribute via Admin → Company Attributes
```

#### Custom Order Status Workflow

The plugin supports these statuses:
```csharp
public enum CustomOrderStatus
{
    Pending = 0,
    Processing = 10,
    Complete = 20,
    Cancelled = 30,
    Quote = 40,
    Pick = 50,
    Pack = 60,
    PendingDispatch = 70,
    PendingPickup = 80,
    Dispatch = 90,
    OnHold = 100,
    NewBackorder = 110,
    Backorder = 120
}
```

#### Creating Custom Transactions

```csharp
// Inject service
private readonly IAccountService _accountService;

// Create transaction
var transaction = new Transaction
{
    AccountId = debtorsAccountId,
    OrderId = orderId,
    TransactionTypeId = (int)TransactionTypes.Sale,
    Amount = orderTotal,
    Date = DateTime.UtcNow,
    Description = $"Sale for Order #{orderNumber}"
};

await _accountService.InsertTransactionAsync(transaction);
```

#### Accessing Settings in Code

```csharp
// Inject settings
private readonly ApolloManagerSettings _settings;

// Use settings
if (_settings.CreateCompanyOrders)
{
    // Assign order to company
}

if (_settings.AllowQuoteOrders)
{
    // Show quote button
}
```

### Database Queries

#### Get Company Orders
```sql
SELECT o.*
FROM [Order] o
INNER JOIN [Customer] c ON o.CustomerId = c.Id
WHERE c.CompanyId = @CompanyId
ORDER BY o.CreatedOnUtc DESC
```

#### Get Account Balance
```sql
SELECT 
    a.AccountNumber,
    a.Name,
    a.OpeningBalance,
    SUM(CASE 
        WHEN t.TransactionTypeId IN (1,3,7,9,11) THEN t.Amount  -- Credits
        ELSE -t.Amount  -- Debits
    END) as CurrentBalance
FROM ApolloManager_Account a
LEFT JOIN ApolloManager_Transaction t ON a.Id = t.AccountId
WHERE a.Id = @AccountId
GROUP BY a.AccountNumber, a.Name, a.OpeningBalance
```

---

## Troubleshooting

### Common Issues

#### Issue: Plugin Not Appearing After Installation
**Solution:**
1. Ensure plugin is built successfully
2. Check plugin files are in: `/Plugins/SSI.Apollo.Manager/`
3. Verify `plugin.json` exists
4. Restart application
5. Clear nopCommerce cache

#### Issue: Menu Not Showing
**Solution:**
1. Verify plugin is enabled: Admin → Apollo Manager → Configure
2. Check user permissions (need at least "Operate" level)
3. Clear cache and restart application

#### Issue: Payment Options Not Showing at Checkout
**Solution:**
1. Enable in settings: `AllowCreditOrders` or `AllowQuoteOrders`
2. Ensure customer is linked to a company (for credit orders)
3. Verify company has credit limit set
4. Check widget zones are configured

#### Issue: Transactions Not Creating
**Solution:**
1. Verify accounts are set up in Chart of Accounts
2. Check default account numbers match settings
3. Enable Test Mode to see detailed logs
4. Review system log: Admin → System → Log

#### Issue: PDF Reports Not Generating
**Solution:**
1. Verify iTextSharp.LGPLv2.Core.dll is in plugin directory
2. Check font file exists: `Calibri Regular.ttf`
3. Ensure write permissions on temp directory
4. Check error logs for specific PDF generation errors

### Debug Mode

Enable Test Mode for detailed logging:
1. Admin → Apollo Manager → Configure
2. Check "Test Mode"
3. Save settings
4. View logs: Admin → System → Log

### Getting Help

1. **Check Logs**: Admin → System → Log
2. **Review Documentation**: See README.md and PLUGIN_ARCHITECTURE.md
3. **Contact Support**: 
   - Website: https://www.selectsystems.com.au/apollo_manager-plugin
   - Email: support@selectsystems.com.au

---

## Best Practices

### Security
- Use HTTPS in production
- Regularly update nopCommerce and plugin
- Restrict Configure permission to admins only
- Review user permissions regularly

### Performance
- Enable caching in production
- Reconcile accounts regularly to maintain data integrity
- Archive old transactions periodically
- Monitor database size and indexes

### Data Management
- Backup database before major changes
- Test configuration changes in test mode first
- Document custom attributes and workflows
- Train users on proper order status transitions

### Integration
- Use standard nopCommerce events where possible
- Follow plugin development guidelines
- Document any custom modifications
- Keep plugin updated with nopCommerce versions

---

## API Reference

### Key Services

#### IApolloManagerService
```csharp
Task<bool> AuthorizeAsync(SystemHelper.AccessMode mode);
// Check user authorization level
```

#### IAccountService
```csharp
Task InsertAccountAsync(Account account);
Task UpdateAccountAsync(Account account);
Task DeleteAccountAsync(Account account);
Task<Account> GetAccountByIdAsync(int accountId);
Task<IList<Account>> GetAllAccountsAsync();
```

#### ITransactionService
```csharp
Task InsertTransactionAsync(Transaction transaction);
Task<IList<Transaction>> GetTransactionsByAccountIdAsync(int accountId);
Task<IList<Transaction>> GetTransactionsByOrderIdAsync(int orderId);
```

---

## Version History

### v4.60.6.12 (Current)
- Full support for nopCommerce 4.60
- .NET 7.0 compatibility
- Enhanced order workflow
- Improved accounting features

### Upgrade Notes
When upgrading from earlier versions:
1. Backup database
2. Update plugin files
3. Run any necessary migrations
4. Test in staging environment first
5. Clear cache after upgrade

---

**Document Version**: 1.0  
**Last Updated**: 2025-10-23  
**Plugin Version**: 4.60.6.12  
**Author**: Select Systems International

For more detailed information, see:
- [README.md](README.md) - Plugin overview and features
- [PLUGIN_ARCHITECTURE.md](PLUGIN_ARCHITECTURE.md) - Technical architecture details
