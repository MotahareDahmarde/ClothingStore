using ClothingStore.Application.Common.Models;
using ClothingStore.Application.Interfaces;
using MediatR;

namespace ClothingStore.Application.Features.Authentication.Commands.ChangePassword;

public class ChangePasswordHandler : IRequestHandler<ChangePasswordCommand, Result<bool>>
{
    private readonly IIdentityService _identityService;

    public ChangePasswordHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<Result<bool>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var (success, errors) = await _identityService.ChangePasswordAsync(
            request.UserId, request.Request.CurrentPassword, request.Request.NewPassword);

        if (!success)
            return Result<bool>.Failure(string.Join(", ", errors));

        return Result<bool>.Success(true);
    }
}
