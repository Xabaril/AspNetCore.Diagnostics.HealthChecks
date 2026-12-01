using Apache.NMS;

namespace HealthChecks.ActiveMQ.Tests.DependencyInjection;

public class activemq_registration_should
{
    private const string DefaultName = "activemq";
    private const string BrokerUri = "activemq:tcp://localhost:61616";

    [Fact]
    public void add_health_check_when_properly_configured()
    {
        var services = new ServiceCollection();
        services.AddHealthChecks()
            .AddActiveMQ(_ => new Apache.NMS.ActiveMQ.ConnectionFactory(BrokerUri));

        using var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<IOptions<HealthCheckServiceOptions>>();

        var registration = options.Value.Registrations.First();
        var check = registration.Factory(serviceProvider);

        registration.Name.ShouldBe(DefaultName);
        check.ShouldBeOfType<ActiveMQHealthCheck>();
    }

    [Fact]
    public void add_named_health_check_when_properly_configured()
    {
        const string customCheckName = "my-activemq";

        var services = new ServiceCollection();
        services.AddHealthChecks()
            .AddActiveMQ(_ => new Apache.NMS.ActiveMQ.ConnectionFactory(BrokerUri), name: customCheckName);

        using var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<IOptions<HealthCheckServiceOptions>>();

        var registration = options.Value.Registrations.First();
        var check = registration.Factory(serviceProvider);

        registration.Name.ShouldBe(customCheckName);
        check.ShouldBeOfType<ActiveMQHealthCheck>();
    }

    [Fact]
    public void add_health_check_using_the_connection_factory_registered_in_di()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IConnectionFactory>(new Apache.NMS.ActiveMQ.ConnectionFactory(BrokerUri));
        services.AddHealthChecks()
            .AddActiveMQ();

        using var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<IOptions<HealthCheckServiceOptions>>();

        var registration = options.Value.Registrations.First();
        var check = registration.Factory(serviceProvider);

        registration.Name.ShouldBe(DefaultName);
        check.ShouldBeOfType<ActiveMQHealthCheck>();
    }

    [Fact]
    public void add_health_check_using_the_provided_connection_factory()
    {
        var connectionFactory = new Apache.NMS.ActiveMQ.ConnectionFactory(BrokerUri);

        var services = new ServiceCollection();
        services.AddHealthChecks()
            .AddActiveMQ(connectionFactory);

        using var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<IOptions<HealthCheckServiceOptions>>();

        var registration = options.Value.Registrations.First();
        var check = registration.Factory(serviceProvider);

        registration.Name.ShouldBe(DefaultName);
        check.ShouldBeOfType<ActiveMQHealthCheck>();
    }
}
