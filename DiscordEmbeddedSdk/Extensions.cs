using Microsoft.Extensions.DependencyInjection;

namespace DiscordEmbeddedSdk;

/// <summary>
/// Extension methods for registering Discord Embedded App SDK services.
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Registers <see cref="DiscordSdkService"/> as a scoped service in the dependency injection container.
    /// </summary>
    /// <param name="collection">The <see cref="IServiceCollection"/> to add the service to.</param>
    public static void AddDiscordEmbeddedSdk(this IServiceCollection collection)
    {
        collection.AddScoped<DiscordSdkService>();
    }
}