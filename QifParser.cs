using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

public class QifTransaction
{
    public DateTime Date { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
    public string CheckNumber { get; set; }
    public string Payee { get; set; }
    public string Category { get; set; }
    public string TransactionHash { get; set; }
}

public class QifParser
{
    public static List<QifTransaction> ParseFile(string filePath)
    {
        var transactions = new List<QifTransaction>();
        var lines = File.ReadAllLines(filePath);
        
        QifTransaction currentTransaction = null;
        
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;
                
            var firstChar = line[0];
            var value = line.Length > 1 ? line.Substring(1) : string.Empty;
            
            switch (firstChar)
            {
                case '^': // End of transaction
                    if (currentTransaction != null)
                    {
                        currentTransaction.TransactionHash = GenerateHash(currentTransaction);
                        transactions.Add(currentTransaction);
                        currentTransaction = null;
                    }
                    break;
                    
                case 'D': // Date
                    if (currentTransaction == null)
                        currentTransaction = new QifTransaction();
                    currentTransaction.Date = ParseDate(value);
                    break;
                    
                case 'T': // Amount
                    if (currentTransaction == null)
                        currentTransaction = new QifTransaction();
                    currentTransaction.Amount = ParseAmount(value);
                    break;
                    
                case 'P': // Payee
                    if (currentTransaction == null)
                        currentTransaction = new QifTransaction();
                    currentTransaction.Payee = value;
                    break;
                    
                case 'M': // Memo/Description
                    if (currentTransaction == null)
                        currentTransaction = new QifTransaction();
                    currentTransaction.Description = value;
                    break;
                    
                case 'N': // Check number
                    if (currentTransaction == null)
                        currentTransaction = new QifTransaction();
                    currentTransaction.CheckNumber = value;
                    break;
                    
                case 'L': // Category
                    if (currentTransaction == null)
                        currentTransaction = new QifTransaction();
                    currentTransaction.Category = value;
                    break;
            }
        }
        
        // Handle last transaction if file doesn't end with ^
        if (currentTransaction != null)
        {
            currentTransaction.TransactionHash = GenerateHash(currentTransaction);
            transactions.Add(currentTransaction);
        }
        
        return transactions;
    }
    
    private static DateTime ParseDate(string dateStr)
    {
        // QIF date format is typically MM/DD/YYYY or MM/DD/YY
        if (DateTime.TryParse(dateStr, out DateTime result))
            return result;
            
        // Try common formats
        var formats = new[] { "MM/dd/yyyy", "MM/dd/yy", "M/d/yyyy", "M/d/yy" };
        foreach (var format in formats)
        {
            if (DateTime.TryParseExact(dateStr, format, null, System.Globalization.DateTimeStyles.None, out result))
                return result;
        }
        
        return DateTime.MinValue;
    }
    
    private static decimal ParseAmount(string amountStr)
    {
        if (decimal.TryParse(amountStr, out decimal result))
            return result;
        return 0;
    }
    
    private static string GenerateHash(QifTransaction transaction)
    {
        // Create a hash based on date, amount, description, and check number to identify duplicates
        var hashString = $"{transaction.Date:yyyy-MM-dd}|{transaction.Amount}|{transaction.Description}|{transaction.CheckNumber}";
        using (var sha256 = SHA256.Create())
        {
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(hashString));
            return Convert.ToBase64String(hashBytes);
        }
    }
}

