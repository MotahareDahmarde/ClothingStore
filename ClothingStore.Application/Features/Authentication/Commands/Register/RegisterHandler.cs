using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Authentication.DTOs;
using ClothingStore.Application.Interfaces;
using MediatR;

namespace ClothingStore.Application.Features.Authentication.Commands.Register;

public class RegisterHandler : IRequestHandler<RegisterCommand, Result<AuthResponse>>
{
    private readonly IIdentityService _identityService;
    private readonly IJwtTokenService _jwtTokenService;

    public RegisterHandler(IIdentityService identityService, IJwtTokenService jwtTokenService)
    {
        _identityService = identityService;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<Result<AuthResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Request;

        var (success, userId, fullName, errors) = await _identityService.RegisterAsync(
            dto.Email, dto.Password, dto.FirstName, dto.LastName);

        if (!success)
            return Result<AuthResponse>.Failure(string.Join(", ", errors));

        var roles = new[] { "Customer" };
        var token = await _jwtTokenService.GenerateTokenAsync(userId, dto.Email, roles);

        var response = new AuthResponse(
            Token: token,
            Email: dto.Email,
            FullName: fullName,
            Expiration: DateTime.UtcNow.AddHours(24)
        );

        return Result<AuthResponse>.Success(response);
    }
}
