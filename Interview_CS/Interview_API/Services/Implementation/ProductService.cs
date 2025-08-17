using Interview_API.Data;
using Interview_API.DTOs;
using Interview_API.Models;
using Interview_API.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace Interview_API.Services.Implementation;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }
    
    /// <summary>
    /// 
    /// </summary>
    /// <param name="name"></param>
    /// <param name="pageNumber"></param>
    /// <param name="pageSize"></param>
    /// <returns></returns>
    public async Task<IEnumerable<ProductDto>> GetAllAsync(string? name, int pageNumber, int pageSize)
    {
        var query = _context.Products.AsQueryable();
        
        if(!string.IsNullOrWhiteSpace(name))
            query = query.Where(p => p.Name.ToLower().Contains(name.ToLower()));
        
        var products = await query
            .Skip((pageNumber - 1) * pageSize) //Pagination
            .Take(pageSize) //Pagination
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock
            }).ToListAsync();
        
        return products;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null) return null;
        
        ProductDto productDto = new ProductDto()
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Stock = product.Stock
        };
        
        return productDto;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="product"></param>
    /// <returns></returns>
    public async Task<ProductDto> CreateAsync(CreateProductDto product)
    {
        var itemCreated = await _context.Products.AddAsync(new Product
        {
            Name = product.Name,
            Price = product.Price,
            Stock = product.Stock
        });
        
        await _context.SaveChangesAsync();
        
        ProductDto result = new ProductDto()
        {
            Id = itemCreated.Entity.Id,
            Name = itemCreated.Entity.Name,
            Price = itemCreated.Entity.Price,
            Stock = itemCreated.Entity.Stock
        };
        
        return result;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="product"></param>
    /// <returns></returns>
    public async Task<ProductDto?> UpdateAsync(int id, UpdateProductDto product)
    {
        var item = await _context.Products.FindAsync(id);
        if (item == null)
            return null;
        
        item.Name = product.Name;
        item.Price = product.Price;
        item.Stock = product.Stock;
        
        await _context.SaveChangesAsync();
        
        return new ProductDto()
        {
            Id = item.Id,
            Name = item.Name,
            Price = item.Price,
            Stock = item.Stock
        };
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
            return false;
        
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }
}