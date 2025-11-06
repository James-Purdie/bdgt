using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

public class TransactionCategorizer
{
    /// <summary>
    /// Normalizes a description by removing common prefixes and suffixes like dates, numbers, etc.
    /// This allows "Internet charges 01/2005" and "Internet charges 02/2005" to both match "Internet charges"
    /// </summary>
    private static string NormalizeDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            return string.Empty;
        
        var normalized = description.Trim();
        
        // Remove common date patterns at the end
        // Matches: MM/YYYY, MM/DD/YYYY, DD/MM/YYYY, MM-DD-YYYY, etc.
        normalized = Regex.Replace(normalized, @"\s+\d{1,2}[/-]\d{1,2}[/-]?\d{0,4}$", "", RegexOptions.IgnoreCase);
        
        // Remove date patterns like "01/2005", "02/2005" at the end
        normalized = Regex.Replace(normalized, @"\s+\d{1,2}/\d{4}$", "", RegexOptions.IgnoreCase);
        
        // Remove year patterns at the end (e.g., "2024", "2025")
        normalized = Regex.Replace(normalized, @"\s+\d{4}$", "", RegexOptions.IgnoreCase);
        
        // Remove transaction numbers, reference numbers, etc. at the end
        // Matches: "REF123", "TXN-456", "ID:789", etc.
        normalized = Regex.Replace(normalized, @"\s+(REF|TXN|ID|TRX|NO)[:\s-]?\d+$", "", RegexOptions.IgnoreCase);
        
        // Remove standalone numbers at the end (e.g., "123", "456")
        normalized = Regex.Replace(normalized, @"\s+\d+$", "", RegexOptions.IgnoreCase);
        
        // Remove multiple consecutive spaces
        normalized = Regex.Replace(normalized, @"\s+", " ");
        
        // Convert to lowercase and trim
        return normalized.ToLower().Trim();
    }
    
    /// <summary>
    /// Checks if a normalized description matches a keyword.
    /// Uses word boundary matching for better accuracy.
    /// </summary>
    private static bool MatchesKeyword(string normalizedDescription, string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return false;
        
        // Direct contains match (for multi-word keywords like "internet charges")
        if (normalizedDescription.Contains(keyword))
            return true;
        
        // Word boundary match for single words (e.g., "gas" matches "gas" but not "gasoline")
        // Split by spaces and check if any word matches
        var descriptionWords = normalizedDescription.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        var keywordWords = keyword.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        
        // If keyword is a single word, check if any description word matches it
        if (keywordWords.Length == 1)
        {
            return descriptionWords.Any(word => word.Equals(keywordWords[0], StringComparison.OrdinalIgnoreCase));
        }
        
        // For multi-word keywords, check if all keyword words appear in order
        int keywordIndex = 0;
        foreach (var word in descriptionWords)
        {
            if (word.Equals(keywordWords[keywordIndex], StringComparison.OrdinalIgnoreCase))
            {
                keywordIndex++;
                if (keywordIndex >= keywordWords.Length)
                    return true;
            }
        }
        
        return false;
    }
    
    public static (string Category, string TransactionType) CategorizeTransaction(
        TransactionContext context, 
        string description, 
        decimal amount)
    {
        if (string.IsNullOrWhiteSpace(description))
            return (null, "Unknown");
        
        // Normalize the description to remove prefixes/suffixes
        var normalizedDescription = NormalizeDescription(description);
        
        if (string.IsNullOrWhiteSpace(normalizedDescription))
            return (null, "Unknown");
        
        // Load categories from database
        var categories = context.Categories
            .Include(c => c.Keywords)
            .ToList();
        
        // Determine if it's income or expense based on amount and income keywords
        var incomeKeywords = categories
            .Where(c => c.TransactionType == "Income")
            .SelectMany(c => c.Keywords.Select(k => k.Keyword))
            .ToList();
        
        // Check if normalized description matches any income keyword
        bool isIncome = amount < 0 || incomeKeywords.Any(k => MatchesKeyword(normalizedDescription, k));
        
        // Search for category matches using normalized description
        var relevantCategories = categories
            .Where(c => c.TransactionType == (isIncome ? "Income" : "Expense"))
            .ToList();
        
        foreach (var category in relevantCategories)
        {
            if (category.Keywords.Any(keyword => MatchesKeyword(normalizedDescription, keyword.Keyword)))
            {
                return (category.Name, category.TransactionType);
            }
        }
        
        // Default categorization
        return (isIncome ? "Other Income" : "Other Expense", isIncome ? "Income" : "Expense");
    }
}

