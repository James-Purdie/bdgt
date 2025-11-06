using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

public class CategoryManager
{
    public static void InitializeDefaultCategories(TransactionContext context)
    {
        // Check if categories already exist
        if (context.Categories.Any())
            return;
        
        Console.WriteLine("Initializing default categories...");
        
        var defaultCategories = new Dictionary<string, (string Type, List<string> Keywords)>
        {
            // Income Categories
            ["Salary"] = ("Income", new List<string> { "salary", "payroll", "wages", "paycheck", "income" }),
            ["Investment"] = ("Income", new List<string> { "dividend", "interest", "investment", "stocks", "portfolio" }),
            ["Freelance"] = ("Income", new List<string> { "freelance", "contract", "consulting", "invoice" }),
            ["Rental Income"] = ("Income", new List<string> { "rent", "rental", "lease" }),
            
            // Expense Categories
            ["Groceries"] = ("Expense", new List<string> { "grocery", "supermarket", "walmart", "target", "kroger", "safeway", "food", "market" }),
            ["Restaurants"] = ("Expense", new List<string> { "restaurant", "dining", "cafe", "coffee", "starbucks", "mcdonald", "pizza", "food delivery", "uber eats", "doordash" }),
            ["Gas"] = ("Expense", new List<string> { "gas", "fuel", "petrol", "exxon", "shell", "bp", "chevron", "mobil", "sunoco" }),
            ["Transportation"] = ("Expense", new List<string> { "uber", "lyft", "taxi", "metro", "subway", "bus", "transit", "parking" }),
            ["Utilities"] = ("Expense", new List<string> { "electric", "water", "gas bill", "utility", "internet", "cable", "phone", "verizon", "at&t", "t-mobile" }),
            ["Rent/Mortgage"] = ("Expense", new List<string> { "rent", "mortgage", "housing", "apartment", "lease payment" }),
            ["Insurance"] = ("Expense", new List<string> { "insurance", "premium", "geico", "state farm", "allstate", "progressive" }),
            ["Healthcare"] = ("Expense", new List<string> { "doctor", "hospital", "pharmacy", "medical", "dental", "cvs", "walgreens", "health" }),
            ["Shopping"] = ("Expense", new List<string> { "amazon", "ebay", "store", "retail", "purchase", "shopping", "mall" }),
            ["Entertainment"] = ("Expense", new List<string> { "movie", "netflix", "spotify", "hulu", "disney", "entertainment", "streaming", "game", "steam" }),
            ["Personal Care"] = ("Expense", new List<string> { "haircut", "salon", "spa", "gym", "fitness", "personal care" }),
            ["Education"] = ("Expense", new List<string> { "tuition", "school", "education", "course", "university", "college" }),
            ["Banking"] = ("Expense", new List<string> { "fee", "atm", "overdraft", "service charge", "bank" }),
            ["Charity"] = ("Expense", new List<string> { "donation", "charity", "non-profit" }),
            ["Travel"] = ("Expense", new List<string> { "hotel", "airline", "flight", "travel", "airbnb", "booking" })
        };
        
        foreach (var categoryData in defaultCategories)
        {
            var category = new Category
            {
                Name = categoryData.Key,
                TransactionType = categoryData.Value.Type,
                CreatedAt = DateTime.Now
            };
            
            context.Categories.Add(category);
            context.SaveChanges(); // Save to get the ID
            
            foreach (var keyword in categoryData.Value.Keywords)
            {
                context.CategoryKeywords.Add(new CategoryKeyword
                {
                    CategoryId = category.Id,
                    Keyword = keyword.ToLower()
                });
            }
        }
        
        context.SaveChanges();
        Console.WriteLine($"Initialized {defaultCategories.Count} default categories.");
    }
    
    public static void AddCategory(TransactionContext context, string name, string transactionType)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Category name cannot be empty.");
            return;
        }
        
        if (transactionType != "Income" && transactionType != "Expense")
        {
            Console.WriteLine("Transaction type must be 'Income' or 'Expense'.");
            return;
        }
        
        // Check if category already exists
        var existing = context.Categories.FirstOrDefault(c => c.Name.ToLower() == name.ToLower());
        if (existing != null)
        {
            Console.WriteLine($"Category '{name}' already exists.");
            return;
        }
        
        var category = new Category
        {
            Name = name,
            TransactionType = transactionType,
            CreatedAt = DateTime.Now
        };
        
        context.Categories.Add(category);
        context.SaveChanges();
        Console.WriteLine($"Category '{name}' added successfully.");
    }
    
    public static void AddKeyword(TransactionContext context, string categoryName, string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            Console.WriteLine("Keyword cannot be empty.");
            return;
        }
        
        var category = context.Categories
            .Include(c => c.Keywords)
            .FirstOrDefault(c => c.Name.ToLower() == categoryName.ToLower());
        
        if (category == null)
        {
            Console.WriteLine($"Category '{categoryName}' not found.");
            return;
        }
        
        keyword = keyword.ToLower();
        
        // Check if keyword already exists for this category
        if (category.Keywords.Any(k => k.Keyword == keyword))
        {
            Console.WriteLine($"Keyword '{keyword}' already exists for category '{categoryName}'.");
            return;
        }
        
        context.CategoryKeywords.Add(new CategoryKeyword
        {
            CategoryId = category.Id,
            Keyword = keyword
        });
        
        context.SaveChanges();
        Console.WriteLine($"Keyword '{keyword}' added to category '{categoryName}'.");
    }
    
    public static void ListCategories(TransactionContext context)
    {
        var categories = context.Categories
            .Include(c => c.Keywords)
            .OrderBy(c => c.TransactionType)
            .ThenBy(c => c.Name)
            .ToList();
        
        if (!categories.Any())
        {
            Console.WriteLine("No categories found.");
            return;
        }
        
        Console.WriteLine("\nCategories:");
        Console.WriteLine("=".PadRight(80, '='));
        
        string currentType = null;
        foreach (var category in categories)
        {
            if (currentType != category.TransactionType)
            {
                currentType = category.TransactionType;
                Console.WriteLine($"\n{currentType} Categories:");
                Console.WriteLine("-".PadRight(80, '-'));
            }
            
            Console.WriteLine($"  {category.Name} ({category.Keywords.Count} keywords)");
            if (category.Keywords.Any())
            {
                var keywords = string.Join(", ", category.Keywords.Select(k => k.Keyword));
                Console.WriteLine($"    Keywords: {keywords}");
            }
        }
        Console.WriteLine();
    }
    
    public static void RemoveKeyword(TransactionContext context, string categoryName, string keyword)
    {
        var category = context.Categories
            .Include(c => c.Keywords)
            .FirstOrDefault(c => c.Name.ToLower() == categoryName.ToLower());
        
        if (category == null)
        {
            Console.WriteLine($"Category '{categoryName}' not found.");
            return;
        }
        
        keyword = keyword.ToLower();
        var keywordToRemove = category.Keywords.FirstOrDefault(k => k.Keyword == keyword);
        
        if (keywordToRemove == null)
        {
            Console.WriteLine($"Keyword '{keyword}' not found in category '{categoryName}'.");
            return;
        }
        
        context.CategoryKeywords.Remove(keywordToRemove);
        context.SaveChanges();
        Console.WriteLine($"Keyword '{keyword}' removed from category '{categoryName}'.");
    }
    
    public static void RemoveCategory(TransactionContext context, string categoryName)
    {
        var category = context.Categories
            .Include(c => c.Keywords)
            .FirstOrDefault(c => c.Name.ToLower() == categoryName.ToLower());
        
        if (category == null)
        {
            Console.WriteLine($"Category '{categoryName}' not found.");
            return;
        }
        
        // Remove all keywords first
        context.CategoryKeywords.RemoveRange(category.Keywords);
        
        // Remove category
        context.Categories.Remove(category);
        context.SaveChanges();
        Console.WriteLine($"Category '{categoryName}' and all its keywords removed.");
    }
}

