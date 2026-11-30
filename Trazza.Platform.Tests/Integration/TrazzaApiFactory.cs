using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Trazza.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

namespace Trazza.Platform.Tests.Integration;

/// <summary>
/// Hosts the API in memory with an EF Core in-memory database, so the tests do not need MySQL or AWS RDS.
/// </summary>
public class TrazzaApiFactory : WebApplicationFactory<Program>
{
    private const string TestKey = "AAECAwQFBgcICQoLDA0ODxAREhMUFRYXGBkaGxwdHh8=";

    static TrazzaApiFactory() => Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Testing");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("TokenSettings:Secret", "integration-tests-secret-with-32-chars!!");
        builder.UseSetting("PersonalData:EncryptionKey", TestKey);
        builder.UseSetting("PersonalData:HashKey", TestKey);
        builder.UseSetting("ConnectionStrings:DefaultConnection", "server=localhost;database=trazza_tests");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            var databaseName = $"trazza-tests-{Guid.NewGuid()}";
            services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase(databaseName));
        });
    }
}

internal static class ServiceCollectionTestExtensions
{
    public static void RemoveAll<T>(this IServiceCollection services)
    {
        foreach (var descriptor in services.Where(d => d.ServiceType == typeof(T)).ToList())
            services.Remove(descriptor);
    }
}
