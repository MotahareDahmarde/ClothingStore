using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Authentication.DTOs;
using MediatR;

namespace ClothingStore.Application.Features.Authentication.Commands.ChangePassword;

public record ChangePasswordCommand(ChangePasswordRequest Request, string UserId) : IRequest<Result<bool>>;
