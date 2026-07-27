using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OpenTelemetry;
using Serilog;
using Serilog.Configuration;
using Serilog.Sinks.OpenTelemetry;

namespace Microsoft.Extensions.Hosting;

/// <summary>
/// Opt-in extension that forwards Serilog log events (e.g. Umbraco's) to the
/// Aspire dashboard's OTLP endpoint via <see cref="OpenTelemetrySink"/>.
/// </summary>
/// <remarks>
/// <para>
/// Register with <c>builder.AddSerilogOpenTelemetrySink()</c> <em>before</em>
/// the Serilog logger is built (in Umbraco, before <c>CreateUmbracoBuilder().Build()</c>).
/// </para>
/// <para>
/// This is strictly additive: it registers an <see cref="ILoggerSettings"/> that only
/// calls <c>WriteTo.OpenTelemetry</c> and never touches <c>MinimumLevel</c>, enrichers,
/// or filters, so it cannot override anything the host (e.g. Umbraco) registers.
/// When Aspire is not running (<c>OTEL_EXPORTER_OTLP_ENDPOINT</c> unset, e.g. unit tests)
/// the sink is skipped and the host's existing logging is unaffected.
/// </para>
/// </remarks>
public static class SerilogOpenTelemetryExtensions
{
    /// <summary>
    /// Registers an <see cref="ILoggerSettings"/> that forwards Serilog log events
    /// to the OTLP endpoint configured by Aspire (<c>OTEL_EXPORTER_OTLP_ENDPOINT</c>).
    /// Call before the Serilog logger is built.
    /// </summary>
    public static TBuilder AddSerilogOpenTelemetrySink<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        builder.Services.TryAddSingleton<ILoggerSettings, OpenTelemetrySinkSettings>();
        return builder;
    }

    private sealed class OpenTelemetrySinkSettings : ILoggerSettings
    {
        private readonly string? _otlpEndpoint;

        public OpenTelemetrySinkSettings(IConfiguration configuration) =>
            _otlpEndpoint = configuration["OTEL_EXPORTER_OTLP_ENDPOINT"];

        public void Configure(LoggerConfiguration loggerConfiguration)
        {
            if (string.IsNullOrWhiteSpace(_otlpEndpoint))
            {
                return;
            }

            loggerConfiguration.WriteTo.OpenTelemetry(options =>
            {
                options.Endpoint = _otlpEndpoint;
                options.Protocol = OtlpProtocol.Grpc;
                // Suppress self-tracing of the sink's outbound OTLP requests so they
                // don't show up as HttpClient spans in the dashboard.
                options.OnBeginSuppressInstrumentation = SuppressInstrumentationScope.Begin;
            });
        }
    }
}
