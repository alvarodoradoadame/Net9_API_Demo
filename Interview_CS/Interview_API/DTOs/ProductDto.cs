using System.ComponentModel.DataAnnotations;

namespace Interview_API.DTOs;

public class ProductDto
{
    public int Id { get; set; }
    [Required, MaxLength(50)]
    public string Name { get; set; }
    [Required, Range(0, 1000)]
    public decimal Price { get; set; }
    [Range(0, 1000)]
    public int Stock { get; set; }
}