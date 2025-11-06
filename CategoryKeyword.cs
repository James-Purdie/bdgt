using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class CategoryKeyword
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public int CategoryId { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Keyword { get; set; }
    
    // Navigation property
    [ForeignKey("CategoryId")]
    public virtual Category Category { get; set; }
}

