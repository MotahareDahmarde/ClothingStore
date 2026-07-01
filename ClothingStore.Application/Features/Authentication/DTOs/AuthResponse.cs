namespace ClothingStore.Application.Features.Authentication.DTOs;

public record AuthResponse(
    string Token,
    string Email,
    string FullName,
    DateTime Expiration
);
