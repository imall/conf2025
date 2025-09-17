# .NET 開發者可觀測性入門教學

## 📋 教學概述

本教學專為 .NET 開發者設計，提供可觀測性的入門知識和實務操作指南。透過此專案，.NET 開發者將能夠：

1. 理解可觀測性三大支柱 (Metrics、Tracing、Logs) 的基本概念
2. 學會在 .NET 應用程式中整合 OpenTelemetry
3. 掌握基本的監控工具使用方法
4. 具備初步的問題診斷能力

## 🎯 目標受眾

- .NET 開發者 (初學者到中級)
- 對可觀測性概念陌生的 .NET 工程師
- 希望為 .NET 應用程式加入監控功能的開發者
- 想要了解現代 .NET 應用程式監控最佳實踐的團隊

## 📚 教學內容架構

### 第一階段：基礎設置 (1小時)
1. **環境準備與專案介紹**
   - Docker Compose 環境快速啟動
   - 各監控工具簡介 (Prometheus、Grafana、Loki)
   - .NET 範例應用程式介紹

2. **可觀測性基礎概念**
   - 什麼是可觀測性？為什麼 .NET 開發者需要它？
   - 三大支柱簡介：Metrics、Tracing、Logs
   - OpenTelemetry 在 .NET 中的角色

### 第二階段：實作與理解 (3小時)
3. **Metrics (指標) - .NET 實務**
   - .NET 中的常見指標類型
   - 使用 Prometheus 觀察 .NET 應用程式
   - Grafana 基礎儀表板操作

4. **Logs (日誌) - .NET 最佳實踐**
   - .NET 結構化日誌設計
   - 整合 Serilog 與 OpenTelemetry
   - Loki 日誌查詢基礎

5. **Tracing (追蹤) - .NET 分散式追蹤**
   - .NET 中的 Activity 和 Span 概念
   - HTTP 請求追蹤實作
   - 簡單的效能瓶頸識別

### 第三階段：整合應用 (2小時)
6. **OpenTelemetry .NET 整合**
   - NuGet 套件安裝與設定
   - appsettings.json 設定最佳實踐
   - 常見的 .NET 整合問題排除

7. **基礎監控實作**
   - 建立第一個 .NET 應用程式監控
   - 簡單的告警設定
   - 基本問題診斷流程

## 📝 需要完成的文件清單

### 1. 專案說明文件
- [ ] `README.md` - 專案總覽與快速開始指南
- [ ] `SETUP.md` - 詳細環境設置說明
- [ ] `ARCHITECTURE.md` - 系統架構說明

### 2. 可觀測性三大支柱基礎指南
- [ ] `docs/01-metrics-basics.md` - Metrics 基礎指南 (.NET 重點)
- [ ] `docs/02-logs-dotnet.md` - .NET 日誌最佳實踐
- [ ] `docs/03-tracing-dotnet.md` - .NET 分散式追蹤入門

### 3. .NET 實務操作指南
- [ ] `docs/04-opentelemetry-dotnet-setup.md` - OpenTelemetry .NET 設定指南
- [ ] `docs/05-grafana-basic-dashboards.md` - 基礎 Grafana 儀表板
- [ ] `docs/06-simple-alerting.md` - 簡單告警設定
- [ ] `docs/07-troubleshooting-basics.md` - 基礎問題排除

### 4. .NET 開發者實用技巧
- [ ] `docs/08-dotnet-performance-monitoring.md` - .NET 效能監控要點
- [ ] `docs/09-common-dotnet-issues.md` - 常見 .NET 監控問題
- [ ] `docs/10-dotnet-best-practices.md` - .NET 可觀測性最佳實踐

### 5. 實務演練
- [ ] `exercises/` 目錄 - .NET 可觀測性練習場景
- [ ] `examples/` 目錄 - 更多 .NET 範例程式碼

## 🚀 .NET 應用程式範例擴充計畫

### 1. 當前 .NET 應用程式增強
- [ ] 增加常見的 .NET 業務場景 (CRUD 操作)
- [ ] 添加 Entity Framework 資料庫操作範例
- [ ] 加入 HttpClient 外部 API 呼叫示例
- [ ] 實現基本錯誤處理和重試機制
- [ ] 添加背景服務 (BackgroundService) 監控範例

### 2. .NET 特定場景
- [ ] ASP.NET Core MVC/API 監控範例
- [ ] .NET 控制台應用程式監控
- [ ] .NET Worker Service 範例
- [ ] SignalR 即時通訊監控

### 3. 常見 .NET 整合場景
- [ ] SQL Server 連線監控
- [ ] Redis 快取操作追蹤
- [ ] 訊息佇列 (Azure Service Bus/RabbitMQ) 整合
- [ ] Azure 服務整合範例

### 4. 基礎監控工具設定
- [ ] 基本 Grafana 儀表板模板 (.NET 專用)
- [ ] 簡單告警規則範例
- [ ] .NET 應用程式健康檢查整合

## 🔧 技術堆疊說明

### 核心元件
- **OpenTelemetry Collector**: 遙測資料收集與處理
- **Prometheus**: 指標儲存與查詢
- **Grafana**: 視覺化儀表板
- **Loki**: 日誌聚合系統
- **Promtail**: 日誌收集代理

### 應用程式
- **.NET 9 ASP.NET Core**: 主要範例應用程式
- **Entity Framework Core**: 資料庫操作範例
- **Docker Compose**: 本地開發環境
- **NuGet 套件**: OpenTelemetry .NET 相關套件

## 📊 學習進度追蹤

### 評估標準
1. **基礎概念理解** (40%)
   - 可觀測性三大支柱基本理解
   - .NET 中的監控需求認知

2. **實務操作** (50%)
   - 能夠設定基本的 .NET 應用程式監控
   - 熟悉基礎工具操作 (Grafana、Prometheus)
   - 能夠讀懂基本的監控資料

3. **問題診斷** (10%)
   - 基本的問題識別能力
   - 知道如何查看日誌和指標

### 里程碑檢查點
- [ ] 完成環境建置並成功運行範例 (第1天)
- [ ] 理解三大支柱基本概念 (第1天)
- [ ] 成功設定 .NET 應用程式基礎監控 (第2天)
- [ ] 能夠操作 Grafana 查看基本指標 (第2天)
- [ ] 了解日誌查詢和追蹤基礎 (第3天)
- [ ] 完成簡單的監控場景設定 (第3天)

## 🎯 學習成果

.NET 開發者完成此教學後應該能夠：

1. **理解基礎概念** - 知道什麼是可觀測性及其在 .NET 開發中的重要性
2. **設定基本監控** - 能夠為 .NET 應用程式加入基礎的監控功能
3. **使用監控工具** - 熟悉 Grafana、Prometheus 等工具的基本操作
4. **讀懂監控資料** - 能夠理解基本的指標、日誌和追蹤資訊
5. **識別常見問題** - 具備基礎的問題診斷能力

## 📅 建議實施時間表

| 天數  | 主要任務               | 預期成果                        |
| ----- | ---------------------- | ------------------------------- |
| 第1天 | 完成基礎文檔和環境設置 | README、基礎概念介紹、環境可用  |
| 第2天 | 撰寫三大支柱基礎指南   | Metrics、Logs、Tracing 基礎文檔 |
| 第3天 | 完成 .NET 實務操作指南 | OpenTelemetry .NET 設定指南     |
| 第4天 | 擴充 .NET 範例應用程式 | 更多實際場景的 .NET 範例        |
| 第5天 | 建立基礎練習和驗證測試 | 可操作的練習材料                |

## 🔄 持續改進計畫

1. **收集開發者回饋** - 了解 .NET 開發者的實際需求
2. **更新 .NET 相關內容** - 跟上 .NET 和 OpenTelemetry 最新發展
3. **擴充實用場景** - 增加更多 .NET 開發中的實際監控案例
4. **建立 .NET 社群資源** - 分享 .NET 可觀測性最佳實踐

---

## 下一步行動

1. **立即開始**: 建立 README.md，說明此 .NET 可觀測性教學專案
2. **建立基礎文檔**: 先完成概念介紹和環境設置說明
3. **逐步完善**: 按照三大支柱順序建立 .NET 專用指南
4. **驗證範例**: 確保所有 .NET 範例和指南可正常運作

此教學將幫助 .NET 開發者快速入門可觀測性，並具備在實際專案中應用的基礎能力。
