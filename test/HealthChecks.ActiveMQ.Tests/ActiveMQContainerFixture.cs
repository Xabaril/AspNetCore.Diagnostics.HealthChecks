using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

namespace HealthChecks.ActiveMQ.Tests;

public sealed class ActiveMQContainerFixture : IAsyncLifetime
{
    public const string Registry = "docker.io";

    public const string Image = "apache/activemq";

    public const string Tag = "6.4.0";

    private const int BrokerPort = 61616;

    public IContainer? Container { get; private set; }

    public string GetConnectionString()
    {
        if (Container is null)
        {
            throw new InvalidOperationException("The test container was not initialized.");
        }

        return $"activemq:tcp://{Container.Hostname}:{Container.GetMappedPublicPort(BrokerPort)}";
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
            .WithPortBinding(BrokerPort, true)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(BrokerPort))
            .Build();

        await container.StartAsync();

        return container;
    }
}
