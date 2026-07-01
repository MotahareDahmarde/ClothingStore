using ClothingStore.Application.Interfaces;
using ClothingStore.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace ClothingStore.Infrastructure.Services;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public IdentityService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task<(bool Success, string UserId, string FullName, string[] Errors)> RegisterAsync(
        string email, string password, string firstName, string lastName)
    {
        var existingUser = await _userManager.FindByEmailAsync(email);
        if (existingUser != null)
            return (false, string.Empty, string.Empty, new[] { "A user with this email already exists." });

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToArray();
            return (false, string.Empty, string.Empty, errors);
        }

        await _userManager.AddToRoleAsync(user, "Customer");

        return (true, user.Id, $"{firstName} {lastName}", Array.Empty<string>());
    }

    public async Task<(bool Success, string UserId, string Email, string FullName, string[] Roles, string[] Errors)> LoginAsync(
        string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return (false, string.Empty, string.Empty, string.Empty, Array.Empty<string>(), new[] { "Invalid email or password." });

        var result = await _signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: false);
        if (!result.Succeeded)
            return (false, string.Empty, string.Empty, string.Empty, Array.Empty<string>(), new[] { "Invalid email or password." });

        var roles = await _userManager.GetRolesAsync(user);
        var fullName = $"{user.FirstName} {user.LastName}";
        return (true, user.Id, user.Email!, fullName, roles.ToArray(), Array.Empty<string>());
    }

    public async Task<(bool Success, string[] Errors)> ChangePasswordAsync(
        string userId, string currentPassword, string newPassword)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return (false, new[] { "User not found." });

        var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToArray();
            return (false, errors);
        }

        return (true, Array.Empty<string>());
    }

    public async Task<(bool Success, string Email, string FullName, string[] Roles)> GetUserInfoAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return (false, string.Empty, string.Empty, Array.Empty<string>());

        var roles = await _userManager.GetRolesAsync(user);
        var fullName = $"{user.FirstName} {user.LastName}";
        return (true, user.Email!, fullName, roles.ToArray());
    }
}
