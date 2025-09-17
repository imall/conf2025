namespace MyDotNetApp.Configuration;

/// <summary>
/// OpenTelemetry 配置選項
/// </summary>
public class OpenTelemetryOptions
{
  public const string SectionName = "OpenTelemetry";

  /// <summary>
  /// 服務名稱
  /// </summary>
  public string ServiceName { get; set; } = "my-dotnet-app";

  /// <summary>
  /// 服務版本
  /// </summary>
  public string ServiceVersion { get; set; } = "1.0.0";

  /// <summary>
  /// 環境名稱
  /// </summary>
  public string Environment { get; set; } = "development";

  /// <summary>
  /// 團隊名稱
  /// </summary>
  public string Team { get; set; } = "backend";

  /// <summary>
  /// OTLP 配置
  /// </summary>
  public OtlpOptions Otlp { get; set; } = new();
}

/// <summary>
/// OTLP Exporter 配置選項
/// </summary>
public class OtlpOptions
{
  /// <summary>
  /// gRPC 端點 (用於 Traces 和 Metrics)
  /// </summary>
  public string GrpcEndpoint { get; set; } = "http://localhost:4317";

  /// <summary>
  /// HTTP 端點 (備用)
  /// </summary>
  public string HttpEndpoint { get; set; } = "http://localhost:4318";

  /// <summary>
  /// 日誌專用端點
  /// </summary>
  public string LogsEndpoint { get; set; } = "http://localhost:4318/v1/logs";

  /// <summary>
  /// 預設協議 (grpc 或 http)
  /// </summary>
  public string Protocol { get; set; } = "grpc";

  /// <summary>
  /// 日誌專用協議設定 (grpc 或 http)，如果為空則使用 Protocol 設定
  /// </summary>
  public string? LogsProtocol { get; set; }

  /// <summary>
  /// 是否統一所有遙測資料使用相同協議
  /// </summary>
  public bool UseUnifiedProtocol { get; set; } = false;

  /// <summary>
  /// 獲取 Traces/Metrics 使用的端點
  /// </summary>
  public string GetTracesMetricsEndpoint()
  {
    return Protocol.ToLowerInvariant() switch
    {
      "http" => HttpEndpoint,
      "grpc" => GrpcEndpoint,
      _ => GrpcEndpoint
    };
  }

  /// <summary>
  /// 獲取 Logs 使用的端點
  /// </summary>
  public string GetLogsEndpoint()
  {
    if (UseUnifiedProtocol)
    {
      return Protocol.ToLowerInvariant() switch
      {
        "http" => HttpEndpoint,
        "grpc" => GrpcEndpoint,
        _ => GrpcEndpoint
      };
    }

    // 使用專用的 LogsEndpoint 和 LogsProtocol
    var logsProtocol = LogsProtocol ?? "http"; // 日誌預設使用 HTTP
    return logsProtocol.ToLowerInvariant() switch
    {
      "http" => LogsEndpoint,
      "grpc" => GrpcEndpoint,
      _ => LogsEndpoint
    };
  }

  /// <summary>
  /// 獲取 Logs 使用的協議
  /// </summary>
  public string GetLogsProtocol()
  {
    return UseUnifiedProtocol ? Protocol : (LogsProtocol ?? "http");
  }
}
