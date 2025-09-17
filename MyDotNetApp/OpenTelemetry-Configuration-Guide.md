# OpenTelemetry 配置說明

> 本檔案說明如何配置 OpenTelemetry 的不同協議選項

## 🚀 配置選項說明

### 基本配置
```json
{
  "OpenTelemetry": {
    "ServiceName": "my-dotnet-app",
    "ServiceVersion": "1.0.0",
    "Environment": "development",
    "Team": "backend",
    "Otlp": {
      "GrpcEndpoint": "http://localhost:4317",
      "HttpEndpoint": "http://localhost:4318", 
      "LogsEndpoint": "http://localhost:4318/v1/logs",
      "Protocol": "grpc",
      "LogsProtocol": "http",
      "UseUnifiedProtocol": false
    }
  }
}
```

## ⚙️ 協議配置策略

### 策略 1: 分離協議 (預設，推薦)
```json
{
  "Otlp": {
    "Protocol": "grpc",        // Traces/Metrics 使用 gRPC
    "LogsProtocol": "http",    // Logs 使用 HTTP
    "UseUnifiedProtocol": false
  }
}
```

**說明**:
- ✅ **Traces/Metrics**: 使用 gRPC (4317) - 更高效能，適合高頻率資料
- ✅ **Logs**: 使用 HTTP (4318) - 更好的相容性，適合日誌資料

### 策略 2: 統一使用 gRPC
```json
{
  "Otlp": {
    "Protocol": "grpc",
    "UseUnifiedProtocol": true
  }
}
```

**說明**:
- 所有遙測資料都使用 gRPC (4317)
- 最佳效能，但需要確保 OpenTelemetry Collector 支援 gRPC logs

### 策略 3: 統一使用 HTTP
```json
{
  "Otlp": {
    "Protocol": "http",
    "UseUnifiedProtocol": true
  }
}
```

**說明**:
- 所有遙測資料都使用 HTTP (4318)
- 最佳相容性，適合複雜網路環境

## 🔧 不同環境的配置範例

### Development 環境
```json
{
  "OpenTelemetry": {
    "Environment": "development",
    "Otlp": {
      "GrpcEndpoint": "http://localhost:4317",
      "HttpEndpoint": "http://localhost:4318",
      "LogsEndpoint": "http://localhost:4318/v1/logs",
      "Protocol": "grpc",
      "LogsProtocol": "http",
      "UseUnifiedProtocol": false
    }
  }
}
```

### Production 環境
```json
{
  "OpenTelemetry": {
    "Environment": "production",
    "Otlp": {
      "GrpcEndpoint": "https://otel-collector.company.com:4317",
      "HttpEndpoint": "https://otel-collector.company.com:4318",
      "LogsEndpoint": "https://otel-collector.company.com:4318/v1/logs",
      "Protocol": "grpc",
      "LogsProtocol": "grpc",  // 生產環境也可以使用 gRPC logs
      "UseUnifiedProtocol": true
    }
  }
}
```

## 🎯 協議選擇建議

| 場景         | Traces/Metrics | Logs | 原因                     |
| ------------ | -------------- | ---- | ------------------------ |
| **開發環境** | gRPC           | HTTP | 方便除錯，相容性好       |
| **測試環境** | gRPC           | HTTP | 模擬生產，但保持除錯友善 |
| **生產環境** | gRPC           | gRPC | 最佳效能                 |
| **受限網路** | HTTP           | HTTP | 防火牆友善               |

## 🔍 故障排除

### 連線問題
1. **檢查端點是否可達**:
   ```bash
   curl http://localhost:4317  # gRPC (可能返回錯誤，但應該有回應)
   curl http://localhost:4318  # HTTP
   ```

2. **檢查 OpenTelemetry Collector 日誌**:
   ```bash
   docker logs otel-collector
   ```

### 協議問題
1. **gRPC 連線失敗**: 檢查防火牆設定，考慮改用 HTTP
2. **HTTP 過慢**: 考慮改用 gRPC 提升效能
3. **日誌遺失**: 確認 LogsEndpoint 路徑正確 (`/v1/logs`)

## 💡 最佳實踐

1. **開發階段**: 使用分離協議 (gRPC + HTTP)
2. **生產部署**: 根據網路環境選擇統一或分離
3. **監控效能**: 觀察不同協議的效能差異
4. **備援機制**: 配置多個 endpoint 選項

這個配置系統提供了最大的靈活性，讓您可以根據具體需求選擇最適合的協議組合！
