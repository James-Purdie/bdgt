using Microsoft.EntityFrameworkCore;
using System;

public class TransactionContext : DbContext
{
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<CategoryKeyword> CategoryKeywords { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Use SQLite for simplicity - can be changed to SQL Server or other databases
        optionsBuilder.UseSqlite("Data Source=transactions.db");
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>()
            .HasIndex(t => t.TransactionHash)
            .IsUnique();
            
        modelBuilder.Entity<Transaction>()
            .HasIndex(t => new { t.Date, t.Amount, t.Description });
            
        modelBuilder.Entity<Category>()
            .HasIndex(c => c.Name)
            .IsUnique();
            
        modelBuilder.Entity<CategoryKeyword>()
            .HasIndex(k => new { k.CategoryId, k.Keyword })
            .IsUnique();
    }
}

