# 📡 OpenTelemetry Collector 配置詳解

> 🔧 深入分析 otel-collector-config.yaml 的每個設定項目，理解資料收集與分發的核心機制

## 🎯 OpenTelemetry Collector 角色定位

OpenTelemetry Collector 是整個可觀測性系統的**核心樞紐**，就像一個智慧的**資料郵局**：

```mermaid
graph LR
    subgraph "📱 資料來源"
        APP[.NET Application<br/>MyDotNetApp]
    end
    
    subgraph "📡 OpenTelemetry Collector"
        REC[📥 Receivers<br/>接收資料]
        PROC[⚙️ Processors<br/>處理資料]
        EXP[📤 Exporters<br/>輸出資料]
        
        REC --> PROC --> EXP
    end
    
    subgraph "💾 資料目的地"
        PROM[📊 Prometheus<br/>指標]
        FILE[📁 File System<br/>日誌檔案]
        TEMPO[🔍 Tempo<br/>追蹤]
    end
    
    APP --> |OTLP| REC
    EXP --> |Metrics| PROM
    EXP --> |Logs| FILE
    EXP --> |Traces| TEMPO
    
    classDef source fill:#e1f5fe,stroke:#01579b,stroke-width:2px
    classDef collector fill:#f3e5f5,stroke:#4a148c,stroke-width:2px
    classDef destination fill:#e8f5e8,stroke:#1b5e20,stroke-width:2px
    
    class APP source
    class REC,PROC,EXP collector
    class PROM,FILE,TEMPO destination
```

## 📋 配置檔案結構分析

OpenTelemetry Collector 的配置採用 **Pipeline** 架構：

```yaml
# 配置檔案結構
receivers:     # 📥 如何接收資料
processors:    # ⚙️ 如何處理資料  
exporters:     # 📤 如何輸出資料
service:       # 🔄 如何組合 Pipeline
```

## 📥 Receivers 配置詳解

### 🔌 OTLP Receiver
```yaml
receivers:
  otlp:
    protocols:
      grpc:
        endpoint: 0.0.0.0:4317
      http:
        endpoint: 0.0.0.0:4318
```

#### 🎯 作用說明
- **接收協議**: 支援 OpenTelemetry Protocol (OTLP)
- **雙協議支援**: 同時支援 gRPC 和 HTTP

#### 🔧 配置詳解
- **gRPC (4317)**:
  - **優點**: 高效能、低延遲、壓縮率高
  - **適用**: 生產環境、高負載應用
  - **格式**: 二進制協議
  
- **HTTP (4318)**:
  - **優點**: 除錯友善、防火牆友善
  - **適用**: 開發環境、故障排除
  - **格式**: JSON over HTTP

#### 🌐 網路配置
- **綁定地址**: `0.0.0.0` (接受所有網路介面的連接)
- **Docker 映射**: 透過 Docker Compose 映射到主機埠號

## ⚙️ Processors 配置詳解

### 📦 Batch Processor
```yaml
processors:
  batch:
    timeout: 1s
    send_batch_max_size: 1024
    send_batch_size: 512
```

#### 🎯 作用說明
- **批次處理**: 將多個遙測資料打包成批次
- **效能優化**: 減少網路請求次數，提升吞吐量

#### 🔧 配置參數
- **timeout: 1s**
  - 最多等待 1 秒後就發送批次
  - 確保低延遲，避免資料積壓
  
- **send_batch_max_size: 1024**
  - 批次最大大小為 1024 個項目
  - 達到此大小立即發送
  
- **send_batch_size: 512**
  - 建議的批次大小為 512 個項目
  - 平衡效能和記憶體使用

### 🏷️ Resource Processor
```yaml
processors:
  resource:
    attributes:
      - key: environment
        value: "development"
        action: upsert
      - key: service.namespace
        value: "dotnet-apps"
        action: upsert
```

#### 🎯 作用說明
- **資源標籤**: 為所有遙測資料添加統一的資源標籤
- **環境識別**: 幫助區分不同環境和服務群組

#### 🔧 配置詳解
- **environment: "development"**
  - 標記資料來源環境
  - 在 Grafana 中可以按環境過濾
  
- **service.namespace: "dotnet-apps"**
  - 邏輯服務群組
  - 有助於多服務環境的管理
  
- **action: upsert**
  - 如果標籤已存在就更新，不存在就新增

### 🔧 Attributes Processor
```yaml
processors:
  attributes:
    actions:
      - key: loki.attribute.labels
        value: service.name, service.version, environment, level
        action: upsert
```

#### 🎯 作用說明
- **專為 Loki 優化**: 指定哪些屬性應該作為 Loki 的標籤
- **查詢效能**: 正確的標籤配置能提升查詢效能

#### 🔧 配置詳解
- **loki.attribute.labels**
  - 告訴 Loki 哪些屬性要建立索引
  - 只有這些屬性可以用於快速查詢
  
- **標籤選擇**:
  - `service.name`: 服務名稱
  - `service.version`: 服務版本
  - `environment`: 環境標識
  - `level`: 日誌等級 (INFO, ERROR, DEBUG)

## 📤 Exporters 配置詳解

### 📁 File Exporter (日誌專用)
```yaml
exporters:
  file/logs:
    path: /tmp/otel-logs.jsonl
    format: json
```

#### 🎯 作用說明
- **中介檔案**: 將日誌寫入檔案，供 Promtail 讀取
- **格式轉換**: 轉換為 JSON Lines 格式

#### 🔧 配置詳解
- **path: /tmp/otel-logs.jsonl**
  - 檔案位置: 容器內的 `/tmp` 目錄
  - 透過 Docker volume 與 Promtail 共享
  
- **format: json**
  - JSON Lines 格式：每行一個 JSON 物件
  - 便於 Promtail 解析和處理

#### 🔄 資料流程
```
OTel Collector → /tmp/otel-logs.jsonl → Promtail → Loki
```

### 📊 Prometheus Exporter (指標專用)
```yaml
exporters:
  prometheus:
    endpoint: "0.0.0.0:8889"
```

#### 🎯 作用說明
- **指標端點**: 提供 Prometheus 格式的指標端點
- **拉取模式**: Prometheus 主動來拉取資料

#### 🔧 配置詳解
- **endpoint: "0.0.0.0:8889"**
  - 監聽所有網路介面的 8889 埠號
  - Prometheus 透過此端點拉取指標

#### 🔄 資料流程
```
OTel Collector → :8889/metrics ← Prometheus (拉取)
```

### 🔍 Tempo Exporter (追蹤專用)
```yaml
exporters:
  tempo:
    endpoint: http://tempo:4317
    tls:
      insecure: true
```

#### 🎯 作用說明
- **追蹤推送**: 將追蹤資料直接推送到 Tempo
- **gRPC 協議**: 使用高效能的 gRPC 傳輸

#### 🔧 配置詳解
- **endpoint: http://tempo:4317**
  - Tempo 服務的 gRPC 端點
  - 使用 Docker 網路內的服務名稱
  
- **tls.insecure: true**
  - 不使用 TLS 加密 (內部網路)
  - 簡化開發環境配置

#### 🔄 資料流程
```
OTel Collector → tempo:4317 (gRPC) → Tempo
```

### 🐛 Debug Exporter (除錯專用)
```yaml
exporters:
  debug:
    verbosity: normal
```

#### 🎯 作用說明
- **除錯輸出**: 將資料輸出到控制台日誌
- **故障排除**: 幫助診斷資料流程問題

#### 🔧 配置詳解
- **verbosity: normal**
  - 輸出適中的除錯資訊
  - 不會過於冗長影響效能

## 🔄 Service Pipelines 配置詳解

### 📝 Logs Pipeline
```yaml
service:
  pipelines:
    logs:
      receivers: [otlp]
      processors: [resource, attributes, batch]
      exporters: [file/logs, debug]
```

#### 🔄 處理流程
1. **接收**: 從 OTLP receiver 接收日誌
2. **添加標籤**: resource processor 添加環境標籤
3. **配置 Loki**: attributes processor 設定 Loki 標籤
4. **批次處理**: batch processor 優化傳輸
5. **輸出**: 寫入檔案 + 除錯輸出

#### 🎯 設計理念
- **檔案中介**: 透過檔案與 Promtail 解耦
- **標籤優化**: 專門針對 Loki 的標籤配置

### 📊 Metrics Pipeline
```yaml
service:
  pipelines:
    metrics:
      receivers: [otlp]
      processors: [resource, batch]
      exporters: [prometheus, debug]
```

#### 🔄 處理流程
1. **接收**: 從 OTLP receiver 接收指標
2. **添加標籤**: resource processor 添加環境標籤
3. **批次處理**: batch processor 優化傳輸
4. **輸出**: Prometheus 端點 + 除錯輸出

#### 🎯 設計理念
- **簡化處理**: 指標不需要複雜的標籤轉換
- **拉取模式**: 配合 Prometheus 的拉取機制

### 🔍 Traces Pipeline
```yaml
service:
  pipelines:
    traces:
      receivers: [otlp]
      processors: [resource, batch]
      exporters: [tempo, debug]
```

#### 🔄 處理流程
1. **接收**: 從 OTLP receiver 接收追蹤
2. **添加標籤**: resource processor 添加環境標籤
3. **批次處理**: batch processor 優化傳輸
4. **輸出**: 直接推送到 Tempo + 除錯輸出

#### 🎯 設計理念
- **直接推送**: 追蹤資料直接送到 Tempo
- **高效傳輸**: 使用 gRPC 協議提升效能

## 🔗 與其他服務的關聯

### 🔌 輸入端關聯
- **.NET Application**: 透過 OTLP 協議發送資料到 4317/4318
- **Docker Compose**: 埠號映射和網路配置

### 📤 輸出端關聯
- **Prometheus**: 從 `otel-collector:8889` 拉取指標
- **Promtail**: 讀取 `/tmp/otel-logs.jsonl` 檔案
- **Tempo**: 接收來自 `tempo:4317` 的追蹤資料

### 📁 檔案系統關聯
- **Volume 共享**: `otel-logs` volume 與 Promtail 共享
- **配置掛載**: 從主機掛載 `otel-collector-config.yaml`

## 💡 配置最佳實踐

### 🚀 效能優化
```yaml
# 建議的批次處理配置
batch:
  timeout: 1s          # 低延遲
  send_batch_size: 512 # 平衡效能
  send_batch_max_size: 1024 # 避免記憶體溢出
```

### 🏷️ 標籤策略
```yaml
# 重要的資源標籤
resource:
  attributes:
    - key: environment    # 環境識別
    - key: service.namespace # 服務群組
    - key: service.version   # 版本追蹤
```

### 🔍 除錯配置
```yaml
# 開發環境建議啟用除錯
exporters:
  debug:
    verbosity: detailed  # 生產環境改為 normal
```

## 🚨 故障排除指南

### 🔍 常見問題檢查
1. **埠號衝突**: 檢查 4317, 4318, 8889 是否被占用
2. **網路連通性**: 確認 Docker 網路配置正確
3. **配置語法**: YAML 格式是否正確
4. **Volume 權限**: 檔案寫入權限是否正確

### 📊 監控建議
```bash
# 檢查 Collector 狀態
docker logs otel-collector

# 檢查指標端點
curl http://localhost:8889/metrics

# 檢查檔案輸出
docker exec otel-collector ls -la /tmp/
```

記住：OpenTelemetry Collector 是可觀測性系統的**心臟**，它協調著所有資料的收集、處理和分發，確保每個資料都能到達正確的目的地！ ❤️✨
