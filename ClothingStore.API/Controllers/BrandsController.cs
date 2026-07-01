using ClothingStore.Application.Features.Brands.Commands.CreateBrand;
using ClothingStore.Application.Features.Brands.Commands.DeleteBrand;
using ClothingStore.Application.Features.Brands.Commands.UpdateBrand;
using ClothingStore.Application.Features.Brands.DTOs;
using ClothingStore.Application.Features.Brands.Queries.GetAllBrands;
using ClothingStore.Application.Features.Brands.Queries.GetBrandById;
using ClothingStore.Application.Features.Brands.Queries.GetBrands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClothingStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BrandsController : ControllerBase
{
    private readonly IMediator _mediator;

    public BrandsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetBrands([FromQuery] GetBrandsQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllBrands()
    {
        var result = await _mediator.Send(new GetAllBrandsQuery());
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetBrandById(int id)
    {
        var result = await _mediator.Send(new GetBrandByIdQuery(id));
        return Ok(result);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateBrand([FromBody] CreateBrandRequest request)
    {
        var result = await _mediator.Send(new CreateBrandCommand(request));
        return CreatedAtAction(nameof(GetBrandById), new { id = result.Data?.Id }, result);
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateBrand(int id, [FromBody] UpdateBrandRequest request)
    {
        var result = await _mediator.Send(new UpdateBrandCommand(id, request));
        return Ok(result);
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBrand(int id)
    {
        var result = await _mediator.Send(new DeleteBrandCommand(id));
        return Ok(result);
    }
}
