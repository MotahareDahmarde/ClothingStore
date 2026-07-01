using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Categories.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Categories.Queries.GetCategoryById;

public record GetCategoryByIdQuery(int Id) : IRequest<Result<CategoryDto>>;
