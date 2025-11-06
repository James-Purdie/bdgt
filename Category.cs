using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Category
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string TransactionType { get; set; } // "Income" or "Expense"
    
    public DateTime CreatedAt { get; set; }
    
    // Navigation property
    public virtual ICollection<CategoryKeyword> Keywords { get; set; } = new List<CategoryKeyword>();
}

