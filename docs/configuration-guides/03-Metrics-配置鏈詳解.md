# 📊 Metrics 配置鏈詳解

> 🔧 深入分析 Metrics (指標) 的完整配置鏈：從 OpenTelemetry Collector 到 Prometheus 再到 Grafana

## 🎯 Metrics 配置鏈概觀

Metrics 是三大支柱中最**簡潔**的一條鏈，主要處理數字+時間的時序資料：

```mermaid
graph LR
    subgraph "📱 資料來源"
        APP[.NET Application<br/>HTTP 請求數、回應時間]
    end
    
    subgraph "📡 收集層"
        OC[OpenTelemetry<br/>Collector<br/>:8889 endpoint]
    end
    
    subgraph "💾 儲存層"
        PROM[Prometheus<br/>時序資料庫<br/>:9090]
    end
    
    subgraph "🎭 視覺化層"
        GF[Grafana<br/>圖表製作<br/>:3000]
    end
    
    APP --> |OTLP| OC
    OC --> |Pull| PROM
    PROM --> |Query| GF
    
    classDef source fill:#e1f5fe,stroke:#01579b,stroke-width:2px
    classDef collector fill:#f3e5f5,stroke:#4a148c,stroke-width:2px
    classDef storage fill:#e3f2fd,stroke:#1565c0,stroke-width:2px
    classDef visual fill:#fff3e0,stroke:#e65100,stroke-width:2px
    
    class APP source
    class OC collector
    class PROM storage
    class GF visual
```

## 📡 OpenTelemetry Collector - Metrics 配置

### 📤 Prometheus Exporter 配置
```yaml
exporters:
  prometheus:
    endpoint: "0.0.0.0:8889"
```

#### 🎯 作用機制
- **Pull 模式**: 不主動推送，等待 Prometheus 來拉取
- **HTTP 端點**: 提供標準的 Prometheus metrics 格式
- **實時暴露**: 資料即時可用，無需額外儲存

#### 🔧 配置詳解
- **endpoint: "0.0.0.0:8889"**
  - 監聽所有網路介面
  - 埠號 8889 (避免與 Prometheus 9090 衝突)
  - Docker 內部網路: `otel-collector:8889`

#### 📊 資料格式
OpenTelemetry Collector 會將接收到的指標轉換為 Prometheus 格式：

```prometheus
# HELP http_requests_total Total number of HTTP requests
# TYPE http_requests_total counter
http_requests_total{method="GET",status="200",environment="development"} 42

# HELP http_request_duration_seconds HTTP request duration
# TYPE http_request_duration_seconds histogram
http_request_duration_seconds_bucket{le="0.1",environment="development"} 10
http_request_duration_seconds_bucket{le="0.5",environment="development"} 25
http_request_duration_seconds_sum{environment="development"} 15.2
http_request_duration_seconds_count{environment="development"} 30
```

### 🔄 Metrics Pipeline 配置
```yaml
service:
  pipelines:
    metrics:
      receivers: [otlp]
      processors: [resource, batch]
      exporters: [prometheus, debug]
```

#### 📋 處理流程詳解
1. **Receivers**: 從 .NET App 接收 OTLP 格式的指標
2. **Resource Processor**: 添加環境標籤
3. **Batch Processor**: 批次處理提升效能
4. **Prometheus Exporter**: 轉換為 Prometheus 格式並暴露端點

## 📈 Prometheus 配置詳解

### 📁 prometheus.yaml 完整分析
```yaml
global:
  scrape_interval: 15s
  evaluation_interval: 15s

rule_files:

scrape_configs:
  - job_name: "prometheus"
    static_configs:
      - targets: ["localhost:9090"]

  - job_name: "otel-collector"
    static_configs:
      - targets: ["otel-collector:8889"]
    scrape_interval: 5s
    metrics_path: /metrics
```

### 🌐 Global 配置
```yaml
global:
  scrape_interval: 15s
  evaluation_interval: 15s
```

#### 🎯 配置說明
- **scrape_interval: 15s**
  - 預設每 15 秒拉取一次指標
  - 平衡資料即時性和系統負載
  
- **evaluation_interval: 15s**
  - 每 15 秒評估一次告警規則
  - 目前沒有告警規則，但為未來擴展準備

### 📊 Scrape Configs 詳解

#### 🔍 Prometheus 自我監控
```yaml
- job_name: "prometheus"
  static_configs:
    - targets: ["localhost:9090"]
```

**作用**: Prometheus 監控自己的指標
- 記憶體使用量
- 查詢效能
- 儲存狀況

#### 📡 OpenTelemetry Collector 監控
```yaml
- job_name: "otel-collector"
  static_configs:
    - targets: ["otel-collector:8889"]
  scrape_interval: 5s
  metrics_path: /metrics
```

**作用**: 拉取來自 .NET 應用程式的業務指標

#### 🔧 配置詳解
- **targets: ["otel-collector:8889"]**
  - Docker 網路內的服務名稱
  - 對應 OpenTelemetry Collector 的 Prometheus exporter
  
- **scrape_interval: 5s**
  - 比全域設定更頻繁 (5秒 vs 15秒)
  - 因為應用程式指標變化較快
  
- **metrics_path: /metrics**
  - 標準的 Prometheus metrics 路徑
  - OpenTelemetry Collector 會在此路徑提供指標

### 🏗️ Docker Compose 中的 Prometheus 配置
```yaml
prometheus:
  image: prom/prometheus:latest
  ports:
    - "9090:9090"
  volumes:
    - ./configs/prometheus.yaml:/etc/prometheus/prometheus.yml:ro
    - prometheus-data:/prometheus
  command:
    - '--config.file=/etc/prometheus/prometheus.yml'
    - '--storage.tsdb.path=/prometheus'
    - '--web.console.libraries=/etc/prometheus/console_libraries'
    - '--web.console.templates=/etc/prometheus/consoles'
    - '--web.enable-lifecycle'
  networks:
    - monitoring
```

#### 🔧 啟動參數詳解
- **--config.file**: 指定配置檔案位置
- **--storage.tsdb.path**: 資料儲存路徑
- **--web.enable-lifecycle**: 允許透過 API 重新載入配置

## 🎭 Grafana 資料源配置

### 📊 Prometheus 資料源
```yaml
# configs/grafana-datasources.yaml
- name: Prometheus
  type: prometheus
  access: proxy
  url: http://prometheus:9090
  basicAuth: false
  isDefault: false
  version: 1
  editable: false
```

#### 🔧 配置說明
- **url: http://prometheus:9090**
  - Docker 網路內的 Prometheus 服務
  - Grafana 透過此 URL 查詢指標資料
  
- **access: proxy**
  - Grafana server 代理查詢請求
  - 瀏覽器不直接訪問 Prometheus

### 📡 OpenTelemetry Collector 直接資料源
```yaml
- name: OTEL-Collector-Metrics
  type: prometheus
  access: proxy
  url: http://otel-collector:8889
  basicAuth: false
  isDefault: false
  version: 1
  editable: false
  jsonData:
    exemplarTraceIdDestinations:
      - name: trace_id
        datasourceUid: tempo
```

#### 🎯 特殊功能
- **直接查詢**: 直接從 OpenTelemetry Collector 查詢
- **Exemplars 支援**: 指標可以連結到對應的追蹤資料
- **即時性**: 比透過 Prometheus 更即時

## 🔄 完整資料流程分析

### 📊 資料產生階段
```csharp
// .NET Application 程式碼範例
using var meter = new Meter("MyDotNetApp");
var requestCounter = meter.CreateCounter<int>("http_requests_total");
var responseTime = meter.CreateHistogram<double>("http_request_duration_seconds");

// 在 HTTP 請求處理中
requestCounter.Add(1, new KeyValuePair<string, object?>("method", "GET"));
responseTime.Record(0.123, new KeyValuePair<string, object?>("status", "200"));
```

### 📡 資料收集階段
OpenTelemetry Collector 接收 OTLP 格式資料：
```json
{
  "resourceMetrics": [
    {
      "resource": {
        "attributes": [
          {"key": "service.name", "value": {"stringValue": "MyDotNetApp"}},
          {"key": "environment", "value": {"stringValue": "development"}}
        ]
      },
      "scopeMetrics": [
        {
          "metrics": [
            {
              "name": "http_requests_total",
              "unit": "1",
              "sum": {
                "dataPoints": [
                  {
                    "attributes": [{"key": "method", "value": {"stringValue": "GET"}}],
                    "timeUnixNano": "1640995200000000000",
                    "asInt": "42"
                  }
                ]
              }
            }
          ]
        }
      ]
    }
  ]
}
```

### 📈 資料儲存階段
Prometheus 拉取並儲存資料：
```bash
# Prometheus 每 5 秒發送請求
GET http://otel-collector:8889/metrics

# 接收 Prometheus 格式回應
http_requests_total{method="GET",environment="development"} 42
```

### 🎭 資料查詢階段
Grafana 使用 PromQL 查詢：
```promql
# 查詢 HTTP 請求速率
rate(http_requests_total[5m])

# 查詢回應時間分位數
histogram_quantile(0.95, http_request_duration_seconds_bucket)

# 按狀態碼分組的請求數
sum by (status) (http_requests_total)
```

## 📊 常見指標類型

### 🔢 Counter (計數器)
```yaml
# 用途：累積值，只會增加
http_requests_total          # HTTP 請求總數
database_queries_total       # 資料庫查詢總數
errors_total                # 錯誤總數
```

### 📏 Gauge (量測器)
```yaml
# 用途：瞬時值，可增可減
cpu_usage_percent           # CPU 使用率
memory_usage_bytes         # 記憶體使用量
active_connections         # 活躍連接數
```

### 📊 Histogram (直方圖)
```yaml
# 用途：分布統計
http_request_duration_seconds  # HTTP 請求時間分布
response_size_bytes           # 回應大小分布
```

### 📈 Summary (摘要)
```yaml
# 用途：分位數統計
api_response_time_summary     # API 回應時間摘要
```

## 💡 最佳實踐建議

### 🏷️ 標籤設計
```yaml
# 好的標籤設計
http_requests_total{method="GET", status="200", endpoint="/api/users"}

# 避免高基數標籤
http_requests_total{user_id="12345"}  # ❌ 不好：用戶ID變化太多
```

### 📊 查詢優化
```promql
# 使用 rate() 計算速率
rate(http_requests_total[5m])

# 使用 increase() 計算增量
increase(http_requests_total[1h])

# 使用 histogram_quantile() 計算分位數
histogram_quantile(0.95, rate(http_request_duration_seconds_bucket[5m]))
```

### ⚡ 效能考量
- **標籤數量**: 控制標籤的基數，避免過多唯一組合
- **保留時間**: 根據需求設定資料保留期間
- **查詢範圍**: 避免查詢過大的時間範圍

## 🚨 故障排除

### 🔍 常見問題
1. **指標缺失**: 檢查 OpenTelemetry Collector 到 Prometheus 的連接
2. **資料延遲**: 檢查 scrape_interval 設定
3. **記憶體使用**: 監控 Prometheus 的記憶體使用量

### 📊 監控檢查
```bash
# 檢查 OpenTelemetry Collector metrics 端點
curl http://localhost:8889/metrics

# 檢查 Prometheus targets 狀態
curl http://localhost:9090/api/v1/targets

# 檢查特定指標
curl "http://localhost:9090/api/v1/query?query=http_requests_total"
```

記住：Metrics 配置鏈就像一條**高效的生產線**，每個環節都要配合良好，才能產出高品質的監控數據！ 📊✨
