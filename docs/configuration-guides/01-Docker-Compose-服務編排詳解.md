# 🏗️ Docker Compose 服務編排詳解

> 🔧 深入分析 docker-compose.yaml 如何編排整個可觀測性系統，以及每個服務的配置細節

## 📋 服務清單與角色

```mermaid
graph TB
    subgraph "🏗️ Docker Compose 服務編排"
        OC[otel-collector<br/>📡 資料收集器]
        PT[promtail<br/>🚚 日誌收集器]
        LK[loki<br/>📝 日誌儲存]
        GF[grafana<br/>🎭 視覺化平台]
        PR[prometheus<br/>📊 指標儲存]
        TP[tempo<br/>🔍 追蹤儲存]
    end
    
    subgraph "🌐 外部世界"
        APP[.NET Application<br/>📱 Port: 5003]
        USER[使用者<br/>👤 瀏覽器]
    end
    
    APP --> |OTLP| OC
    OC --> |Metrics| PR
    OC --> |Logs 檔案| PT
    OC --> |Traces| TP
    PT --> |Logs| LK
    
    USER --> |Port 3000| GF
    GF --> PR
    GF --> LK
    GF --> TP
    
    classDef collector fill:#f3e5f5,stroke:#4a148c,stroke-width:2px
    classDef storage fill:#e8f5e8,stroke:#1b5e20,stroke-width:2px
    classDef visual fill:#fff3e0,stroke:#e65100,stroke-width:2px
    classDef external fill:#fce4ec,stroke:#880e4f,stroke-width:2px
    
    class OC,PT collector
    class LK,PR,TP storage
    class GF visual
    class APP,USER external
```

## 🔍 服務詳細分析

### 1️⃣ 📡 otel-collector 服務

```yaml
otel-collector:
  image: otel/opentelemetry-collector-contrib:latest
  command: ["--config=/etc/otel-collector-config.yaml"]
  volumes:
    - ./configs/otel-collector-config.yaml:/etc/otel-collector-config.yaml:ro
    - otel-logs:/tmp
  ports:
    - "4317:4317"   # gRPC OTLP
    - "4318:4318"   # HTTP OTLP
    - "8889:8889"   # Prometheus metrics
  depends_on:
    - loki
  networks:
    - monitoring
```

#### 🎯 服務角色
- **核心資料收集器**: 接收來自 .NET 應用程式的所有遙測資料
- **資料分發中心**: 將不同類型的資料送到對應的儲存系統

#### 🔧 配置詳解
- **映像檔**: `otel/opentelemetry-collector-contrib:latest`
  - `contrib` 版本包含更多 exporters 和 processors
- **配置檔案**: 掛載 `otel-collector-config.yaml` 到容器內
- **Volume 共享**: `otel-logs` volume 用於與 Promtail 共享日誌檔案
- **埠號映射**:
  - `4317`: gRPC OTLP 協議 (高效能)
  - `4318`: HTTP OTLP 協議 (除錯友善)
  - `8889`: Prometheus metrics endpoint
- **依賴關係**: 依賴 `loki` 服務先啟動

#### 🔗 關聯配置檔案
- **主要**: `configs/otel-collector-config.yaml`
- **相關**: 所有其他服務都會接收來自此服務的資料

### 2️⃣ 🚚 promtail 服務

```yaml
promtail:
  image: grafana/promtail:2.9.0
  volumes:
    - ./configs/promtail-config.yaml:/etc/promtail/config.yml:ro
    - otel-logs:/tmp:ro
    - promtail-data:/var/log
  command: -config.file=/etc/promtail/config.yml
  depends_on:
    - loki
  networks:
    - monitoring
```

#### 🎯 服務角色
- **日誌搬運工**: 從 OpenTelemetry Collector 產生的檔案讀取日誌
- **格式轉換器**: 將 JSON Lines 格式轉換為 Loki 可接受的格式

#### 🔧 配置詳解
- **映像檔**: `grafana/promtail:2.9.0`
- **Volume 配置**:
  - `otel-logs:/tmp:ro`: 與 otel-collector 共享日誌檔案 (唯讀)
  - `promtail-data:/var/log`: Promtail 的內部資料儲存
- **依賴關係**: 依賴 `loki` 服務

#### 🔗 關聯配置檔案
- **主要**: `configs/promtail-config.yaml`
- **依賴**: otel-collector 產生的 `/tmp/otel-logs.jsonl`

### 3️⃣ 📝 loki 服務

```yaml
loki:
  image: grafana/loki:2.9.0
  ports:
    - "3100:3100"
  volumes:
    - ./configs/loki-config.yaml:/etc/loki/local-config.yaml:ro
    - loki-data:/loki
  command: -config.file=/etc/loki/local-config.yaml
  networks:
    - monitoring
```

#### 🎯 服務角色
- **日誌資料庫**: 儲存和索引來自 Promtail 的日誌
- **查詢引擎**: 提供 LogQL 查詢介面給 Grafana

#### 🔧 配置詳解
- **映像檔**: `grafana/loki:2.9.0`
- **埠號**: `3100` (HTTP API)
- **Volume 配置**:
  - `loki-data:/loki`: 持久化日誌資料
- **無依賴**: 作為基礎服務，不依賴其他服務

#### 🔗 關聯配置檔案
- **主要**: `configs/loki-config.yaml`
- **關聯**: `configs/grafana-datasources.yaml` (作為資料源)

### 4️⃣ 🎭 grafana 服務

```yaml
grafana:
  image: grafana/grafana:latest
  ports:
    - "3000:3000"
  environment:
    - GF_SECURITY_ADMIN_USER=admin
    - GF_SECURITY_ADMIN_PASSWORD=admin
  volumes:
    - grafana-data:/var/lib/grafana
    - ./configs/grafana-datasources.yaml:/etc/grafana/provisioning/datasources/datasources.yaml:ro
  depends_on:
    - loki
  networks:
    - monitoring
```

#### 🎯 服務角色
- **視覺化平台**: 統一的監控儀表板
- **資料查詢**: 從所有三大支柱的儲存系統查詢資料

#### 🔧 配置詳解
- **映像檔**: `grafana/grafana:latest`
- **埠號**: `3000` (Web UI)
- **環境變數**: 設定預設管理員帳號密碼
- **Volume 配置**:
  - `grafana-data:/var/lib/grafana`: 持久化 Grafana 設定和儀表板
  - 自動配置資料源

#### 🔗 關聯配置檔案
- **主要**: `configs/grafana-datasources.yaml`
- **連接**: 所有儲存系統 (Prometheus, Loki, Tempo)

### 5️⃣ 📊 prometheus 服務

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

#### 🎯 服務角色
- **指標資料庫**: 儲存時序資料
- **資料拉取**: 主動從 OpenTelemetry Collector 拉取指標

#### 🔧 配置詳解
- **映像檔**: `prom/prometheus:latest`
- **埠號**: `9090` (Web UI + API)
- **Volume 配置**:
  - `prometheus-data:/prometheus`: 持久化指標資料
- **啟動參數**: 詳細的 Prometheus 配置

#### 🔗 關聯配置檔案
- **主要**: `configs/prometheus.yaml`
- **拉取來源**: otel-collector:8889

### 6️⃣ 🔍 tempo 服務

```yaml
tempo:
  image: grafana/tempo:2.4.1
  command: ["-config.file=/etc/tempo.yaml"]
  volumes:
    - ./configs/tempo.yaml:/etc/tempo.yaml:ro
    - tempo-data:/var/tempo
  ports:
    - "3200:3200"   # Tempo HTTP API
  networks:
    - monitoring
  healthcheck:
    test: ["CMD", "wget", "-qO-", "http://localhost:3200/ready"]
    interval: 10s
    timeout: 5s
    retries: 5
```

#### 🎯 服務角色
- **追蹤資料庫**: 儲存分散式追蹤資料
- **追蹤查詢**: 提供追蹤查詢 API 給 Grafana

#### 🔧 配置詳解
- **映像檔**: `grafana/tempo:2.4.1`
- **埠號**: `3200` (HTTP API)
- **Volume 配置**:
  - `tempo-data:/var/tempo`: 持久化追蹤資料
- **健康檢查**: 確保服務正常運行

#### 🔗 關聯配置檔案
- **主要**: `configs/tempo.yaml`
- **接收來源**: otel-collector (透過 gRPC)

## 🌐 網路架構分析

### 📡 monitoring 網路
```yaml
networks:
  monitoring:
    driver: bridge
```

#### 🔧 網路特性
- **類型**: Bridge 網路
- **隔離性**: 所有服務在同一網路中，可以用服務名稱互相通訊
- **DNS**: Docker 自動提供服務名稱解析

#### 🔗 服務間通訊
```
otel-collector:4317/4318  ← .NET App
otel-collector:8889       ← prometheus
tempo:4317               ← otel-collector  
loki:3100                ← promtail
prometheus:9090          ← grafana
loki:3100                ← grafana
tempo:3200               ← grafana
```

## 💾 Volume 架構分析

### 📁 持久化 Volumes
```yaml
volumes:
  loki-data:          # Loki 日誌資料
  grafana-data:       # Grafana 設定和儀表板
  prometheus-data:    # Prometheus 指標資料
  otel-logs:          # OpenTelemetry 和 Promtail 共享日誌
  promtail-data:      # Promtail 內部資料
  tempo-data:         # Tempo 追蹤資料
```

#### 🎯 Volume 用途分析
- **資料持久化**: 重啟容器後資料不會遺失
- **服務間共享**: `otel-logs` 在 otel-collector 和 promtail 間共享
- **配置掛載**: 從主機掛載配置檔案到容器

## 🚪 埠號映射策略

### 🌐 外部訪問埠號
| 服務 | 內部埠號 | 外部埠號 | 用途 |
|------|---------|---------|------|
| Grafana | 3000 | 3000 | Web UI 主要入口 |
| Prometheus | 9090 | 9090 | 指標查詢和管理 |
| Loki | 3100 | 3100 | 日誌 API |
| Tempo | 3200 | 3200 | 追蹤 API |
| OTel Collector | 4317/4318 | 4317/4318 | 接收應用程式資料 |

### ⚠️ 內部專用埠號
| 服務 | 埠號 | 用途 |
|------|------|------|
| OTel Collector | 8889 | Prometheus metrics (內部) |

## 🔄 啟動順序與依賴關係

```mermaid
graph TD
    A[loki] --> B[otel-collector]
    A --> C[promtail]
    A --> D[grafana]
    
    E[prometheus] 
    F[tempo]
    
    classDef base fill:#e8f5e8,stroke:#2e7d32,stroke-width:2px
    classDef dependent fill:#e3f2fd,stroke:#1565c0,stroke-width:2px
    classDef independent fill:#fff3e0,stroke:#e65100,stroke-width:2px
    
    class A base
    class B,C,D dependent
    class E,F independent
```

### 📋 啟動順序說明
1. **基礎服務**: `loki`, `prometheus`, `tempo` (無依賴)
2. **依賴服務**: `otel-collector`, `promtail`, `grafana` (依賴 loki)

## 💡 最佳實踐建議

### 🔧 配置管理
- **版本固定**: 使用特定版本標籤而非 `latest`
- **配置分離**: 所有配置檔案集中在 `configs/` 目錄
- **唯讀掛載**: 配置檔案使用 `:ro` 唯讀掛載

### 🔒 安全考量
- **網路隔離**: 使用專用網路 `monitoring`
- **密碼管理**: 考慮使用 Docker secrets 管理密碼
- **埠號限制**: 只暴露必要的埠號

### 📊 監控建議
- **健康檢查**: 為關鍵服務添加 healthcheck
- **資源限制**: 考慮添加 CPU 和記憶體限制
- **重啟策略**: 添加適當的重啟策略

記住：Docker Compose 是整個可觀測性系統的**指揮中心**，它協調所有服務的啟動、網路和儲存，確保整個系統能夠和諧運作！ 🎼✨
