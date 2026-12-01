using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

namespace HealthChecks.Artemis.Tests;

public sealed class ArtemisContainerFixture : IAsyncLifetime
{
    public const string Registry = "docker.io";

    public const string Image = "apache/artemis";

    public const string Tag = "2.57.0-alpine";

    private const int BrokerPort = 61616;

    public IContainer? Container { get; private set; }

    public string GetConnectionString()
    {
        if (Container is null)
        {
            throw new InvalidOperationException("The test container was not initialized.");
        }

        return $"amqp://{Container.Hostname}:{Container.GetMappedPublicPort(BrokerPort)}";
    }

    public async Task InitializeAsync() => Container = await CreateContainerAsync();

    public async Task DisposeAsync()
    {
        if (Container is not null)
        {
            await Container.DisposeAsync();
        }
    }

    public static async Task<IContainer> CreateContainerAsync()
    {
        var container = new ContainerBuilder()
            .WithImage($"{Registry}/{Image}:{Tag}")
            .WithEnvironment("ARTEMIS_USER", "artemis")
            .WithEnvironment("ARTEMIS_PASSWORD", "artemis")
            .WithPortBinding(BrokerPort, true)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(BrokerPort))
            .Build();

        await container.StartAsync();

        return container;
    }
}
