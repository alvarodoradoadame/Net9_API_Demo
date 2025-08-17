using Interview_API.DTOs;
using Interview_API.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Interview_API.Controllers;

[ApiController]
[Route("api/products/")]
public class ProductsController(IProductService productService) : ControllerBase
{
    [SwaggerOperation(Summary = "Get all products", Tags = ["Products"])]
    [SwaggerResponse(200, "Success - Returns a list of products")]
    [HttpGet]
    [Route("")]
    public async Task<IActionResult> GetProducts(
        [SwaggerParameter("Product's name filter")]string? nameFilter, 
        [SwaggerParameter("Page number")]int pageNumber = 1, 
        [SwaggerParameter("Number of products per page")]int pageSize = 10)
    {
        if(pageNumber < 1) pageNumber = 1; //Controls for bad input
        if (pageSize < 1) pageSize = 10;
        
        var productList = await productService.GetAllAsync(nameFilter, pageNumber, pageSize);
        return Ok(productList);
    }
    
    [HttpGet]
    [Route("{id}")]
    [SwaggerOperation(Summary = "Get a product by its Id", Tags = ["Products"])]
    [SwaggerResponse(200, "Success - Product by its Id")]
    [SwaggerResponse(404, "NotFound - Product by its Id not found")]
    public async Task<IActionResult> GetProduct(
        [SwaggerParameter("Product's Id")]int id)
    {
        var product = await productService.GetByIdAsync(id);
        
        if(product == null)
            return NotFound();
        
        return Ok(product);
    }

    [HttpPost]
    [Route("")]
    [SwaggerOperation(Summary = "Create a new product", Tags = ["Products"])]
    [SwaggerResponse(201, "Success - Product created")]
    [SwaggerResponse(400, "Bad Request - Product is invalid")]
    public async Task<IActionResult> CreateProduct(
        [FromBody][SwaggerRequestBody("", Description = "Create product model", Required = true)]CreateProductDto model)
    {
        //This model validation is not needed at this point as [ApiController] enables it automatically based on the 
        //model attributes (Required, Range...)
        if (!ModelState.IsValid) 
            return BadRequest(ModelState);
        
        var result = await productService.CreateAsync(model);
        
        return CreatedAtAction(nameof(GetProduct), new { id = result.Id }, result);
    }

    /// <summary>
    /// Update an existing product.
    /// </summary>
    /// <param name="id">Id of the product</param>
    /// <param name="model">Model for update a product</param>
    /// <response code="200">Success - Product updated</response>
    /// <response code="404">NotFound - Product not found</response>
    /// <response code="400">BadRequest - The model is not valid</response>
    [HttpPut]
    [Route("{id}")]
    public async Task<IActionResult> UpdateProduct([FromQuery]int id, [FromBody]UpdateProductDto model)
    {
        if (!ModelState.IsValid) 
            return BadRequest(ModelState);
        
        var result = await productService.UpdateAsync(id, model);
        if(result == null)
            return NotFound();
        return Ok(result);
    }

    /// <summary>
    /// Delete an existing product.
    /// </summary>
    /// <param name="id">Id of the product</param>
    [HttpDelete]
    [Route("{id}")]
    [SwaggerResponse(204, "NoContent - Product deleted")]
    [SwaggerResponse(404, "NotFound - Product not found")]
    public async Task<IActionResult> DeleteProduct([FromQuery]int id)
    {
        var result = await productService.DeleteAsync(id);
        if(!result)
            return NotFound();
        
        return NoContent();
    }
}