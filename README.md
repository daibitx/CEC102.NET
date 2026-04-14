# CEC102.NET

[![NuGet](https://img.shields.io/nuget/v/CEC102.Core)](https://www.nuget.org/packages/CEC102.Core)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-7.0-blue)](https://dotnet.microsoft.com)

**T/CEC 102-2016《电动汽车充换电服务信息交换》互联互通协议标准库**

面向运营平台间互联互通场景（如与浩瀚能源等第三方平台对接），封装全部协议细节：AES-128-CBC 加解密、HMAC-MD5 签名、HTTP 端点路由、Token 自动刷新。

---

## 项目结构

```
CEC102.NET/
├── src/
│   ├── CEC102.Core/          # 零依赖核心库（模型 + 加解密 + 签名 + 客户端 + Handler接口）
│   ├── CEC102.AspNetCore/    # 集成到现有 ASP.NET Core 应用
│   └── CEC102.Hosting/       # 独立内嵌 Kestrel 服务器（适用于 DLL / 插件 / 桌面程序）
├── samples/
│   └── ConsoleDemo/          # 完整使用示例（服务端 + 客户端）
├── Directory.Build.props
├── LICENSE
└── README.md
```

---

## 快速开始

### 方式一：集成到 ASP.NET Core（推荐 Web API 项目）

**1. 安装包**

```bash
dotnet add package CEC102.Core
dotnet add package CEC102.AspNetCore
```

**2. 实现 `ICec102Handler` — 编写你的业务逻辑**

```csharp
using CEC102.Core.Models;
using CEC102.Core.Server;

public class MyHandler : ICec102Handler
{
    // 对方调用 query_token 获取凭证
    public Task<TokenResponse?> OnQueryTokenAsync(TokenRequest req)
    {
        if (req.OperatorSecret != "你的密钥") return Task.FromResult<TokenResponse?>(null);
        return Task.FromResult<TokenResponse?>(new TokenResponse
        {
            OperatorID = req.OperatorID,
            SuccStat = 0,
            AccessToken = Guid.NewGuid().ToString("N"),
            TokenAvailableTime = 7200
        });
    }

    // 充电订单完结推送
    public Task<ChargeOrderAckResponse> OnChargeOrderAsync(ChargeOrderNotification n)
    {
        Console.WriteLine($"订单 {n.StartChargeSeq} 完成，电量 {n.TotalPower} 度，金额 {n.TotalMoney} 元");
        return Task.FromResult(new ChargeOrderAckResponse
        {
            StartChargeSeq = n.StartChargeSeq,
            ConnectorID = n.ConnectorID,
            ConfirmResult = 0
        });
    }

    // 其他方法按需实现（共 7 个）...
    public Task<StationStatusAckResponse> OnStationStatusAsync(StationStatusNotification n) => ...;
    public Task<StartChargeResultAckResponse> OnStartChargeResultAsync(StartChargeResultNotification n) => ...;
    public Task<ChargeStatusAckResponse> OnChargeStatusAsync(EquipChargeStatusInfo n) => ...;
    public Task<StopChargeResultAckResponse> OnStopChargeResultAsync(StopChargeResultNotification n) => ...;
    public Task<ParkingLockAckResponse> OnParkingLockStatusAsync(ParkingLockStatusNotification n) => ...;
}
```

**3. 注册服务并映射端点**

```csharp
// Program.cs
builder.Services
    .AddCec102(opt =>
    {
        opt.OperatorID     = "MA123456789";    // 我方运营商ID
        opt.OperatorSecret = "my-secret";      // 我方密钥
        opt.SigSecret      = "sig-secret";     // HMAC-MD5 签名密钥
        opt.DataSecret     = "1234567890123456"; // AES-128 密钥（16字节）
        opt.DataSecretIv   = "6543210987654321"; // AES-128 IV（16字节）
        opt.IpWhiteList    = new() { "1.2.3.4" }; // IP 白名单（空 = 不限）
    })
    .AddHandler<MyHandler>();  // 注册你的 Handler（Scoped）

// ...

app.MapCec102(); // 自动注册全部 7 个端点
```

---

### 方式二：独立服务器（DLL / 插件 / 控制台 / WinForms）

```bash
dotnet add package CEC102.Core
dotnet add package CEC102.Hosting
```

```csharp
using CEC102.Core;
using CEC102.Hosting;

var options = new Cec102Options
{
    DataSecret = "1234567890123456",
    DataSecretIv = "6543210987654321",
    SigSecret = "sig-secret"
};

await using var server = new Cec102Server(new MyHandler(), options);
await server.StartAsync(8088); // 监听 0.0.0.0:8088

Console.WriteLine("服务器已启动，按 Ctrl+C 退出");
await Task.Delay(Timeout.Infinite);
```

---

### 主动调用对方接口（客户端）

```bash
dotnet add package CEC102.Core
```

```csharp
using CEC102.Core;
using CEC102.Core.Client;

var client = new Cec102Client(new Cec102ClientOptions
{
    OperatorID     = "MA123456789",
    OperatorSecret = "my-secret",
    SigSecret      = "sig-secret",
    DataSecret     = "1234567890123456",
    DataSecretIv   = "6543210987654321",
    BaseUrl        = "https://xxx.example.com/evcs/v1" // 对方接口根地址
});

// Token 自动获取和刷新（无需手动管理）

// 请求启动充电
var result = await client.QueryStartChargeAsync(new StartChargeRequest
{
    StartChargeSeq = "MA12345678900000000001",
    ConnectorID = "MA1234567890001001"
});

// 查询充电状态
var status = await client.QueryEquipChargeStatusAsync("MA12345678900000000001");

// 请求停止充电
await client.QueryStopChargeAsync("MA12345678900000000001");
```

---

## 支持的接口

### 服务端端点（对方推送 → 我方接收）

| 端点 | 标准接口名 | Handler 方法 |
|------|-----------|-------------|
| `POST /query_token` | 获取认证凭证 | `OnQueryTokenAsync` |
| `POST /notification_stationStatus` | 设备状态变化 | `OnStationStatusAsync` |
| `POST /notification_start_charge_result` | 启动充电结果 | `OnStartChargeResultAsync` |
| `POST /notification_equip_charge_status` | 充电中状态 | `OnChargeStatusAsync` |
| `POST /notification_stop_charge_result` | 停止充电结果 | `OnStopChargeResultAsync` |
| `POST /notification_charge_order_info` | 充电订单完结 | `OnChargeOrderAsync` |
| `POST /notification_parkingLock_status` | 地锁状态变更 | `OnParkingLockStatusAsync` |

### 客户端方法（我方主动调用对方）

| 方法 | 标准接口名 |
|------|-----------|
| `QueryTokenAsync()` | query_token — 获取凭证 |
| `QueryStationsInfoAsync()` | query_stations_info — 查询充电站信息 |
| `QueryStationStatusAsync()` | query_station_status — 查询设备状态 |
| `QueryEquipAuthAsync()` | query_equip_auth — 设备认证 |
| `QueryEquipBusinessPolicyAsync()` | query_equip_business_policy — 业务策略 |
| `QueryStartChargeAsync()` | query_start_charge — 请求启动充电 |
| `QueryEquipChargeStatusAsync()` | query_equip_charge_status — 查询充电状态 |
| `QueryStopChargeAsync()` | query_stop_charge — 请求停止充电 |
| `QueryUnlockParkingLockAsync()` | query_unLock_parking_lock — 降地锁 |

---

## 配置项说明

### `Cec102Options`（服务端）

| 属性 | 说明 |
|------|------|
| `OperatorID` | 我方运营商ID（9字符组织机构代码） |
| `OperatorSecret` | 我方运营商密钥（验证对方 token 请求） |
| `SigSecret` | HMAC-MD5 签名密钥 |
| `DataSecret` | AES-128-CBC 加密密钥（**必须16字节**） |
| `DataSecretIv` | AES-128-CBC 加密向量（**必须16字节**） |
| `IpWhiteList` | IP 白名单列表，空集合表示不限制 |
| `VerifySignature` | 是否验证请求签名，默认 `true`（测试时可设为 `false`） |

### `Cec102ClientOptions`（客户端）

与上表相同，另加：

| 属性 | 说明 |
|------|------|
| `BaseUrl` | 对方接口根地址，如 `https://xxx.com/evcs/v1` |

---

## 协议参考

- **T/CEC 102-2016** 《电动汽车充换电服务信息交换》第三部分、第四部分
- 安全层：AES-128-CBC（第四部分 6.3）、HMAC-MD5 签名（第四部分 6.2）
- 认证：Bearer Token（第四部分 6.4）

---

## License

[MIT](LICENSE)
