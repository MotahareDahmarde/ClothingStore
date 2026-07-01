using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Authentication.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Authentication.Commands.Login;

public record LoginCommand(LoginRequest Request) : IRequest<Result<AuthResponse>>;
