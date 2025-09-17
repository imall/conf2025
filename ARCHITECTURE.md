# 系統架構說明

> 🏗️ 深入了解本教學專案的系統架構，掌握各元件間的關係與資料流向

## 📋 架構概覽

本專案採用現代可觀測性架構，結合 OpenTelemetry 標準與主流監控工具，為 .NET 開發者提供完整的學習環境。

```mermaid
graph TB
    subgraph "Application Layer"
        APP[".NET 9 Application<br/>ASP.NET Core API"]
    end
    
    subgraph "Telemetry Collection"
        OTEL["OpenTelemetry Collector<br/>資料收集與處理"]
    end
    
    subgraph "Storage & Processing"
        PROM["Prometheus<br/>指標儲存"]
        LOKI["Loki<br/>日誌儲存"]
        PROMTAIL["Promtail<br/>日誌收集"]
    end
    
    subgraph "Visualization"
        GRAFANA["Grafana<br/>儀表板 & 查詢"]
    end
    
    APP -->|Metrics, Logs, Traces| OTEL
    OTEL -->|Metrics| PROM
    OTEL -->|Logs to File| PROMTAIL
    PROMTAIL -->|Logs| LOKI
    PROM -->|Query| GRAFANA
    LOKI -->|Query| GRAFANA
```

## 🔧 核心元件詳解

### 1. .NET 9 應用程式
**角色**: 遙測資料產生者
**技術**: ASP.NET Core, OpenTelemetry .NET SDK

**主要功能**:
- 產生業務指標 (HTTP 請求數、回應時間等)
- 輸出結構化日誌
- 建立分散式追蹤資料
- 提供範例 API 端點供測試

**關鍵設定**:
```csharp
// Program.cs 中的 OpenTelemetry 設定
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddOtlpExporter())
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddOtlpExporter());
```

### 2. OpenTelemetry Collector
**角色**: 遙測資料收集與路由中樞
**技術**: OTel Collector Contrib

**主要功能**:
- 接收來自 .NET 應用程式的遙測資料
- 資料預處理與轉換
- 將不同類型資料路由到對應的儲存系統
- 提供統一的遙測資料入口

**設定檔位置**: `configs/otel-collector-config.yaml`

**資料流處理管線**:
```yaml
service:
  pipelines:
    metrics:
      receivers: [otlp]          # 接收 .NET 應用程式資料
      processors: [batch]        # 批次處理提升效能
      exporters: [prometheus]    # 導出到 Prometheus
    
    logs:
      receivers: [otlp]
      processors: [batch]
      exporters: [file/logs]     # 導出到檔案供 Promtail 收集
    
    traces:
      receivers: [otlp]
      processors: [batch]
      exporters: [debug]         # 輸出到控制台 (教學用)
```

### 3. Prometheus
**角色**: 指標資料儲存與查詢引擎
**技術**: Time Series Database

**主要功能**:
- 儲存來自 OpenTelemetry Collector 的指標資料
- 提供 PromQL 查詢語言
- 支援時間序列資料查詢
- 內建網頁查詢介面

**常見指標類型**:
- **Counter**: 累積計數器 (如 HTTP 請求總數)
- **Gauge**: 即時數值 (如 CPU 使用率)
- **Histogram**: 數值分佈 (如回應時間分佈)

### 4. Loki + Promtail
**角色**: 日誌聚合與查詢系統
**技術**: Grafana Loki Stack

**Loki 功能**:
- 高效率日誌儲存 (僅索引標籤，不索引內容)
- LogQL 查詢語言
- 與 Grafana 完美整合

**Promtail 功能**:
- 日誌檔案監控與收集
- 日誌標籤提取與增強
- 將日誌推送到 Loki

**資料流**:
```
.NET App → OpenTelemetry Collector → Log File → Promtail → Loki
```

### 5. Grafana
**角色**: 統一視覺化平台
**技術**: 開源儀表板與監控平台

**主要功能**:
- 建立自訂儀表板
- 查詢 Prometheus 指標資料
- 查詢 Loki 日誌資料
- 設定告警規則
- 提供統一的監控介面

## 🌐 網路架構

### 連接埠配置

| 服務           | 連接埠 | 協定 | 用途                   |
| -------------- | ------ | ---- | ---------------------- |
| .NET App       | 5003   | HTTP | API 服務               |
| Grafana        | 3000   | HTTP | 網頁儀表板             |
| Prometheus     | 9090   | HTTP | 指標查詢介面           |
| Loki           | 3100   | HTTP | 日誌 API               |
| OTel Collector | 4317   | gRPC | OpenTelemetry 資料接收 |
| OTel Collector | 4318   | HTTP | OpenTelemetry 資料接收 |
| OTel Collector | 8889   | HTTP | Prometheus 指標導出    |

### Docker 網路
所有服務運行在名為 `monitoring` 的 Docker Bridge 網路中，確保：
- 服務間可透過服務名稱互相通訊
- 隔離的網路環境
- 統一的 DNS 解析

## 📊 資料流向詳解

### 1. Metrics 資料流
```
.NET App (產生指標)
    ↓ (OTLP/gRPC)
OpenTelemetry Collector (接收 & 處理)
    ↓ (Prometheus 格式)
Prometheus (儲存)
    ↓ (PromQL 查詢)
Grafana (視覺化)
```

**範例指標**:
- `http_request_total` - HTTP 請求總數
- `http_request_duration_seconds` - HTTP 請求持續時間
- `dotnet_gc_collections_total` - .NET GC 收集次數

### 2. Logs 資料流
```
.NET App (結構化日誌)
    ↓ (OTLP/HTTP)
OpenTelemetry Collector (處理)
    ↓ (JSON 檔案)
Promtail (收集)
    ↓ (Push API)
Loki (儲存)
    ↓ (LogQL 查詢)
Grafana (顯示)
```

**日誌格式範例**:
```json
{
  "timestamp": "2025-09-16T10:30:00Z",
  "level": "INFO",
  "message": "Processing weather request",
  "service": "MyDotNetApp",
  "trace_id": "abc123..."
}
```

### 3. Traces 資料流 (基礎版)
```
.NET App (Activity/Span)
    ↓ (OTLP)
OpenTelemetry Collector (接收)
    ↓ (目前輸出到 Console)
Debug Output (教學觀察用)
```

**注意**: 本教學專案為簡化學習，Tracing 資料目前僅輸出到控制台。在生產環境中，通常會使用 Jaeger 或 Zipkin 進行儲存與視覺化。

## 🔧 設定檔結構

### Docker Compose 配置
```yaml
# docker-compose.yaml 主要區段
services:
  # 每個服務的定義
  otel-collector:    # OpenTelemetry 收集器
  prometheus:        # 指標儲存
  grafana:          # 視覺化平台
  loki:             # 日誌儲存
  promtail:         # 日誌收集器

volumes:
  # 持久化資料儲存
  prometheus-data:   # Prometheus 資料
  grafana-data:     # Grafana 設定
  loki-data:        # Loki 日誌資料

networks:
  monitoring:       # 內部網路
```

### 設定檔目錄結構
```
configs/
├── otel-collector-config.yaml    # OpenTelemetry Collector 主設定
├── prometheus.yaml               # Prometheus 抓取設定
├── grafana-datasources.yaml     # Grafana 資料源設定
├── loki-config.yaml             # Loki 儲存設定
└── promtail-config.yaml         # Promtail 收集設定
```

## 🎯 架構設計原則

### 1. 可觀測性三大支柱
- **Metrics**: 透過 Prometheus 提供量化指標
- **Logs**: 透過 Loki 提供詳細事件記錄
- **Traces**: 透過 OpenTelemetry 提供請求流程追蹤

### 2. 標準化
- 採用 OpenTelemetry 業界標準
- 支援多種協定 (gRPC, HTTP)
- 標準化的遙測資料格式

### 3. 模組化
- 每個元件職責單一且明確
- 可獨立擴展或替換
- 透過標準介面溝通

### 4. 教學友善
- 簡化的設定檔
- 清楚的資料流向
- 豐富的範例與說明

## 🚀 擴展性考量

### 生產環境建議
當您準備將此架構應用到生產環境時，考慮以下增強：

1. **高可用性**
   - 多節點 Prometheus 叢集
   - Grafana 高可用設定
   - 負載平衡器

2. **安全性**
   - TLS 加密傳輸
   - 身份驗證與授權
   - 網路隔離

3. **效能優化**
   - 資料保留策略
   - 查詢效能調優
   - 儲存容量規劃

4. **監控增強**
   - 完整的 Tracing 後端 (Jaeger)
   - 告警管理 (Alertmanager)
   - 儀表板自動化

## 🔍 故障排除指南

### 常見架構問題

1. **服務間通訊問題**
   ```bash
   # 檢查 Docker 網路
   docker network ls
   docker network inspect conf2025_monitoring
   ```

2. **資料流中斷**
   ```bash
   # 檢查 OpenTelemetry Collector 狀態
   docker-compose logs otel-collector
   ```

3. **效能問題**
   ```bash
   # 檢查資源使用
   docker stats
   ```

## 📚 延伸閱讀

- [OpenTelemetry 架構文件](https://opentelemetry.io/docs/concepts/)
- [Prometheus 架構概覽](https://prometheus.io/docs/introduction/overview/)
- [Grafana 資料源配置](https://grafana.com/docs/grafana/latest/datasources/)
- [Loki 架構設計](https://grafana.com/docs/loki/latest/architecture/)

---

## 🎯 下一步

了解系統架構後，您可以：

1. 🔍 深入學習 [Metrics 基礎](docs/01-metrics-basics.md)
2. 📝 探索 [.NET 日誌最佳實踐](docs/02-logs-dotnet.md)
3. 🔗 了解 [.NET 分散式追蹤](docs/03-tracing-dotnet.md)

現在您已經掌握了整個系統的運作原理，讓我們開始深入學習各個元件的使用方法！
