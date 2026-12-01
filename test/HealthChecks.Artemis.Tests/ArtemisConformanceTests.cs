using Apache.NMS;

namespace HealthChecks.Artemis.Tests;

public class ArtemisConformanceTests : ConformanceTests<IConnectionFactory, ArtemisHealthCheck, ArtemisHealthCheckOptions>
{
    protected override IHealthChecksBuilder AddHealthCheck(
        IHealthChecksBuilder builder,
        Func<IServiceProvider, IConnectionFactory>? clientFactory = null,
        Func<IServiceProvider, ArtemisHealthCheckOptions>? optionsFactory = null,
        string? healthCheckName = null,
        HealthStatus? failureStatus = null,
        IEnumerable<string>? tags = null,
        TimeSpan? timeout = null)
        => builder.AddArtemis(clientFactory, optionsFactory, healthCheckName, failureStatus, tags, timeout);

    protected override IConnectionFactory CreateClientForNonExistingEndpoint()
        => new Apache.NMS.AMQP.ConnectionFactory("amqp://127.0.0.1:1");

    protected override ArtemisHealthCheck CreateHealthCheck(IConnectionFactory client, ArtemisHealthCheckOptions? options)
        => new(client, options);

    protected override ArtemisHealthCheckOptions CreateHealthCheckOptions()
        => new();
}
