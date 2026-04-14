using CEC102.Core;
using CEC102.Core.Client;
using CEC102.Core.Models;
using CEC102.Core.Server;
using CEC102.Hosting;



const string KEY = "1234567890123456"; 
const string IV  = "6543210987654321";
const string SIG = "my-sig-secret";

var serverOptions = new Cec102Options
{
    OperatorID      = "MA123456789",
    OperatorSecret  = "my-operator-secret",
    DataSecret      = KEY,
    DataSecretIv    = IV,
    SigSecret       = SIG,
    VerifySignature = false,  // 测试时关闭签名验证
    IpWhiteList     = new() { "127.0.0.1" }
};

await using var server = new Cec102Server(new DemoHandler(), serverOptions);
await server.StartAsync(8088);
Console.WriteLine("CEC102 服务端已启动，监听端口 8088");


var clientOptions = new Cec102ClientOptions
{
    OperatorID     = "MA123456789",
    OperatorSecret = "my-operator-secret",
    DataSecret     = KEY,
    DataSecretIv   = IV,
    SigSecret      = SIG,
    BaseUrl        = "https://xxx.example.com/evcs/v1"  
};

var client = Cec102Client.CreateStandalone(clientOptions);


Console.WriteLine("按 Ctrl+C 退出...");
await Task.Delay(Timeout.Infinite);

class DemoHandler : ICec102Handler
{
    /// <summary>对方调用 query_token 获取凭证</summary>
    public Task<TokenResponse?> OnQueryTokenAsync(TokenRequest req)
    {
        Console.WriteLine($"[Token] OperatorID={req.OperatorID}");

        if (req.OperatorSecret != "my-operator-secret")
            return Task.FromResult<TokenResponse?>(null); // 拒绝

        return Task.FromResult<TokenResponse?>(new TokenResponse
        {
            OperatorID         = req.OperatorID,
            SuccStat           = 0,
            AccessToken        = Guid.NewGuid().ToString("N"),
            TokenAvailableTime = 7200
        });
    }

    /// <summary>设备状态变化推送</summary>
    public Task<StationStatusAckResponse> OnStationStatusAsync(StationStatusNotification n)
    {
        foreach (var s in n.StationStatusInfos)
            Console.WriteLine($"[StationStatus] StationID={s.StationID} connectors={s.ConnectorStatusInfos.Count}");
        return Task.FromResult(new StationStatusAckResponse { SuccStat = 0 });
    }

    /// <summary>启动充电结果推送</summary>
    public Task<StartChargeResultAckResponse> OnStartChargeResultAsync(StartChargeResultNotification n)
    {
        Console.WriteLine($"[StartResult] {n.StartChargeSeq} stat={n.StartChargeSeqStat}");
        return Task.FromResult(new StartChargeResultAckResponse { StartChargeSeq = n.StartChargeSeq });
    }

    /// <summary>充电中实时状态推送</summary>
    public Task<ChargeStatusAckResponse> OnChargeStatusAsync(EquipChargeStatusInfo n)
    {
        Console.WriteLine($"[ChargeStatus] {n.StartChargeSeq} soc={n.Soc}% power={n.TotalPower}度");
        return Task.FromResult(new ChargeStatusAckResponse { StartChargeSeq = n.StartChargeSeq });
    }

    /// <summary>停止充电结果推送</summary>
    public Task<StopChargeResultAckResponse> OnStopChargeResultAsync(StopChargeResultNotification n)
    {
        Console.WriteLine($"[StopResult] {n.StartChargeSeq} stat={n.SuccStat}");
        return Task.FromResult(new StopChargeResultAckResponse { StartChargeSeq = n.StartChargeSeq });
    }

    /// <summary>充电订单完结推送</summary>
    public Task<ChargeOrderAckResponse> OnChargeOrderAsync(ChargeOrderNotification n)
    {
        Console.WriteLine($"[Order] {n.StartChargeSeq} 电量={n.TotalPower}度 金额={n.TotalMoney}元");
        return Task.FromResult(new ChargeOrderAckResponse
        {
            StartChargeSeq = n.StartChargeSeq,
            ConnectorID    = n.ConnectorID,
            ConfirmResult  = 0
        });
    }

    /// <summary>地锁状态变更推送</summary>
    public Task<ParkingLockAckResponse> OnParkingLockStatusAsync(ParkingLockStatusNotification n)
    {
        Console.WriteLine($"[ParkingLock] {n.ConnectorID} lock={n.LockStatus}");
        return Task.FromResult(new ParkingLockAckResponse { ConnectorID = n.ConnectorID, SuccStat = 0 });
    }
}
