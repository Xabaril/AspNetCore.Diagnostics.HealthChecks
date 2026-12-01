# Artemis Health Check

This health check verifies the ability to communicate with an [Apache ActiveMQ Artemis](https://activemq.apache.org/components/artemis/) broker. \
It relies on the `Apache.NMS.AMQP` package and the AMQP 1.0 protocol. \
For Apache ActiveMQ Classic use [`AspNetCore.HealthChecks.ActiveMQ`](https://www.nuget.org/packages/AspNetCore.HealthChecks.ActiveMQ).

## Usage

The health check opens a connection, creates a session and starts the connection on every execution, so a broken broker is reported as unhealthy even if the connection was previously established.

```csharp
services
    .AddHealthChecks()
    .AddArtemis(
        "amqp://localhost:61616",
        setup: options =>
        {
            options.UserName = "artemis";
            options.Password = "artemis";
            options.RequestTimeout = TimeSpan.FromSeconds(5);
        });
```

If the application already registers an `IConnectionFactory`, the health check can reuse it:

```csharp
services
    .AddSingleton<IConnectionFactory>(
        new Apache.NMS.AMQP.ConnectionFactory("amqp://localhost:61616"))
    .AddHealthChecks()
    .AddArtemis();
```

Alternatively, pass the factory explicitly (`IConnectionFactory` or `Func<IServiceProvider, IConnectionFactory>`), or provide the options through an `optionsFactory`.

All the following parameters are optional and may be overridden:

- `name`: The health check name. Default if not specified is `artemis`.
- `setup` / `optionsFactory`: Configure `ArtemisHealthCheckOptions` (`UserName`, `Password`, `AcknowledgementMode`, `RequestTimeout`).
- `failureStatus`: The `HealthStatus` that should be reported when the health check fails. Default is `HealthStatus.Unhealthy`.
- `tags`: A list of tags that can be used to filter sets of health checks.
- `timeout`: A `System.TimeSpan` representing the timeout of the check.

[<<](../../README.md)
