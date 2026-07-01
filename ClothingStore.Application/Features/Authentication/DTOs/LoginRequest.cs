namespace ClothingStore.Application.Features.Authentication.DTOs;

public record LoginRequest(
    string Email,
    string Password
);
