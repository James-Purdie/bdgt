using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Transaction
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public DateTime Date { get; set; }
    
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }
    
    [Required]
    [MaxLength(500)]
    public string Description { get; set; }
    
    [MaxLength(100)]
    public string Category { get; set; }
    
    [MaxLength(50)]
    public string TransactionType { get; set; } // "Expense" or "Income"
    
    [MaxLength(100)]
    public string CheckNumber { get; set; }
    
    [MaxLength(100)]
    public string Payee { get; set; }
    
    // Used to identify duplicate transactions
    [MaxLength(500)]
    public string TransactionHash { get; set; }
    
    public DateTime CreatedAt { get; set; }
}

