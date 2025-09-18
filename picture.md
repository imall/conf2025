# 可觀測性架構圖

> 📊 本圖表說明整個可觀測性系統的架構與資料流向，幫助新手理解各個元件的作用與關係

## 🏗️ 整體架構概觀

```mermaid
graph TB
    subgraph "🏢 您的應用程式"
        App[".NET 應用程式<br/>MyDotNetApp<br/>📱 Port: 5003"]
    end
    
    subgraph "📡 資料收集層 (OpenTelemetry)"
        App --> |"📊 Metrics<br/>📝 Logs<br/>🔍 Traces"| OTel[OpenTelemetry<br/>Collector<br/>📡 Port: 4317/4318]
    end
    
    subgraph "💾 資料儲存層"
        OTel --> |"📊 Metrics"| Prom[Prometheus<br/>時序資料庫<br/>📈 Port: 9090]
        OTel --> |"📝 Logs"| File[檔案系統<br/>/tmp/otel-logs.jsonl]
        OTel --> |"🔍 Traces"| Tempo[Tempo<br/>分散式追蹤<br/>🔍 Port: 3200]
        
        File --> |"讀取日誌"| Promtail[Promtail<br/>日誌收集器]
        Promtail --> |"傳送日誌"| Loki[Loki<br/>日誌資料庫<br/>📋 Port: 3100]
    end
    
    subgraph "🎭 視覺化層"
        Grafana[Grafana<br/>監控儀表板<br/>🎭 Port: 3000]
        Grafana --> |"查詢指標"| Prom
        Grafana --> |"查詢日誌"| Loki
        Grafana --> |"查詢追蹤"| Tempo
    end
    
    subgraph "👤 使用者"
        User[開發者/運維人員<br/>👤]
        User --> |"瀏覽器訪問"| Grafana
    end

    classDef appStyle fill:#e1f5fe,stroke:#01579b,stroke-width:2px
    classDef collectStyle fill:#f3e5f5,stroke:#4a148c,stroke-width:2px
    classDef storageStyle fill:#e8f5e8,stroke:#1b5e20,stroke-width:2px
    classDef visualStyle fill:#fff3e0,stroke:#e65100,stroke-width:2px
    classDef userStyle fill:#fce4ec,stroke:#880e4f,stroke-width:2px
    
    class App appStyle
    class OTel collectStyle
    class Prom,Loki,Tempo,File,Promtail storageStyle
    class Grafana visualStyle
    class User userStyle
```

## 🔍 三大支柱詳細說明

### 📊 Metrics (指標) 流程
```mermaid
graph LR
    A[".NET App 產生指標<br/>HTTP 請求數、回應時間"] 
    A --> B[OpenTelemetry<br/>Collector 收集]
    B --> C[Prometheus<br/>儲存時序數據]
    C --> D[Grafana<br/>製作圖表]
    
    classDef metricsStyle fill:#e3f2fd,stroke:#1565c0,stroke-width:2px
    class A,B,C,D metricsStyle
```

### 📝 Logs (日誌) 流程
```mermaid
graph LR
    A[".NET App 產生日誌<br/>錯誤、資訊、除錯訊息"] 
    A --> B[OpenTelemetry<br/>Collector 收集]
    B --> C[寫入檔案<br/>/tmp/otel-logs.jsonl]
    C --> D[Promtail<br/>讀取檔案]
    D --> E[Loki<br/>儲存日誌]
    E --> F[Grafana<br/>查詢與分析]
    
    classDef logsStyle fill:#e8f5e8,stroke:#2e7d32,stroke-width:2px
    class A,B,C,D,E,F logsStyle
```

### 🔍 Traces (分散式追蹤) 流程
```mermaid
graph LR
    A[".NET App 產生追蹤<br/>完整請求流程"] 
    A --> B[OpenTelemetry<br/>Collector 收集]
    B --> C[Tempo<br/>儲存追蹤資料]
    C --> D[Grafana<br/>視覺化請求流程]
    
    classDef tracesStyle fill:#fce4ec,stroke:#c2185b,stroke-width:2px
    class A,B,C,D tracesStyle
```

## 🌐 網路連接埠總覽

| 服務                 | 埠號      | 用途            | 外部訪問                |
| -------------------- | --------- | --------------- | ----------------------- |
| 🎭 **Grafana**        | 3000      | 監控儀表板      | ✅ http://localhost:3000 |
| 📱 **.NET App**       | 5003      | 你的應用程式    | ✅ http://localhost:5003 |
| 📈 **Prometheus**     | 9090      | 指標查詢        | ✅ http://localhost:9090 |
| 📋 **Loki**           | 3100      | 日誌 API        | ✅ http://localhost:3100 |
| 🔍 **Tempo**          | 3200      | 追蹤 API        | ✅ http://localhost:3200 |
| 📡 **OTel Collector** | 4317/4318 | 接收遙測資料    | ⚠️ 內部使用              |
| 📊 **OTel Metrics**   | 8889      | Prometheus 拉取 | ⚠️ 內部使用              |

## 🎯 資料流向解說

### 1️⃣ 資料產生階段
- **您的 .NET 應用程式** 在運行時自動產生三種資料：
  - 📊 **Metrics**: 「有多少人訪問？」「回應時間多久？」
  - 📝 **Logs**: 「發生了什麼事？」「出現什麼錯誤？」
  - 🔍 **Traces**: 「這個請求經過了哪些步驟？」

### 2️⃣ 資料收集階段
- **OpenTelemetry Collector** 像個「郵局」，負責：
  - 📨 接收所有遙測資料
  - 🏷️ 加上標籤（環境、服務名稱等）
  - 📦 打包整理
  - 🚚 分發到不同的儲存地點

### 3️⃣ 資料儲存階段
不同類型的資料，適合不同的儲存方式：
- 📊 **Metrics** → **Prometheus** (專門處理數字、圖表)
- 📝 **Logs** → **Loki** (專門處理文字、搜尋)
- 🔍 **Traces** → **Tempo** (專門處理請求流程)

### 4️⃣ 資料視覺化階段
- **Grafana** 像個「萬能遙控器」：
  - 🎯 統一介面查看所有資料
  - 📊 製作漂亮的圖表
  - 🔍 強大的搜尋與分析功能
  - 🚨 設定告警通知

## 💡 新手理解要點

### 🤔 為什麼需要這麼多工具？
- **專業分工**: 每個工具都擅長處理特定類型的資料
- **效能最佳化**: 專門工具比萬能工具更快、更穩定
- **生態系統**: 這些都是業界標準，有豐富的社群支援

### 🎯 學習順序建議
1. **先理解概念**: Metrics、Logs、Traces 是什麼？
2. **體驗工具**: 在 Grafana 中實際查看資料
3. **理解流程**: 資料如何從應用程式到達 Grafana
4. **深入配置**: 學習各個工具的細節設定

### 🔧 故障排除思路
當出問題時，按照資料流向檢查：
1. **.NET App** 有產生資料嗎？
2. **OTel Collector** 有收到資料嗎？
3. **儲存系統** (Prometheus/Loki/Tempo) 有收到資料嗎？
4. **Grafana** 能查詢到資料嗎？

## 🚀 開始使用

1. **啟動所有服務**: `docker-compose up -d`
2. **訪問您的應用程式**: http://localhost:5003
3. **產生一些活動**: 多點擊幾個 API 端點
4. **查看監控**: http://localhost:3000 (Grafana)

記住：**可觀測性就像醫院的健康檢查**
- 📊 **Metrics** = 體重、血壓、心跳 (整體健康指標)
- 📝 **Logs** = 醫生的診斷記錄 (發生了什麼)
- 🔍 **Traces** = X光片、CT掃描 (深入了解內部狀況)

有了這三樣，你就能全面了解應用程式的「健康狀況」！ 🏥✨

## 📚 名詞詳細解釋

根據上方架構圖，以下詳細說明每個元件的作用與功能：

---

### 🏢 應用程式層

#### .NET 應用程式 (MyDotNetApp)
**🎯 作用**: 您開發的主要應用程式
**🔧 功能**:
- 提供業務邏輯和 API 服務
- **自動產生遙測資料**: 透過 OpenTelemetry 套件，在執行時自動收集效能數據
- **服務埠號**: 5003 (外部可訪問)
- **產生的資料類型**:
  - 📊 HTTP 請求數量、回應時間
  - 📝 應用程式日誌、錯誤訊息
  - 🔍 完整的請求處理流程追蹤

---

### 📡 資料收集層

#### OpenTelemetry Collector (OTel Collector)
**🎯 作用**: 遙測資料的「中央郵局」
**🔧 功能**:
- **接收資料**: 從 .NET 應用程式收集所有遙測資料
- **資料處理**: 
  - 🏷️ 加上統一標籤 (環境、服務名稱、版本)
  - 📦 批次處理提升效能
  - 🔄 格式轉換與資料清理
- **資料分發**: 根據資料類型送到不同的儲存系統
- **通訊協議**: 
  - 4317 埠號 (gRPC 協議)
  - 4318 埠號 (HTTP 協議)
- **為什麼需要它**: 統一管理遙測資料，避免應用程式直接連接多個監控系統

---

### 💾 資料儲存層

#### Prometheus (普羅米修斯)
**🎯 作用**: 時序資料庫，專門儲存 📊 Metrics (指標)
**🔧 功能**:
- **資料特性**: 處理數值型時序資料 (數字 + 時間戳記)
- **儲存內容**: 
  - HTTP 請求數量 (`http_requests_total`)
  - 回應時間 (`http_request_duration_seconds`)
  - CPU、記憶體使用率
- **查詢語言**: PromQL (Prometheus Query Language)
- **資料保留**: 可設定資料保存時間
- **服務埠號**: 9090 (可直接查詢)
- **為什麼選它**: 高效率處理大量時序數據，業界標準

#### Loki (洛基)
**🎯 作用**: 日誌聚合系統，專門儲存 📝 Logs (日誌)
**🔧 功能**:
- **資料特性**: 處理文字型日誌資料
- **儲存內容**:
  - 應用程式日誌 (`logger.LogInformation("...")`)
  - 錯誤訊息 (`logger.LogError("...")`)
  - 除錯資訊
- **查詢語言**: LogQL (類似 PromQL)
- **標籤系統**: 用標籤快速篩選日誌
- **服務埠號**: 3100 (API 接口)
- **為什麼選它**: Grafana 生態系，與 Prometheus 搭配良好

#### Tempo (節拍)
**🎯 作用**: 分散式追蹤系統，專門儲存 🔍 Traces (追蹤)
**🔧 功能**:
- **資料特性**: 處理請求流程追蹤資料
- **儲存內容**:
  - 完整的 HTTP 請求處理流程
  - 每個步驟的執行時間
  - 服務間的呼叫關係
- **視覺化**: 提供時間軸式的請求流程圖
- **服務埠號**: 3200 (API 接口)
- **為什麼選它**: Grafana 官方追蹤解決方案，整合度最佳

#### 檔案系統 (/tmp/otel-logs.jsonl)
**🎯 作用**: 日誌的「中轉站」
**🔧 功能**:
- **暫存日誌**: OpenTelemetry Collector 將日誌寫入檔案
- **檔案格式**: JSON Lines (每行一個 JSON 物件)
- **為什麼需要**: Loki 不直接接收 OTLP 格式，需要透過檔案轉換

#### Promtail (普羅米修斯尾巴)
**🎯 作用**: 日誌收集代理程式
**🔧 功能**:
- **讀取檔案**: 監控 `/tmp/otel-logs.jsonl` 檔案變化
- **資料轉換**: 將 JSON 格式轉換為 Loki 可接受的格式
- **標籤提取**: 從日誌中提取重要資訊作為標籤
- **傳送資料**: 將處理好的日誌送到 Loki
- **為什麼需要**: 作為 Loki 的「眼睛」，負責收集各處的日誌

---

### 🎭 視覺化層

#### Grafana (格拉法納)
**🎯 作用**: 統一的監控儀表板平台
**🔧 功能**:
- **多資料源整合**: 
  - 📊 連接 Prometheus 查詢指標
  - 📝 連接 Loki 查詢日誌  
  - 🔍 連接 Tempo 查詢追蹤
- **視覺化功能**:
  - 📈 製作各種圖表 (折線圖、長條圖、熱力圖)
  - 🔍 強大的搜尋與過濾功能
  - 📋 日誌瀏覽與分析
  - 🕸️ 追蹤流程視覺化
- **告警功能**: 設定閾值自動通知
- **儀表板**: 可建立客製化監控面板
- **服務埠號**: 3000 (Web 介面)
- **登入帳密**: admin/admin
- **為什麼選它**: 業界標準監控平台，功能強大且易用

---

### 👤 使用者層

#### 開發者/運維人員
**🎯 作用**: 監控系統的使用者
**🔧 功能**:
- **透過瀏覽器**: 訪問 Grafana Web 介面
- **監控應用程式**: 即時查看系統狀態
- **問題診斷**: 結合 Metrics、Logs、Traces 分析問題
- **效能優化**: 根據監控數據改善系統
- **告警回應**: 收到告警時進行處理

---

## 🔄 各元件之間的關係

### 資料流向說明
1. **產生** → .NET App 自動產生遙測資料
2. **收集** → OpenTelemetry Collector 統一收集
3. **分發** → 根據資料類型分別儲存:
   - Metrics → Prometheus
   - Logs → 檔案 → Promtail → Loki  
   - Traces → Tempo
4. **查詢** → Grafana 統一查詢各個儲存系統
5. **視覺化** → 在 Grafana 中製作圖表和儀表板

### 為什麼需要這樣的架構？
- **專業分工**: 每個工具專精處理特定類型的資料
- **高效能**: 專門的儲存系統比通用資料庫更快
- **可擴展**: 可以獨立擴展各個元件
- **標準化**: 使用業界標準工具，有豐富的社群支援
- **故障隔離**: 一個元件故障不會影響其他元件

記住：就像醫院的不同科別一樣，每個工具都有自己的專長，合作起來就能提供完整的「應用程式健康檢查」服務！ 🏥✨

```mermaid
graph TB
    subgraph "LGTM Stack"
        L[Loki<br/>📋 Logs]
        G[Grafana<br/>🎭 Visualization]
        T[Tempo<br/>🔍 Traces]
        M[Mimir<br/>📊 Metrics]
    end
    
    G --> L
    G --> T
    G --> M
    
    classDef lgtm fill:#ff6b6b,color:#fff,stroke:#333,stroke-width:2px
    class L,G,T,M lgtm
```