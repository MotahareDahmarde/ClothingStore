using ClothingStore.Application.Features.Products.Commands.CreateProduct;
using ClothingStore.Application.Features.Products.Commands.DeleteProduct;
using ClothingStore.Application.Features.Products.Commands.UpdateProduct;
using ClothingStore.Application.Features.Products.DTOs;
using ClothingStore.Application.Features.Products.Queries.GetProductById;
using ClothingStore.Application.Features.Products.Queries.GetProducts;
using ClothingStore.Application.Features.Products.Queries.GetProductsByBrand;
using ClothingStore.Application.Features.Products.Queries.GetProductsByCategory;
using ClothingStore.Application.Features.ProductImages.Commands.CreateProductImage;
using ClothingStore.Application.Features.ProductImages.Commands.DeleteProductImage;
using ClothingStore.Application.Features.ProductImages.Commands.UpdateProductImage;
using ClothingStore.Application.Features.ProductImages.DTOs;
using ClothingStore.Application.Features.ProductImages.Queries.GetProductImagesByProduct;
using ClothingStore.Application.Features.ProductVariants.Commands.CreateProductVariant;
using ClothingStore.Application.Features.ProductVariants.Commands.DeleteProductVariant;
using ClothingStore.Application.Features.ProductVariants.Commands.UpdateProductVariant;
using ClothingStore.Application.Features.ProductVariants.DTOs;
using ClothingStore.Application.Features.ProductVariants.Queries.GetProductVariantsByProduct;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClothingStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts([FromQuery] GetProductsQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProductById(int id)
    {
        var result = await _mediator.Send(new GetProductByIdQuery(id));
        return Ok(result);
    }

    [HttpGet("category/{categoryId:int}")]
    public async Task<IActionResult> GetProductsByCategory(int categoryId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _mediator.Send(new GetProductsByCategoryQuery(categoryId, pageNumber, pageSize));
        return Ok(result);
    }

    [HttpGet("brand/{brandId:int}")]
    public async Task<IActionResult> GetProductsByBrand(int brandId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _mediator.Send(new GetProductsByBrandQuery(brandId, pageNumber, pageSize));
        return Ok(result);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request)
    {
        var result = await _mediator.Send(new CreateProductCommand(request));
        return CreatedAtAction(nameof(GetProductById), new { id = result.Data?.Id }, result);
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductRequest request)
    {
        var result = await _mediator.Send(new UpdateProductCommand(id, request));
        return Ok(result);
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var result = await _mediator.Send(new DeleteProductCommand(id));
        return Ok(result);
    }

    [HttpGet("{productId:int}/variants")]
    public async Task<IActionResult> GetVariants(int productId)
    {
        var result = await _mediator.Send(new GetProductVariantsByProductQuery(productId));
        return Ok(result);
    }

    [Authorize]
    [HttpPost("variants")]
    public async Task<IActionResult> CreateVariant([FromBody] CreateProductVariantRequest request)
    {
        var result = await _mediator.Send(new CreateProductVariantCommand(request));
        return CreatedAtAction(nameof(GetVariants), new { productId = request.ProductId }, result);
    }

    [Authorize]
    [HttpPut("variants/{id:int}")]
    public async Task<IActionResult> UpdateVariant(int id, [FromBody] UpdateProductVariantRequest request)
    {
        var result = await _mediator.Send(new UpdateProductVariantCommand(id, request));
        return Ok(result);
    }

    [Authorize]
    [HttpDelete("variants/{id:int}")]
    public async Task<IActionResult> DeleteVariant(int id)
    {
        var result = await _mediator.Send(new DeleteProductVariantCommand(id));
        return Ok(result);
    }

    [HttpGet("{productId:int}/images")]
    public async Task<IActionResult> GetImages(int productId)
    {
        var result = await _mediator.Send(new GetProductImagesByProductQuery(productId));
        return Ok(result);
    }

    [Authorize]
    [HttpPost("images")]
    public async Task<IActionResult> CreateImage([FromBody] CreateProductImageRequest request)
    {
        var result = await _mediator.Send(new CreateProductImageCommand(request));
        return CreatedAtAction(nameof(GetImages), new { productId = request.ProductId }, result);
    }

    [Authorize]
    [HttpPut("images/{id:int}")]
    public async Task<IActionResult> UpdateImage(int id, [FromBody] UpdateProductImageRequest request)
    {
        var result = await _mediator.Send(new UpdateProductImageCommand(id, request));
        return Ok(result);
    }

    [Authorize]
    [HttpDelete("images/{id:int}")]
    public async Task<IActionResult> DeleteImage(int id)
    {
        var result = await _mediator.Send(new DeleteProductImageCommand(id));
        return Ok(result);
    }
}
