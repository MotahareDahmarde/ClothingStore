using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Authentication.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Authentication.Commands.Register;

public record RegisterCommand(RegisterRequest Request) : IRequest<Result<AuthResponse>>;
