using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Categories.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Categories.Queries.GetAllCategories;

public record GetAllCategoriesQuery : IRequest<Result<List<CategoryDto>>>;
