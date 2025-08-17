using Interview_API.DTOs;

namespace Interview_API.Services.Interface;

public interface IProductService
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="name"></param>
    /// <param name="pageNumber"></param>
    /// <param name="pageSize"></param>
    /// <returns></returns>
    Task<IEnumerable<ProductDto>> GetAllAsync(string? name, int pageNumber, int pageSize);
    Task<ProductDto?> GetByIdAsync(int id);
    Task<ProductDto> CreateAsync(CreateProductDto product);
    Task<ProductDto?> UpdateAsync(int id, UpdateProductDto product);
    Task<bool> DeleteAsync(int id);
}