# 環境設置指南

> 📋 本指南將協助您建立完整的 .NET 可觀測性學習環境，包含所有必要的工具和服務

## 🎯 設置目標

完成本指南後，您將擁有：
- ✅ 完整的監控工具堆疊（Prometheus、Grafana、Loki）
- ✅ 可運行的 .NET 9 範例應用程式
- ✅ OpenTelemetry 資料收集器
- ✅ 可視化儀表板和日誌查詢介面

## 📋 系統需求

### 必要軟體
- **Docker Desktop** (版本 4.0 或以上)
- **.NET 9 SDK** 
- **Git**

### 推薦軟體
- **Visual Studio Code** 或 **Visual Studio 2022**
- **Docker Compose** (通常隨 Docker Desktop 安裝)

### 硬體需求
- **RAM**: 至少 4GB 可用記憶體
- **磁碟空間**: 至少 2GB 可用空間
- **CPU**: 支援虛擬化的處理器

## 🔧 詳細安裝步驟

### 步驟 1: 安裝 Docker Desktop

#### Windows
1. 從 [Docker 官網](https://www.docker.com/products/docker-desktop/) 下載 Docker Desktop
2. 執行安裝程式並重新啟動電腦
3. 啟動 Docker Desktop 並確認 WSL 2 已啟用

#### macOS
1. 從 [Docker 官網](https://www.docker.com/products/docker-desktop/) 下載適合您 Mac 的版本
2. 拖拉 Docker.app 到 Applications 資料夾
3. 啟動 Docker Desktop

#### Linux (Ubuntu/Debian)
```bash
# 更新套件索引
sudo apt update

# 安裝 Docker
sudo apt install docker.io docker-compose

# 啟動 Docker 服務
sudo systemctl start docker
sudo systemctl enable docker

# 將使用者加入 docker 群組
sudo usermod -aG docker $USER
```

### 步驟 2: 安裝 .NET 9 SDK

#### Windows & macOS
1. 訪問 [.NET 官網](https://dotnet.microsoft.com/download/dotnet/9.0)
2. 下載並安裝 .NET 9 SDK

#### Linux (Ubuntu/Debian)
```bash
# 安裝 Microsoft 套件簽章金鑰
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb

# 安裝 .NET SDK
sudo apt update
sudo apt install dotnet-sdk-9.0
```

### 步驟 3: 驗證安裝

```bash
# 確認 Docker 版本
docker --version
docker-compose --version

# 確認 .NET 版本
dotnet --version
```

預期輸出範例：
```
Docker version 24.0.x
Docker Compose version v2.x.x
9.0.xxx
```

## 🚀 啟動專案環境

### 1. 克隆專案

```bash
# 克隆專案（請替換為實際的儲存庫 URL）
git clone <repository-url>
cd conf2025
```

### 2. 啟動監控服務

```bash
# 啟動所有監控服務（在背景執行）
docker-compose up -d

# 查看服務狀態
docker-compose ps
```

**預期看到的服務列表**：
```
NAME                   IMAGE                                    STATUS
conf2025-grafana-1     grafana/grafana:latest                  Up
conf2025-loki-1        grafana/loki:2.9.0                      Up
conf2025-otel-collector-1  otel/opentelemetry-collector-contrib:latest  Up
conf2025-prometheus-1  prom/prometheus:latest                  Up
conf2025-promtail-1    grafana/promtail:2.9.0                  Up
```

### 3. 啟動 .NET 應用程式

```bash
# 進入 .NET 專案目錄
cd MyDotNetApp

# 還原 NuGet 套件
dotnet restore

# 編譯專案
dotnet build

# 啟動應用程式
dotnet run
```

**預期看到的輸出**：
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5003
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

## ✅ 環境驗證

### 1. 服務可用性檢查

開啟瀏覽器並訪問以下 URL，確認所有服務正常運行：

| 服務            | URL                         | 預期結果                 |
| --------------- | --------------------------- | ------------------------ |
| 🌐 .NET 應用程式 | http://localhost:5003       | 顯示 "Hello World!"      |
| 📊 Grafana       | http://localhost:3000       | 顯示登入頁面             |
| 📈 Prometheus    | http://localhost:9090       | 顯示 Prometheus 查詢介面 |
| 📋 Loki          | http://localhost:3100/ready | 顯示 "ready"             |

### 2. API 端點測試

```bash
# 測試基本端點
curl http://localhost:5003/

# 測試天氣 API
curl http://localhost:5003/weatherforecast

# 測試日誌輸出
curl http://localhost:5003/test-logs
```

### 3. Grafana 初始設定

1. 訪問 http://localhost:3000
2. 使用預設帳號登入：
   - **用戶名**: `admin`
   - **密碼**: `admin`
3. 跳過密碼變更（或設定新密碼）
4. 您應該看到已預先設定的資料源

### 4. 監控資料驗證

#### 檢查 Prometheus 指標
1. 訪問 http://localhost:9090
2. 在查詢框輸入：`up`
3. 點擊 "Execute"
4. 確認看到所有服務的狀態為 `1`（表示正常運行）

#### 檢查 OpenTelemetry 資料收集
```bash
# 產生一些測試流量
for i in {1..10}; do
  curl http://localhost:5003/weatherforecast
  sleep 1
done
```

## 🔧 常見問題排除

### 問題 1: Docker 服務無法啟動

**錯誤訊息**: `Cannot connect to the Docker daemon`

**解決方案**:
```bash
# 確認 Docker 服務是否正在運行
docker info

# 重新啟動 Docker Desktop (Windows/macOS)
# 或重新啟動 Docker 服務 (Linux)
sudo systemctl restart docker
```

### 問題 2: 連接埠衝突

**錯誤訊息**: `Port 3000 is already in use`

**解決方案**:
```bash
# 查看佔用連接埠的程序
netstat -tulpn | grep :3000  # Linux/macOS
netstat -ano | findstr :3000  # Windows

# 停止衝突的服務或修改 docker-compose.yaml 中的連接埠對應
```

### 問題 3: .NET 應用程式無法啟動

**錯誤訊息**: `It was not possible to find any compatible framework version`

**解決方案**:
```bash
# 確認 .NET 版本
dotnet --list-sdks

# 確認專案目標框架
cat MyDotNetApp/MyDotNetApp.csproj | grep TargetFramework
```

### 問題 4: 監控資料沒有顯示

**可能原因**:
1. OpenTelemetry Collector 設定問題
2. 網路連線問題
3. 防火牆阻擋

**檢查步驟**:
```bash
# 檢查 Docker 容器日誌
docker-compose logs otel-collector
docker-compose logs prometheus
docker-compose logs grafana

# 檢查網路連線
curl http://localhost:4317  # OpenTelemetry gRPC
curl http://localhost:4318  # OpenTelemetry HTTP
```

## 📊 效能調優建議

### Docker 資源分配
建議為 Docker Desktop 分配：
- **CPU**: 2-4 核心
- **記憶體**: 4-6GB
- **磁碟空間**: 至少 20GB

### 監控資料保留
預設設定保留 15 天的資料，如需調整：

```yaml
# 在 docker-compose.yaml 中修改 Prometheus 設定
command:
  - '--storage.tsdb.retention.time=7d'  # 保留 7 天
```

## 🎯 下一步

環境設置完成後，您可以：

1. 📖 閱讀 [系統架構說明](ARCHITECTURE.md)
2. 🔍 開始學習 [Metrics 基礎指南](docs/01-metrics-basics.md)
3. 🛠️ 探索 [.NET OpenTelemetry 整合](docs/04-opentelemetry-dotnet-setup.md)

## 💡 開發環境建議

### VS Code 擴充套件
推薦安裝以下擴充套件以提升開發體驗：
- **C# Dev Kit** - .NET 開發支援
- **Docker** - Docker 容器管理
- **YAML** - YAML 檔案語法高亮
- **REST Client** - API 測試

### 實用命令別名
```bash
# 在 ~/.bashrc 或 ~/.zshrc 中加入
alias dcu='docker-compose up -d'
alias dcd='docker-compose down'
alias dcl='docker-compose logs -f'
alias dps='docker-compose ps'
```

---

## 🎉 恭喜！

您已成功建立了 .NET 可觀測性學習環境！現在可以開始探索可觀測性的三大支柱了。

📚 **接下來**: [了解系統架構 →](ARCHITECTURE.md)
