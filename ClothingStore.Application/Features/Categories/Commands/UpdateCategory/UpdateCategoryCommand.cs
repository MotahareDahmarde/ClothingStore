using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Categories.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Categories.Commands.UpdateCategory;

public record UpdateCategoryCommand(int Id, UpdateCategoryRequest Request) : IRequest<Result<CategoryDto>>;
