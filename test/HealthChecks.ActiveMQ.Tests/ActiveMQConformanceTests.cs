using Apache.NMS;

namespace HealthChecks.ActiveMQ.Tests;

public class ActiveMQConformanceTests : ConformanceTests<IConnectionFactory, ActiveMQHealthCheck, ActiveMQHealthCheckOptions>
{
    protected override IHealthChecksBuilder AddHealthCheck(
        IHealthChecksBuilder builder,
        Func<IServiceProvider, IConnectionFactory>? clientFactory = null,
        Func<IServiceProvider, ActiveMQHealthCheckOptions>? optionsFactory = null,
        string? healthCheckName = null,
        HealthStatus? failureStatus = null,
        IEnumerable<string>? tags = null,
        TimeSpan? timeout = null)
        => builder.AddActiveMQ(clientFactory, optionsFactory, healthCheckName, failureStatus, tags, timeout);

    protected override IConnectionFactory CreateClientForNonExistingEndpoint()
        => new Apache.NMS.ActiveMQ.ConnectionFactory("activemq:tcp://127.0.0.1:1");

    protected override ActiveMQHealthCheck CreateHealthCheck(IConnectionFactory client, ActiveMQHealthCheckOptions? options)
        => new(client, options);

    protected override ActiveMQHealthCheckOptions CreateHealthCheckOptions()
        => new();
}
