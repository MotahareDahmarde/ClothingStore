using ClothingStore.Application.Common.Models;
using MediatR;

namespace ClothingStore.Application.Features.Categories.Commands.DeleteCategory;

public record DeleteCategoryCommand(int Id) : IRequest<Result>;
