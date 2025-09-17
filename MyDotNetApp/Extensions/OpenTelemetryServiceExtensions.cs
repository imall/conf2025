using MyDotNetApp.Configuration;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace MyDotNetApp.Extensions;

/// <summary>
/// OpenTelemetry 服務註冊擴展方法
/// </summary>
public static class OpenTelemetryServiceExtensions
{
    /// <summary>
    /// 註冊 OpenTelemetry 服務
    /// </summary>
    /// <param name="services">服務集合</param>
    /// <param name="configuration">配置</param>
    /// <returns>服務集合</returns>
    public static IServiceCollection AddOpenTelemetryWithConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 綁定配置
        var otelOptions = configuration.GetSection(OpenTelemetryOptions.SectionName)
            .Get<OpenTelemetryOptions>() ?? new OpenTelemetryOptions();

        // 配置 OpenTelemetry
        services.AddOpenTelemetry()
            .ConfigureResource(resource => ConfigureResource(resource, otelOptions))
            .WithTracing(tracing => ConfigureTracing(tracing, otelOptions))
            .WithMetrics(metrics => ConfigureMetrics(metrics, otelOptions));

        return services;
    }

    /// <summary>
    /// 配置 OpenTelemetry 資源屬性
    /// </summary>
    private static ResourceBuilder ConfigureResource(ResourceBuilder resource, OpenTelemetryOptions options)
    {
        return resource
            .AddService(options.ServiceName, options.ServiceVersion)
            .AddAttributes(new Dictionary<string, object>
            {
                ["environment"] = options.Environment,
                ["team"] = options.Team
            });
    }

    /// <summary>
    /// 配置 Tracing
    /// </summary>
    private static TracerProviderBuilder ConfigureTracing(TracerProviderBuilder tracing, OpenTelemetryOptions options)
    {
        return tracing
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddOtlpExporter(exporterOptions => ConfigureOtlpExporter(exporterOptions, options));
    }

    /// <summary>
    /// 配置 Metrics
    /// </summary>
    private static MeterProviderBuilder ConfigureMetrics(MeterProviderBuilder metrics, OpenTelemetryOptions options)
    {
        return metrics
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddOtlpExporter(exporterOptions => ConfigureOtlpExporter(exporterOptions, options));
    }

    /// <summary>
    /// 統一配置 OTLP Exporter
    /// </summary>
    private static void ConfigureOtlpExporter(OtlpExporterOptions options, OpenTelemetryOptions otelConfig)
    {
        options.Endpoint = new Uri(otelConfig.Otlp.GetTracesMetricsEndpoint());
        options.Protocol = otelConfig.Otlp.Protocol.ToLowerInvariant() switch
        {
            "http" => OtlpExportProtocol.HttpProtobuf,
            "grpc" => OtlpExportProtocol.Grpc,
            _ => OtlpExportProtocol.Grpc
        };
    }

    /// <summary>
    /// 配置 OpenTelemetry 日誌
    /// </summary>
    /// <param name="logging">日誌建構器</param>
    /// <param name="configuration">配置</param>
    /// <returns>日誌建構器</returns>
    public static ILoggingBuilder AddOpenTelemetryWithConfiguration(this ILoggingBuilder logging, IConfiguration configuration)
    {
        var otelOptions = configuration.GetSection(OpenTelemetryOptions.SectionName)
            .Get<OpenTelemetryOptions>() ?? new OpenTelemetryOptions();

        logging.AddOpenTelemetry(options =>
        {
            options.AddOtlpExporter(otlpOptions =>
            {
                otlpOptions.Endpoint = new Uri(otelOptions.Otlp.GetLogsEndpoint());
                otlpOptions.Protocol = otelOptions.Otlp.GetLogsProtocol().ToLowerInvariant() switch
                {
                    "http" => OtlpExportProtocol.HttpProtobuf,
                    "grpc" => OtlpExportProtocol.Grpc,
                    _ => OtlpExportProtocol.HttpProtobuf // 日誌預設使用 HTTP
                };
            });
        });

        return logging;
    }
}
