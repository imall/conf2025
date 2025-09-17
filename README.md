# .NET 開發者可觀測性入門教學專案

> 🎯 專為 .NET 開發者設計的可觀測性 (Observability) 入門教學，從零開始學習如何為 .NET 應用程式加入監控功能

## 📖 專案簡介

這是一個完整的可觀測性教學專案，包含理論概念、實務操作和實際範例，幫助 .NET 開發者快速入門現代應用程式監控。

### 🎯 學習目標

完成此教學後，您將能夠：
- ✅ 理解可觀測性三大支柱：**Metrics**（指標）、**Logs**（日誌）、**Tracing**（追蹤）
- ✅ 在 .NET 應用程式中整合 **OpenTelemetry**
- ✅ 使用 **Prometheus + Grafana** 建立基礎監控儀表板
- ✅ 設定 **Loki** 進行日誌聚合與查詢
- ✅ 具備基本的問題診斷和效能分析能力

### 👥 適合對象

- .NET 開發者（初學者到中級）
- 對可觀測性概念陌生的工程師
- 希望為 .NET 專案加入監控功能的開發團隊
- 想學習現代 .NET 應用程式監控最佳實踐的開發者

## 🚀 快速開始

### 系統需求

- **Docker** 和 **Docker Compose**
- **.NET 9 SDK**
- **Visual Studio 2022** 或 **VS Code**（推薦）

### 一鍵啟動

```bash
# 1. 克隆專案
git clone <repository-url>
cd conf2025

# 2. 啟動所有服務
docker-compose up -d

# 3. 啟動 .NET 範例應用程式
cd MyDotNetApp
dotnet run
```

### 驗證環境

啟動完成後，您可以訪問以下服務：

| 服務            | URL                   | 說明                      |
| --------------- | --------------------- | ------------------------- |
| 🌐 .NET 應用程式 | http://localhost:5003 | 範例 ASP.NET Core API     |
| 📊 Grafana       | http://localhost:3000 | 監控儀表板（admin/admin） |
| 📈 Prometheus    | http://localhost:9090 | 指標查詢介面              |
| 📋 Loki          | http://localhost:3100 | 日誌聚合系統              |

## 📚 教學內容

### 🎬 第一階段：基礎設置（1小時）
1. **環境準備** - 快速啟動監控環境
2. **概念介紹** - 理解可觀測性基礎概念

### 💻 第二階段：實作學習（3小時）
3. **[Metrics 指標](docs/01-metrics-basics.md)** - 學習 .NET 應用程式指標監控
4. **[Logs 日誌](docs/02-logs-dotnet.md)** - 掌握 .NET 結構化日誌最佳實踐
5. **[Tracing 追蹤](docs/03-tracing-dotnet.md)** - 理解 .NET 分散式追蹤

### 🔧 第三階段：整合應用（2小時）
6. **[OpenTelemetry 整合](docs/04-opentelemetry-dotnet-setup.md)** - 完整的 .NET 整合指南
7. **[基礎監控實作](docs/05-grafana-basic-dashboards.md)** - 建立您的第一個監控方案

## 🏗️ 專案架構

```
📁 conf2025/
├── 📁 MyDotNetApp/              # .NET 9 範例應用程式
│   ├── Program.cs               # OpenTelemetry 整合範例
│   ├── appsettings.json         # 設定檔範例
│   └── ...
├── 📁 configs/                  # 監控工具設定檔
│   ├── otel-collector-config.yaml
│   ├── prometheus.yaml
│   ├── grafana-datasources.yaml
│   └── loki-config.yaml
├── 📁 docs/                     # 詳細教學文件
├── 📁 exercises/                # 實戰練習
├── docker-compose.yaml          # 一鍵啟動所有服務
└── README.md                    # 本文件
```

## 🛠️ 技術堆疊

### 監控工具
- **OpenTelemetry Collector** - 遙測資料收集與處理
- **Prometheus** - 指標儲存與查詢
- **Grafana** - 視覺化儀表板
- **Loki** - 日誌聚合系統
- **Promtail** - 日誌收集代理

### .NET 技術
- **.NET 9** - 最新的 .NET 平台
- **ASP.NET Core** - Web API 框架
- **OpenTelemetry .NET** - 遙測資料產生
- **Entity Framework Core** - 資料庫操作（範例）

## 🎯 實際範例

### 範例 API 端點

```bash
# 基本健康檢查
curl http://localhost:5003/

# 天氣預報 API（包含指標追蹤）
curl http://localhost:5003/weatherforecast

# 測試日誌輸出
curl http://localhost:5003/test-logs

# 模擬錯誤（測試錯誤追蹤）
curl http://localhost:5003/error
```

### 監控範例

在 **Grafana** 中您將看到：
- 🔢 **HTTP 請求數量和回應時間**
- 📊 **.NET GC 和記憶體使用情況**
- 🌐 **應用程式健康狀態**
- 📝 **結構化日誌查詢**

## 📋 學習檢查清單

- [ ] ✅ 成功啟動所有監控服務
- [ ] 📖 閱讀並理解三大支柱概念
- [ ] 🔧 完成 .NET 應用程式 OpenTelemetry 設定
- [ ] 📊 在 Grafana 中查看第一個指標
- [ ] 📝 在 Loki 中查詢應用程式日誌
- [ ] 🔍 使用追蹤功能分析請求流程
- [ ] 🚨 設定第一個基礎告警規則

## 📚 延伸學習

### 進階主題
- **效能調優** - 最佳化 .NET 應用程式監控效能
- **生產環境部署** - 將監控系統部署到生產環境
- **自定義指標** - 建立業務相關的自定義監控指標
- **告警策略** - 設計有效的告警機制

### 相關資源
- [OpenTelemetry .NET 官方文件](https://opentelemetry.io/docs/languages/net/)
- [Prometheus 查詢語言 PromQL](https://prometheus.io/docs/prometheus/latest/querying/)
- [Grafana 儀表板設計指南](https://grafana.com/docs/grafana/latest/dashboards/)

## 🤝 貢獻與回饋

歡迎提供回饋和建議！

- 📧 **問題回報**：發現任何問題請提交 Issue
- 💡 **功能建議**：有好的想法歡迎討論
- 📖 **文件改進**：幫助我們改善教學內容

## 📄 授權

本專案採用 MIT 授權條款，歡迎自由使用和分享。

---

## 💡 開始您的可觀測性學習之旅

準備好了嗎？讓我們從 [環境設置指南](SETUP.md) 開始，踏出 .NET 可觀測性的第一步！

🎯 **下一步**：[詳細環境設置說明 →](SETUP.md)

---

> 💫 **提示**：建議按照教學順序進行學習，每個階段都有實際操作和驗證步驟，確保您真正掌握每個概念！
