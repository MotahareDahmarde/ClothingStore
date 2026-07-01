using FluentAssertions;
using System.Net;
using System.Net.Http.Json;

namespace ClothingStore.Tests.IntegrationTests;

public class AuthApiTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public AuthApiTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Register_ValidRequest_ReturnsOk()
    {
        var client = _factory.CreateClient();
        var request = new
        {
            email = $"newuser_{Guid.NewGuid():N}@test.com",
            password = "NewUser@123",
            firstName = "New",
            lastName = "User"
        };

        var response = await client.PostAsJsonAsync("/api/auth/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("token");
    }

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsBadRequest()
    {
        var client = _factory.CreateClient();
        var email = $"duplicate_{Guid.NewGuid():N}@test.com";
        var request = new { email, password = "Pass@123", firstName = "Test", lastName = "User" };
        
        await client.PostAsJsonAsync("/api/auth/register", request);
        var response = await client.PostAsJsonAsync("/api/auth/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsOk()
    {
        var client = _factory.CreateClient();
        var email = $"loginuser_{Guid.NewGuid():N}@test.com";
        await client.PostAsJsonAsync("/api/auth/register", new
        {
            email,
            password = "LoginPass@123",
            firstName = "Login",
            lastName = "User"
        });
        
        var response = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email,
            password = "LoginPass@123"
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("token");
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();
        var email = $"wrongpw_{Guid.NewGuid():N}@test.com";
        await client.PostAsJsonAsync("/api/auth/register", new
        {
            email,
            password = "CorrectPass@123",
            firstName = "Wrong",
            lastName = "Password"
        });

        var response = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email,
            password = "WrongPass@123"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_NonExistentUser_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "nonexistent@test.com",
            password = "WrongPass1!"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Me_WithoutToken_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/auth/me");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Me_WithToken_ReturnsOk()
    {
        var client = _factory.CreateAuthenticatedClient();

        var response = await client.GetAsync("/api/auth/me");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("email");
        content.Should().Contain("roles");
    }

    [Fact]
    public async Task ChangePassword_WithoutToken_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/change-password", new
        {
            currentPassword = "OldPass1!",
            newPassword = "NewPass1!"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
