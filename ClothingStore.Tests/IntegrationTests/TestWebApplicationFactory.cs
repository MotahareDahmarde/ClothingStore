using System.Net.Http.Json;
using ClothingStore.Domain.Entities;
using ClothingStore.Persistence.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ClothingStore.Tests.IntegrationTests;

public class TestWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private static int _dbCounter = 0;
    private readonly string _dbName;
    private string _jwtToken = string.Empty;
    private string _adminJwtToken = string.Empty;

    public string JwtToken => _jwtToken;
    public string AdminJwtToken => _adminJwtToken;

    public TestWebApplicationFactory()
    {
        _dbName = $"TestDb_{Interlocked.Increment(ref _dbCounter)}";
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptorsToRemove = services.Where(d =>
                d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                d.ServiceType == typeof(AppDbContext) ||
                d.ServiceType.Name.Contains("DbContextOptions") ||
                d.ServiceType.Name.Contains("SqlServer")).ToList();

            foreach (var descriptor in descriptorsToRemove)
                services.Remove(descriptor);

            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase(_dbName));
        });
    }

    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await context.Database.EnsureCreatedAsync();

        await SeedRolesAsync(context);
        await SeedTestDataAsync(context);

        _jwtToken = await RegisterAndLoginAsync("customer@test.com", "Customer@123");
        _adminJwtToken = await RegisterAndLoginAsync("admin@test.com", "Admin@123");
    }

    public new async Task DisposeAsync()
    {
        await Task.CompletedTask;
    }

    private async Task SeedRolesAsync(AppDbContext context)
    {
        if (!context.Roles.Any())
        {
            context.Roles.AddRange(
                new IdentityRole { Id = "1", Name = "Admin", NormalizedName = "ADMIN", ConcurrencyStamp = "1" },
                new IdentityRole { Id = "2", Name = "Manager", NormalizedName = "MANAGER", ConcurrencyStamp = "2" },
                new IdentityRole { Id = "3", Name = "Customer", NormalizedName = "CUSTOMER", ConcurrencyStamp = "3" }
            );
            await context.SaveChangesAsync();
        }
    }

    private async Task SeedTestDataAsync(AppDbContext context)
    {
        if (!context.Brands.Any())
        {
            context.Brands.Add(new Brand { Id = 1, Name = "Nike", CreatedAt = DateTime.UtcNow });
            context.Categories.Add(new Category { Id = 1, Name = "Shoes", CreatedAt = DateTime.UtcNow });
            context.Products.Add(new Product
            {
                Id = 1,
                Name = "Air Max 90",
                Description = "Classic Nike shoes",
                Price = 129.99m,
                IsActive = true,
                BrandId = 1,
                CategoryId = 1,
                CreatedAt = DateTime.UtcNow
            });
            context.ProductImages.Add(new ProductImage
            {
                Id = 1,
                ImageUrl = "https://example.com/image.jpg",
                ProductId = 1,
                CreatedAt = DateTime.UtcNow
            });
            context.ProductVariants.Add(new ProductVariant
            {
                Id = 1,
                Size = "10",
                Color = "White",
                Sku = "AM90-WHT-10",
                Price = 129.99m,
                StockQuantity = 50,
                IsActive = true,
                ProductId = 1,
                CreatedAt = DateTime.UtcNow
            });
            await context.SaveChangesAsync();
        }
    }

    private async Task<string> RegisterAndLoginAsync(string email, string password)
    {
        var client = CreateClient();

        var registerRequest = new
        {
            email,
            password,
            firstName = email.Split('@')[0],
            lastName = "Test"
        };

        await client.PostAsJsonAsync("/api/auth/register", registerRequest);

        var loginRequest = new { email, password };
        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", loginRequest);
        loginResponse.EnsureSuccessStatusCode();

        var content = await loginResponse.Content.ReadAsStringAsync();
        using var doc = System.Text.Json.JsonDocument.Parse(content);
        var token = doc.RootElement.GetProperty("token").GetString();
        return token!;
    }

    public HttpClient CreateAuthenticatedClient()
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _jwtToken);
        return client;
    }

    public HttpClient CreateAdminAuthenticatedClient()
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _adminJwtToken);
        return client;
    }
}
