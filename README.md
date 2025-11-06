# 💰 QIF Transaction Importer for LinqPad

> A powerful console application for importing and categorizing bank transactions from QIF files into a SQLite database with automatic categorization and backup capabilities.

---

## ✨ Features

| Feature | Description |
|---------|-------------|
| 📄 **QIF File Parsing** | Reads Quicken Interchange Format (QIF) files |
| 🔍 **Duplicate Detection** | Hash-based matching prevents duplicate transactions |
| 🏷️ **Auto Categorization** | Automatically categorizes transactions based on description keywords |
| 💵 **Income & Expenses** | Supports both income and expense transaction types |
| 💾 **SQLite Database** | Lightweight, local database storage |
| 🔄 **Automatic Backups** | Timestamped backups before each import for rollback capability |
| 🎯 **Smart Matching** | Normalizes descriptions to handle date suffixes and reference numbers |
| ⚙️ **Custom Categories** | Full CRUD operations for categories and keywords |

---

## 🚀 Quick Start

### Prerequisites

- **LinqPad** (any edition)
- **.NET Framework** or **.NET Core** (depending on LinqPad version)

### Installation Steps

1. **Open LinqPad** and create a new **C# Program** query

2. **Add NuGet Packages:**
   ```
   - Microsoft.EntityFrameworkCore.Sqlite
   - Microsoft.EntityFrameworkCore.Tools
   ```

3. **Copy Source Files** into your LinqPad query:
   - `Transaction.cs`
   - `Category.cs`
   - `CategoryKeyword.cs`
   - `TransactionContext.cs`
   - `QifParser.cs`
   - `TransactionCategorizer.cs`
   - `CategoryManager.cs`
   - `DatabaseBackup.cs`
   - `Program.cs` (paste both `Main()` and `ManageCategories()` functions)

4. **Run the query** - The application will create the database and initialize default categories on first run!

---

## 📖 Usage

### Main Menu

When you run the application, you'll see:

```
QIF Transaction Importer
========================

1. Import QIF file
2. Manage Categories

Select option (1 or 2):
```

### Option 1: Import QIF File

1. Select **Option 1** from the main menu
2. Enter the path to your QIF file when prompted
3. The application will:
   - ✅ Create a timestamped backup (if database exists)
   - ✅ Initialize default categories (first run only)
   - ✅ Parse the QIF file
   - ✅ Check for existing transactions (duplicate detection)
   - ✅ Add new transactions to the database
   - ✅ Automatically categorize transactions
   - ✅ Display progress and summary

**Example Output:**
```
Reading QIF file: C:\Bank\statements.qif
Found 150 transactions in QIF file.
NEW: 2024-01-15 | $45.67 | GROCERY STORE #123 | Groceries
NEW: 2024-01-16 | $29.99 | NETFLIX SUBSCRIPTION | Entertainment
...

Import complete!
New transactions: 45
Updated transactions: 3
Total transactions in database: 150
```

### Option 2: Manage Categories

Select **Option 2** from the main menu to access the category management interface:

```
Category Management
===================
1. List all categories
2. Add a new category
3. Add keyword to category
4. Remove keyword from category
5. Remove category
6. Exit
```

**Available Operations:**
- 📋 **List Categories** - View all categories with their associated keywords
- ➕ **Add Category** - Create new Income or Expense categories
- 🔑 **Add Keywords** - Map description keywords to categories
- 🗑️ **Remove Keywords** - Remove keywords from categories
- ❌ **Remove Category** - Delete categories and all their keywords

---

## 💾 Backup and Rollback

### Automatic Backups

Before each import, the application automatically creates a timestamped backup in the `backups` folder:

```
backups/
  ├── transactions_backup_20240115_143022.db
  ├── transactions_backup_20240116_091500.db
  └── transactions_backup_20240117_160345.db
```

**Backup Naming:** `transactions_backup_YYYYMMDD_HHMMSS.db`

### Restore from Backup

If something goes wrong during an import, restore from a backup:

```csharp
// In LinqPad, run this to restore from a backup:
DatabaseBackup.RestoreFromBackup(@"backups\transactions_backup_20240115_143022.db");
```

### List Available Backups

View all available backups:

```csharp
DatabaseBackup.ListBackups();
```

**Example Output:**
```
Available backups:
  transactions_backup_20240115_143022.db - 245.67 KB - 2024-01-15 14:30:22
  transactions_backup_20240116_091500.db - 256.89 KB - 2024-01-16 09:15:00
  transactions_backup_20240117_160345.db - 267.12 KB - 2024-01-17 16:03:45
```

---

## 🏷️ Transaction Categories

### Overview

The application automatically categorizes transactions based on keywords stored in the database. All categories and keywords are fully customizable and persist between sessions.

### Default Categories

On first run, the application initializes with these default categories:

#### 💰 Income Categories

| Category | Sample Keywords |
|----------|----------------|
| **Salary** | salary, payroll, wages, paycheck, income |
| **Investment** | dividend, interest, investment, stocks, portfolio |
| **Freelance** | freelance, contract, consulting, invoice |
| **Rental Income** | rent, rental, lease |

#### 💸 Expense Categories

| Category | Sample Keywords |
|----------|----------------|
| **Groceries** | grocery, supermarket, walmart, target, kroger |
| **Restaurants** | restaurant, dining, cafe, coffee, starbucks, pizza |
| **Gas** | gas, fuel, petrol, exxon, shell, bp |
| **Transportation** | uber, lyft, taxi, metro, subway, bus |
| **Utilities** | electric, water, utility, internet, cable, phone |
| **Rent/Mortgage** | rent, mortgage, housing, apartment |
| **Insurance** | insurance, premium, geico, state farm |
| **Healthcare** | doctor, hospital, pharmacy, medical, dental |
| **Shopping** | amazon, ebay, store, retail, purchase |
| **Entertainment** | movie, netflix, spotify, hulu, disney |
| **Personal Care** | haircut, salon, spa, gym, fitness |
| **Education** | tuition, school, education, course, university |
| **Banking** | fee, atm, overdraft, service charge |
| **Charity** | donation, charity, non-profit |
| **Travel** | hotel, airline, flight, travel, airbnb |

### How Categorization Works

The categorization system uses intelligent description normalization:

1. **Description Normalization** - The transaction description is normalized to remove:
   - 📅 Date patterns: `"01/2005"`, `"02/2005"`, `"MM/DD/YYYY"`
   - 🔢 Reference numbers: `"REF123"`, `"TXN-456"`, `"ID:789"`
   - 🔢 Standalone numbers at the end

2. **Keyword Matching** - The normalized description is compared against all keywords in the database

3. **Category Assignment** - If a keyword matches, the transaction is assigned to that category

4. **Transaction Type** - The transaction type (Income/Expense) is determined by the category type

5. **Default Categories** - Transactions without matching keywords are categorized as:
   - `"Other Income"` for positive amounts
   - `"Other Expense"` for negative amounts

**Example:**
```
Transaction: "Internet charges 01/2005"
  ↓ Normalized: "internet charges"
  ↓ Matches keyword: "internet charges"
  ↓ Assigned to: Utilities category
```

**Multiple Variations:**
- ✅ `"Internet charges 01/2005"` → `Utilities`
- ✅ `"Internet charges 02/2005"` → `Utilities`
- ✅ `"Internet charges 12/2024"` → `Utilities`

---

## 🗄️ Database Schema

### SQLite Database

The application creates a SQLite database file named `transactions.db` in the current directory.

### Tables

#### **Transactions**

| Field | Type | Description |
|-------|------|-------------|
| `Id` | `int` | Primary key |
| `Date` | `DateTime` | Transaction date |
| `Amount` | `decimal` | Transaction amount (absolute value) |
| `Description` | `string(500)` | Transaction description |
| `Category` | `string(100)` | Assigned category |
| `TransactionType` | `string(50)` | "Income" or "Expense" |
| `CheckNumber` | `string(100)` | Check number (if applicable) |
| `Payee` | `string(100)` | Payee name |
| `TransactionHash` | `string(500)` | Hash for duplicate detection (unique) |
| `CreatedAt` | `DateTime` | Record creation timestamp |

#### **Categories**

| Field | Type | Description |
|-------|------|-------------|
| `Id` | `int` | Primary key |
| `Name` | `string(100)` | Category name (unique) |
| `TransactionType` | `string(50)` | "Income" or "Expense" |
| `CreatedAt` | `DateTime` | Category creation timestamp |

#### **CategoryKeywords**

| Field | Type | Description |
|-------|------|-------------|
| `Id` | `int` | Primary key |
| `CategoryId` | `int` | Foreign key to Categories |
| `Keyword` | `string(200)` | Keyword text (unique per category) |

### Indexes

- `Transactions.TransactionHash` - Unique index for duplicate detection
- `Transactions.Date, Amount, Description` - Composite index for queries
- `Categories.Name` - Unique index
- `CategoryKeywords.CategoryId, Keyword` - Unique composite index

---

## 🎨 Customization

### Adding Custom Categories

1. Run the application and select **Option 2: Manage Categories**
2. Choose **Add a new category**
3. Enter category name and type (Income/Expense)
4. Add keywords that should match this category

### Example: Adding "Subscription" Category

```
Category Management
===================
Select option: 2

Enter category name: Subscriptions
Enter transaction type (Income/Expense): Expense

Category 'Subscriptions' added successfully.

Select option: 3

Enter category name: Subscriptions
Enter keyword to add: subscription

Keyword 'subscription' added to category 'Subscriptions'.
```

### Tips for Effective Categorization

- ✅ **Use specific keywords** - More specific keywords lead to better matches
- ✅ **Add variations** - Include common abbreviations and misspellings
- ✅ **Test with real data** - Import test transactions to verify categorization
- ✅ **Review regularly** - Check "Other Income" and "Other Expense" categories for patterns

---

## 📝 File Structure

```
CSharp/
├── Transaction.cs              # Transaction entity model
├── Category.cs                 # Category entity model
├── CategoryKeyword.cs          # Category keyword entity model
├── TransactionContext.cs       # Entity Framework DbContext
├── QifParser.cs                # QIF file parsing logic
├── TransactionCategorizer.cs   # Transaction categorization logic
├── CategoryManager.cs          # Category management utilities
├── DatabaseBackup.cs           # Backup and restore utilities
├── Program.cs                  # Main application entry point
└── README.md                   # This file
```

---

## 🔧 Troubleshooting

### Database Not Found

**Problem:** Application reports "No existing database found"

**Solution:** This is normal on first run. The database will be created automatically.

### Duplicate Transactions

**Problem:** Same transaction appears multiple times

**Solution:** The application uses hash-based duplicate detection. If duplicates appear, check:
- Transaction hash calculation (date, amount, description, check number)
- Transaction dates and amounts are identical

### Categories Not Matching

**Problem:** Transactions not being categorized correctly

**Solution:**
1. Check category keywords using **Option 2: Manage Categories**
2. Verify description normalization (dates, numbers removed)
3. Add more specific keywords if needed
4. Check for typos in transaction descriptions

### Backup Restore Fails

**Problem:** Cannot restore from backup

**Solution:**
1. Close any open database connections
2. Ensure backup file exists in `backups` folder
3. Verify file path is correct
4. Check file permissions

---

## 📄 License

This project is provided as-is for personal use.

---

## 🤝 Contributing

Feel free to customize and extend this application for your needs!

---

**Made with ❤️ for LinqPad**
