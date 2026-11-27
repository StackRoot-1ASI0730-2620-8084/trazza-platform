using Microsoft.EntityFrameworkCore;
using Trazza.Platform.Execution.Domain.Model.Aggregates;
using Trazza.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

namespace Trazza.Platform.Execution.Infrastructure.Persistence.EntityFrameworkCore.Seeding;

/// <summary>
/// Fills the IoT device stock with simulated devices when it is empty, so plans with IoT monitoring can be subscribed.
/// </summary>
public static class IotDeviceSeeder
{
    public const int SimulatedDeviceCount = 20;

    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (await context.Set<IotDevice>().AnyAsync(cancellationToken)) return;

        var devices = Enumerable.Range(1, SimulatedDeviceCount)
            .Select(number => new IotDevice($"SIM-IOT-{number:D3}"));
        await context.Set<IotDevice>().AddRangeAsync(devices, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}
