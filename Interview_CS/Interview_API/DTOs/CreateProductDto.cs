using System.ComponentModel.DataAnnotations;

namespace Interview_API.DTOs;

public class CreateProductDto
{
    /// <example>Laptop NT654</example>
    [Required, MaxLength(50)]
    public required string Name { get; set; }
    
    /// <example>155.65</example>
    [Required, Range(0, 1000)]
    public decimal Price { get; set; }
    
    /// <example>256</example>
    [Range(0, 1000)]
    public int Stock { get; set; }
}