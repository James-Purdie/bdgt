using System;
using System.IO;
using System.Linq;
using Microsoft.EntityFrameworkCore;

void Main()
{
    Console.WriteLine("QIF Transaction Importer");
    Console.WriteLine("========================");
    Console.WriteLine();
    Console.WriteLine("1. Import QIF file");
    Console.WriteLine("2. Manage Categories");
    Console.Write("\nSelect option (1 or 2): ");
    var option = Console.ReadLine();
    
    if (option == "2")
    {
        ManageCategories();
        return;
    }
    
    // Get QIF file path
    Console.Write("\nEnter path to QIF file: ");
    var qifFilePath = Console.ReadLine();
    
    if (string.IsNullOrWhiteSpace(qifFilePath) || !File.Exists(qifFilePath))
    {
        Console.WriteLine("Error: QIF file not found!");
        return;
    }
    
    // Create timestamped backup before processing
    Console.WriteLine("Creating database backup...");
    var backupPath = DatabaseBackup.CreateBackup();
    if (backupPath != null)
    {
        Console.WriteLine($"Backup created: {backupPath}");
    }
    else
    {
        Console.WriteLine("No existing database found. This will be the first import.");
    }
    Console.WriteLine();
    
    // Initialize database
    using (var context = new TransactionContext())
    {
        context.Database.EnsureCreated();
        Console.WriteLine("Database initialized.");
        
        // Initialize default categories if needed
        CategoryManager.InitializeDefaultCategories(context);
        
        // Parse QIF file
        Console.WriteLine($"Reading QIF file: {qifFilePath}");
        var qifTransactions = QifParser.ParseFile(qifFilePath);
        Console.WriteLine($"Found {qifTransactions.Count} transactions in QIF file.");
        
        int newTransactionsCount = 0;
        int updatedTransactionsCount = 0;
        
        foreach (var qifTransaction in qifTransactions)
        {
            // Check if transaction already exists
            var existingTransaction = context.Transactions
                .FirstOrDefault(t => t.TransactionHash == qifTransaction.TransactionHash);
            
            if (existingTransaction == null)
            {
                // New transaction - create it
                var transaction = new Transaction
                {
                    Date = qifTransaction.Date,
                    Amount = Math.Abs(qifTransaction.Amount), // Store absolute value
                    Description = qifTransaction.Description ?? qifTransaction.Payee ?? "Unknown",
                    CheckNumber = qifTransaction.CheckNumber,
                    Payee = qifTransaction.Payee,
                    TransactionHash = qifTransaction.TransactionHash,
                    CreatedAt = DateTime.Now
                };
                
                // Categorize the transaction
                var (category, transactionType) = TransactionCategorizer.CategorizeTransaction(
                    context,
                    transaction.Description, 
                    qifTransaction.Amount
                );
                
                transaction.Category = category;
                transaction.TransactionType = transactionType;
                
                context.Transactions.Add(transaction);
                newTransactionsCount++;
                
                Console.WriteLine($"NEW: {transaction.Date:yyyy-MM-dd} | {transaction.Amount:C} | {transaction.Description} | {transaction.Category}");
            }
            else
            {
                // Transaction exists - check if categorization needs updating
                var (category, transactionType) = TransactionCategorizer.CategorizeTransaction(
                    context,
                    existingTransaction.Description,
                    existingTransaction.Amount
                );
                
                bool updated = false;
                if (existingTransaction.Category != category)
                {
                    existingTransaction.Category = category;
                    updated = true;
                }
                if (existingTransaction.TransactionType != transactionType)
                {
                    existingTransaction.TransactionType = transactionType;
                    updated = true;
                }
                
                if (updated)
                {
                    updatedTransactionsCount++;
                    Console.WriteLine($"UPDATED: {existingTransaction.Date:yyyy-MM-dd} | {existingTransaction.Amount:C} | {existingTransaction.Description} | {existingTransaction.Category}");
                }
            }
        }
        
        // Save changes
        context.SaveChanges();
        
        Console.WriteLine();
        Console.WriteLine("Import complete!");
        Console.WriteLine($"New transactions: {newTransactionsCount}");
        Console.WriteLine($"Updated transactions: {updatedTransactionsCount}");
        Console.WriteLine($"Total transactions in database: {context.Transactions.Count()}");
        
        if (backupPath != null)
        {
            Console.WriteLine($"\nBackup available at: {backupPath}");
            Console.WriteLine("To rollback, use: DatabaseBackup.RestoreFromBackup(@\"" + backupPath + "\")");
        }
    }
}

void ManageCategories()
{
    using (var context = new TransactionContext())
    {
        context.Database.EnsureCreated();
        CategoryManager.InitializeDefaultCategories(context);
        
        while (true)
        {
            Console.WriteLine("\nCategory Management");
            Console.WriteLine("===================");
            Console.WriteLine("1. List all categories");
            Console.WriteLine("2. Add a new category");
            Console.WriteLine("3. Add keyword to category");
            Console.WriteLine("4. Remove keyword from category");
            Console.WriteLine("5. Remove category");
            Console.WriteLine("6. Exit");
            Console.Write("\nSelect option: ");
            var option = Console.ReadLine();
            
            switch (option)
            {
                case "1":
                    CategoryManager.ListCategories(context);
                    break;
                    
                case "2":
                    Console.Write("Enter category name: ");
                    var categoryName = Console.ReadLine();
                    Console.Write("Enter transaction type (Income/Expense): ");
                    var transactionType = Console.ReadLine();
                    CategoryManager.AddCategory(context, categoryName, transactionType);
                    break;
                    
                case "3":
                    Console.Write("Enter category name: ");
                    var catName = Console.ReadLine();
                    Console.Write("Enter keyword to add: ");
                    var keyword = Console.ReadLine();
                    CategoryManager.AddKeyword(context, catName, keyword);
                    break;
                    
                case "4":
                    Console.Write("Enter category name: ");
                    var catName2 = Console.ReadLine();
                    Console.Write("Enter keyword to remove: ");
                    var keywordToRemove = Console.ReadLine();
                    CategoryManager.RemoveKeyword(context, catName2, keywordToRemove);
                    break;
                    
                case "5":
                    Console.Write("Enter category name to remove: ");
                    var catNameToRemove = Console.ReadLine();
                    Console.Write($"Are you sure you want to remove category '{catNameToRemove}'? (y/n): ");
                    var confirm = Console.ReadLine();
                    if (confirm?.ToLower() == "y")
                    {
                        CategoryManager.RemoveCategory(context, catNameToRemove);
                    }
                    break;
                    
                case "6":
                    return;
                    
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}

