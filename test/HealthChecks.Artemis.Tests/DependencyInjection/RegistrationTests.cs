using Apache.NMS;

namespace HealthChecks.Artemis.Tests.DependencyInjection;

public class artemis_registration_should
{
    private const string DefaultName = "artemis";
    private const string BrokerUri = "amqp://localhost:61616";

    [Fact]
    public void add_health_check_when_properly_configured()
    {
        var services = new ServiceCollection();
        services.AddHealthChecks()
            .AddArtemis(_ => new Apache.NMS.AMQP.ConnectionFactory(BrokerUri));

        using var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<IOptions<HealthCheckServiceOptions>>();

        var registration = options.Value.Registrations.First();
        var check = registration.Factory(serviceProvider);

        registration.Name.ShouldBe(DefaultName);
        check.ShouldBeOfType<ArtemisHealthCheck>();
    }

    [Fact]
    public void add_named_health_check_when_properly_configured()
    {
        const string customCheckName = "my-artemis";

        var services = new ServiceCollection();
        services.AddHealthChecks()
            .AddArtemis(_ => new Apache.NMS.AMQP.ConnectionFactory(BrokerUri), name: customCheckName);

        using var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<IOptions<HealthCheckServiceOptions>>();

        var registration = options.Value.Registrations.First();
        var check = registration.Factory(serviceProvider);

        registration.Name.ShouldBe(customCheckName);
        check.ShouldBeOfType<ArtemisHealthCheck>();
    }

    [Fact]
    public void add_health_check_using_the_connection_factory_registered_in_di()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IConnectionFactory>(new Apache.NMS.AMQP.ConnectionFactory(BrokerUri));
        services.AddHealthChecks()
            .AddArtemis();

        using var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<IOptions<HealthCheckServiceOptions>>();

        var registration = options.Value.Registrations.First();
        var check = registration.Factory(serviceProvider);

        registration.Name.ShouldBe(DefaultName);
        check.ShouldBeOfType<ArtemisHealthCheck>();
    }

    [Fact]
    public void add_health_check_using_the_provided_connection_factory()
    {
        var connectionFactory = new Apache.NMS.AMQP.ConnectionFactory(BrokerUri);

        var services = new ServiceCollection();
        services.AddHealthChecks()
            .AddArtemis(connectionFactory);

        using var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<IOptions<HealthCheckServiceOptions>>();

        var registration = options.Value.Registrations.First();
        var check = registration.Factory(serviceProvider);

        registration.Name.ShouldBe(DefaultName);
        check.ShouldBeOfType<ArtemisHealthCheck>();
    }
}
