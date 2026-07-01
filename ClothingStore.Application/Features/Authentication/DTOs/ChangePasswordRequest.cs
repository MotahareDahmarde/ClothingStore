namespace ClothingStore.Application.Features.Authentication.DTOs;

public record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword
);
