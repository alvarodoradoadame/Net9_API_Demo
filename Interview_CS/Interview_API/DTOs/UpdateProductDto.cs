using System.ComponentModel.DataAnnotations;

namespace Interview_API.DTOs;

public class UpdateProductDto
{
    [MaxLength(50)]
    public string Name { get; set; }
    [Range(0, 1000)]
    public decimal Price { get; set; }
    [Range(0, 1000)]
    public int Stock { get; set; }
}