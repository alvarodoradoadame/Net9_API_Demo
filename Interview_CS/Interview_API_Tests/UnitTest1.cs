using Interview_API.Controllers;
using Interview_API.DTOs;
using Interview_API.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Interview_API_Tests;

public class ProductControllerTests
{
    private readonly Mock<IProductService> _mockService;
    private readonly ProductsController _controller;

    public ProductControllerTests()
    {
        _mockService = new Mock<IProductService>();
        _controller = new ProductsController(_mockService.Object);
    }
    
    [Fact]
    public async Task GetProduct_ReturnsOk_whenProductExists()
    {
        //Arrange
        var product = new ProductDto {Id = 1, Name = "Test", Price = 100, Stock = 1};
        _mockService.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(product);
        
        //Act
        var result = await _controller.GetProduct(1);
        
        //Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProduct = Assert.IsType<ProductDto>(okResult.Value);
        Assert.Equal(product.Id, returnedProduct.Id);
        Assert.Equal(product.Name, returnedProduct.Name);
    }

    [Fact]
    public async Task GetProduct_ReturnsNotFound_whenProductDoesNotExist()
    {
        _mockService.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(null as ProductDto);
        
        var result = await _controller.GetProduct(1);
        
        Assert.IsType<NotFoundResult>(result);
    }
}