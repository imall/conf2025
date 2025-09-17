# Metrics 基礎指南 - .NET 重點

> 📊 深入了解 .NET 應用程式中的指標監控，從基礎概念到實際應用

## 🎯 學習目標

完成本指南後，您將能夠：
- ✅ 理解 Metrics 在可觀測性中的作用
- ✅ 認識 .NET 中常見的指標類型
- ✅ 掌握 Prometheus 指標格式
- ✅ 在 Grafana 中查看和分析 .NET 應用程式指標
- ✅ 建立基本的 .NET 效能監控儀表板

## 📋 什麼是 Metrics？

**Metrics（指標）** 是可觀測性三大支柱之一，用來量化系統的狀態和效能。對於 .NET 開發者來說，指標幫助我們：

- 🔢 **量化效能** - 回應時間、吞吐量、錯誤率
- 📈 **追蹤趨勢** - 長期效能變化、使用量成長
- 🚨 **設定告警** - 當指標超過閾值時主動通知
- 🎯 **容量規劃** - 基於歷史資料預測未來需求

### Metrics vs 其他支柱

| 特性         | Metrics      | Logs     | Traces   |
| ------------ | ------------ | -------- | -------- |
| **資料類型** | 數值時間序列 | 事件記錄 | 請求流程 |
| **儲存成本** | 低           | 中       | 高       |
| **查詢效能** | 快           | 中       | 慢       |
| **用途**     | 監控告警     | 問題診斷 | 效能分析 |

## 📊 .NET 中的指標類型

### 1. Counter（計數器）
**用途**: 累積計數，只能增加，不會減少
**適用場景**: 總請求數、總錯誤數、總處理的訂單數

**.NET 範例**:
```csharp
// 建立自定義 Counter
private static readonly Counter<long> RequestCounter = 
    Meter.CreateCounter<long>("http_requests_total", "Total number of HTTP requests");

// 在 Controller 中使用
[HttpGet]
public IActionResult Get()
{
    RequestCounter.Add(1, new KeyValuePair<string, object?>("method", "GET"));
    return Ok();
}
```

**Prometheus 查詢範例**:
```promql
# 每秒請求率
rate(http_requests_total[5m])

# 總請求數
sum(http_requests_total)
```

### 2. Gauge（儀表）
**用途**: 即時數值，可以增加或減少
**適用場景**: CPU 使用率、記憶體使用量、當前連線數

**.NET 範例**:
```csharp
// 建立自定義 Gauge
private static readonly Histogram<double> MemoryUsage = 
    Meter.CreateHistogram<double>("dotnet_memory_usage_bytes", "Memory usage in bytes");

// 定期更新記憶體使用量
public void UpdateMemoryMetrics()
{
    var memoryUsed = GC.GetTotalMemory(false);
    MemoryUsage.Record(memoryUsed);
}
```

**Prometheus 查詢範例**:
```promql
# 當前記憶體使用量
dotnet_memory_usage_bytes

# 記憶體使用率
(dotnet_memory_usage_bytes / dotnet_memory_limit_bytes) * 100
```

### 3. Histogram（直方圖）
**用途**: 統計數值分佈，如回應時間分佈
**適用場景**: HTTP 回應時間、檔案大小分佈、資料庫查詢時間

**.NET 範例**:
```csharp
// ASP.NET Core 自動提供的 HTTP 回應時間直方圖
// 可在 Prometheus 中查詢：http_request_duration_seconds
```

**Prometheus 查詢範例**:
```promql
# 95% 回應時間
histogram_quantile(0.95, rate(http_request_duration_seconds_bucket[5m]))

# 平均回應時間
rate(http_request_duration_seconds_sum[5m]) / rate(http_request_duration_seconds_count[5m])
```

## 🔧 .NET OpenTelemetry Metrics 設定

### 基本設定

在 `Program.cs` 中配置 OpenTelemetry Metrics：

```csharp
using OpenTelemetry.Metrics;

var builder = WebApplication.CreateBuilder(args);

// 設定 OpenTelemetry Metrics
builder.Services.AddOpenTelemetry()
    .WithMetrics(metrics => metrics
        // 添加 ASP.NET Core 自動儀表化
        .AddAspNetCoreInstrumentation()
        
        // 添加 HTTP Client 儀表化
        .AddHttpClientInstrumentation()
        
        // 添加 .NET 運行時指標
        .AddRuntimeInstrumentation()
        
        // 添加 OTLP 導出器
        .AddOtlpExporter(options =>
        {
            options.Endpoint = new Uri("http://localhost:4317");
            options.Protocol = OtlpExportProtocol.Grpc;
        }));

var app = builder.Build();
```

### 自定義指標

```csharp
using System.Diagnostics.Metrics;

public class WeatherService
{
    // 建立 Meter 實例
    private static readonly Meter Meter = new("WeatherService", "1.0.0");
    
    // 建立各種指標
    private static readonly Counter<long> WeatherRequestsCounter = 
        Meter.CreateCounter<long>("weather_requests_total", "Total weather requests");
        
    private static readonly Histogram<double> WeatherResponseTime = 
        Meter.CreateHistogram<double>("weather_response_time_seconds", "Weather response time");
        
    private static readonly Gauge<int> ActiveConnections = 
        Meter.CreateGauge<int>("weather_active_connections", "Active connections");

    public async Task<WeatherForecast[]> GetWeatherAsync()
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // 增加請求計數
            WeatherRequestsCounter.Add(1, 
                new KeyValuePair<string, object?>("endpoint", "weather"));
            
            // 模擬業務邏輯
            await Task.Delay(Random.Shared.Next(100, 500));
            
            // 記錄回應時間
            WeatherResponseTime.Record(stopwatch.Elapsed.TotalSeconds);
            
            return GenerateWeatherData();
        }
        catch (Exception ex)
        {
            // 記錄錯誤
            WeatherRequestsCounter.Add(1, 
                new KeyValuePair<string, object?>("endpoint", "weather"),
                new KeyValuePair<string, object?>("status", "error"));
            throw;
        }
    }
}
```

## 📈 在 Grafana 中查看 .NET 指標

### 1. 存取 Grafana
1. 開啟瀏覽器訪問 http://localhost:3000
2. 使用帳號 `admin` / `admin` 登入
3. 前往 "Explore" 或 "Dashboards"

### 2. 常用的 .NET 指標查詢

#### HTTP 請求監控
```promql
# HTTP 請求率 (每秒)
rate(http_server_request_duration_count[5m])

# HTTP 錯誤率
rate(http_server_request_duration_count{http_response_status_code=~"4..|5.."}[5m]) 
/ 
rate(http_server_request_duration_count[5m]) * 100

# HTTP 95% 回應時間
histogram_quantile(0.95, 
  rate(http_server_request_duration_bucket[5m])
)
```

#### .NET 運行時監控
```promql
# GC 收集次數
rate(dotnet_gc_collections_total[5m])

# .NET 執行緒池佇列長度
dotnet_threadpool_queue_length

# .NET 記憶體使用量
dotnet_gc_heap_size_bytes
```

#### 自定義業務指標
```promql
# 天氣服務請求率
rate(weather_requests_total[5m])

# 天氣服務平均回應時間
rate(weather_response_time_seconds_sum[5m]) 
/ 
rate(weather_response_time_seconds_count[5m])
```

### 3. 建立基礎儀表板

建立一個 .NET 應用程式監控儀表板：

1. 在 Grafana 點擊 "+" → "Dashboard"
2. 點擊 "Add panel"
3. 添加以下面板：

#### 面板 1: HTTP 請求率
- **查詢**: `rate(http_server_request_duration_count[5m])`
- **視覺化**: Time series
- **標題**: "HTTP Requests per Second"

#### 面板 2: HTTP 回應時間
- **查詢**: `histogram_quantile(0.95, rate(http_server_request_duration_bucket[5m]))`
- **視覺化**: Time series
- **標題**: "HTTP 95th Percentile Response Time"

#### 面板 3: .NET GC 活動
- **查詢**: `rate(dotnet_gc_collections_total[5m])`
- **視覺化**: Time series
- **標題**: "GC Collections per Second"

#### 面板 4: 記憶體使用量
- **查詢**: `dotnet_gc_heap_size_bytes`
- **視覺化**: Stat
- **標題**: "Heap Memory Usage"

## 🚀 實戰練習

### 練習 1: 查看基本指標

1. 啟動您的 .NET 應用程式
2. 產生一些測試流量：
   ```bash
   # 產生 100 個請求
   for i in {1..100}; do
     curl http://localhost:5003/weatherforecast
     sleep 0.1
   done
   ```

3. 在 Prometheus (http://localhost:9090) 中查詢：
   ```promql
   rate(http_server_request_duration_count[5m])
   ```

### 練習 2: 建立自定義指標

1. 在您的 Controller 中添加自定義計數器
2. 重新啟動應用程式
3. 在 Prometheus 中查看新的指標

### 練習 3: Grafana 儀表板

1. 登入 Grafana
2. 建立新的儀表板
3. 添加至少 3 個不同的指標面板

## 📊 .NET 效能指標清單

### 核心 ASP.NET Core 指標
| 指標名稱                       | 類型      | 描述                   |
| ------------------------------ | --------- | ---------------------- |
| `http_server_request_duration` | Histogram | HTTP 請求持續時間      |
| `http_server_active_requests`  | Gauge     | 當前活躍的 HTTP 請求數 |
| `kestrel_connection_duration`  | Histogram | Kestrel 連線持續時間   |

### .NET 運行時指標
| 指標名稱                         | 類型    | 描述             |
| -------------------------------- | ------- | ---------------- |
| `dotnet_gc_collections_total`    | Counter | GC 收集總數      |
| `dotnet_gc_heap_size_bytes`      | Gauge   | GC 堆記憶體大小  |
| `dotnet_threadpool_thread_count` | Gauge   | 執行緒池執行緒數 |
| `dotnet_timer_count`             | Gauge   | 活躍的計時器數量 |

### HTTP Client 指標
| 指標名稱                       | 類型      | 描述                |
| ------------------------------ | --------- | ------------------- |
| `http_client_request_duration` | Histogram | HTTP 客戶端請求時間 |
| `http_client_active_requests`  | Gauge     | 活躍的外部請求數    |

## 🎯 最佳實踐

### 1. 指標命名
- 使用描述性名稱：`weather_api_requests_total` 而不是 `requests`
- 遵循 Prometheus 命名規範
- 包含單位：`_seconds`, `_bytes`, `_total`

### 2. 標籤使用
```csharp
// 好的實踐：使用有意義的標籤
WeatherRequestsCounter.Add(1,
    new KeyValuePair<string, object?>("endpoint", "forecast"),
    new KeyValuePair<string, object?>("region", "taipei"),
    new KeyValuePair<string, object?>("method", "GET"));

// 避免：高基數標籤（如使用者 ID）
// 這會產生太多時間序列
```

### 3. 效能考量
- 避免在高頻率路徑中建立過多指標
- 使用適當的取樣策略
- 考慮指標的保留期間

### 4. 業務指標
除了技術指標，也要收集業務相關指標：
```csharp
// 業務指標範例
private static readonly Counter<long> OrdersProcessed = 
    Meter.CreateCounter<long>("orders_processed_total", "Total orders processed");
    
private static readonly Histogram<double> OrderValue = 
    Meter.CreateHistogram<double>("order_value_dollars", "Order value in dollars");
```

## 🔍 常見問題排除

### 問題 1: 指標沒有出現在 Prometheus
**可能原因**:
- OpenTelemetry 設定錯誤
- 網路連線問題
- 指標名稱格式不正確

**檢查步驟**:
```bash
# 檢查 OpenTelemetry Collector 日誌
docker-compose logs otel-collector

# 檢查 .NET 應用程式是否正確發送資料
curl http://localhost:4318/v1/metrics
```

### 問題 2: Grafana 查詢沒有資料
**可能原因**:
- 時間範圍設定錯誤
- PromQL 查詢語法錯誤
- 資料還沒有收集到

**解決方案**:
- 確認時間範圍包含有資料的時段
- 在 Prometheus 介面先測試查詢
- 檢查是否有產生足夠的測試流量

## 📚 延伸學習

### 進階主題
1. **複雜查詢** - 學習更多 PromQL 查詢技巧
2. **自定義指標** - 設計符合業務需求的指標
3. **效能優化** - 最佳化指標收集的效能影響
4. **告警設定** - 基於指標設定有效的告警

### 相關資源
- [Prometheus PromQL 官方文件](https://prometheus.io/docs/prometheus/latest/querying/)
- [OpenTelemetry .NET Metrics](https://github.com/open-telemetry/opentelemetry-dotnet/tree/main/docs/metrics)
- [ASP.NET Core 指標](https://docs.microsoft.com/en-us/aspnet/core/log-mon/metrics/)

---

## 🎯 下一步

現在您已經掌握了 Metrics 的基礎知識，接下來可以：

1. 📝 學習 [.NET 日誌最佳實踐](02-logs-dotnet.md)
2. 🔗 探索 [.NET 分散式追蹤](03-tracing-dotnet.md)
3. 🔧 實作 [OpenTelemetry .NET 完整設定](04-opentelemetry-dotnet-setup.md)

恭喜您完成了 Metrics 基礎學習！現在您已經具備了監控 .NET 應用程式效能的基本能力。
