using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Categories.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Categories.Commands.CreateCategory;

public record CreateCategoryCommand(CreateCategoryRequest Request) : IRequest<Result<CategoryDto>>;
