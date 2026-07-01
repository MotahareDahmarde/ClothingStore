using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Features.Authentication.DTOs;
using ClothingStore.Application.Interfaces;
using MediatR;

namespace ClothingStore.Application.Features.Authentication.Commands.Login;

public class LoginHandler : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    private readonly IIdentityService _identityService;
    private readonly IJwtTokenService _jwtTokenService;

    public LoginHandler(IIdentityService identityService, IJwtTokenService jwtTokenService)
    {
        _identityService = identityService;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<Result<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Request;

        var (success, userId, email, fullName, roles, errors) = await _identityService.LoginAsync(dto.Email, dto.Password);

        if (!success)
            return Result<AuthResponse>.Failure(string.Join(", ", errors));

        var token = await _jwtTokenService.GenerateTokenAsync(userId, email, roles);

        var response = new AuthResponse(
            Token: token,
            Email: email,
            FullName: fullName,
            Expiration: DateTime.UtcNow.AddHours(24)
        );

        return Result<AuthResponse>.Success(response);
    }
}
