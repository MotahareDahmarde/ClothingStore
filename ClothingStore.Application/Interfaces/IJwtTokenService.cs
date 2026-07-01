namespace ClothingStore.Application.Interfaces;

public interface IJwtTokenService
{
    Task<string> GenerateTokenAsync(string userId, string email, IList<string> roles);
}
