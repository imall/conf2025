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
