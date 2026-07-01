namespace ClothingStore.Application.Interfaces;

public interface IIdentityService
{
    Task<(bool Success, string UserId, string FullName, string[] Errors)> RegisterAsync(string email, string password, string firstName, string lastName);
    Task<(bool Success, string UserId, string Email, string FullName, string[] Roles, string[] Errors)> LoginAsync(string email, string password);
    Task<(bool Success, string[] Errors)> ChangePasswordAsync(string userId, string currentPassword, string newPassword);
    Task<(bool Success, string Email, string FullName, string[] Roles)> GetUserInfoAsync(string userId);
}
