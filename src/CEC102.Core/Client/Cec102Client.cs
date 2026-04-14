using CEC102.Core.Models;
using CEC102.Core.Security;
using Newtonsoft.Json;
using System.Text;

namespace CEC102.Core.Client;

/// <summary>
/// T/CEC 102-2016 协议客户端，封装所有主动调用对方平台的接口。
/// </summary>
/// <remarks>
/// 推荐在 ASP.NET Core 中通过 <c>services.AddCec102Client()</c> 注册，
/// 由 IHttpClientFactory 管理 HttpClient 生命周期（Typed Client 模式）。
/// 非 DI 场景（插件/控制台）请使用 <see cref="CreateStandalone"/> 工厂方法。
/// </remarks>
public class Cec102Client
{
    private readonly Cec102ClientOptions _options;
    private readonly Cec102Cryptography _crypto;
    private readonly Cec102Signature _signature;
    private readonly HttpClient _httpClient;

    private string? _accessToken;
    private DateTime _tokenExpiry = DateTime.MinValue;
    private readonly SemaphoreSlim _tokenLock = new(1, 1);

    private string? _lastTimestamp;
    private int _currentSeq;
    private readonly object _seqLock = new();

    /// <summary>
    /// DI 构造器（IHttpClientFactory Typed Client 模式）。
    /// 在 ASP.NET Core 中调用 <c>services.AddCec102Client()</c> 后，
    /// 框架从 IHttpClientFactory 自动注入 <paramref name="httpClient"/>。
    /// </summary>
    public Cec102Client(Cec102ClientOptions options, HttpClient httpClient)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _crypto = new Cec102Cryptography(options.DataSecret, options.DataSecretIv);
        _signature = new Cec102Signature(options.SigSecret);
    }

    /// <summary>
    /// 非 DI 场景工厂方法（控制台 / DLL 插件 / WinForms 等）。
    /// 使用 <see cref="SocketsHttpHandler"/> 支持连接池复用，避免 socket 耗尽。
    /// </summary>
    public static Cec102Client CreateStandalone(Cec102ClientOptions options)
    {
        var handler = new SocketsHttpHandler
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(10),
            SslOptions = new System.Net.Security.SslClientAuthenticationOptions
            {
                // 仅供测试环境使用，生产环境应移除此行并使用有效证书
                RemoteCertificateValidationCallback = (_, _, _, _) => true
            }
        };
        return new Cec102Client(options, new HttpClient(handler));
    }

 
    /// <summary>查询认证凭证（第四部分 6.4）</summary>
    public async Task<TokenResponse> QueryTokenAsync()
    {
        var req = new TokenRequest { OperatorID = _options.OperatorID, OperatorSecret = _options.OperatorSecret };
        return await PostAsync<TokenRequest, TokenResponse>("query_token", req, requireToken: false);
    }

    /// <summary>查询充电站信息（第三部分 6.5）</summary>
    public async Task<StationQueryResponse> QueryStationsInfoAsync(StationQueryRequest request)
        => await PostAsync<StationQueryRequest, StationQueryResponse>("query_stations_info", request);

    /// <summary>查询设备状态（第三部分 6.7）</summary>
    public async Task<QueryStationStatusResponse> QueryStationStatusAsync(IEnumerable<string> stationIds)
        => await PostAsync<QueryStationStatusRequest, QueryStationStatusResponse>(
            "query_station_status",
            new QueryStationStatusRequest { StationIDs = stationIds.ToList() });

    /// <summary>请求设备认证（第三部分 6.9）</summary>
    public async Task<EquipAuthResponse> QueryEquipAuthAsync(EquipAuthRequest request)
        => await PostAsync<EquipAuthRequest, EquipAuthResponse>("query_equip_auth", request);

    /// <summary>查询业务策略（第三部分 6.10）</summary>
    public async Task<BusinessPolicyResponse> QueryEquipBusinessPolicyAsync(BusinessPolicyRequest request)
        => await PostAsync<BusinessPolicyRequest, BusinessPolicyResponse>("query_equip_business_policy", request);

    /// <summary>请求启动充电（第三部分 6.11）</summary>
    public async Task<StartChargeResponse> QueryStartChargeAsync(StartChargeRequest request)
        => await PostAsync<StartChargeRequest, StartChargeResponse>("query_start_charge", request);

    /// <summary>查询充电状态（第三部分 6.12）</summary>
    public async Task<EquipChargeStatusInfo> QueryEquipChargeStatusAsync(string startChargeSeq)
        => await PostAsync<EquipChargeStatusRequest, EquipChargeStatusInfo>(
            "query_equip_charge_status",
            new EquipChargeStatusRequest { StartChargeSeq = startChargeSeq });

    /// <summary>请求停止充电（第三部分 6.13）</summary>
    public async Task<StopChargeResponse> QueryStopChargeAsync(string startChargeSeq)
        => await PostAsync<StopChargeRequest, StopChargeResponse>(
            "query_stop_charge",
            new StopChargeRequest { StartChargeSeq = startChargeSeq });

    /// <summary>请求降地锁</summary>
    public async Task<UnlockParkingLockResponse> QueryUnlockParkingLockAsync(UnlockParkingLockRequest request)
        => await PostAsync<UnlockParkingLockRequest, UnlockParkingLockResponse>("query_unLock_parking_lock", request);

    // ─────────────────────────────────────────────
    // 内部核心：Token 管理
    // ─────────────────────────────────────────────

    private async Task EnsureTokenAsync()
    {
        if (!string.IsNullOrEmpty(_accessToken) && DateTime.UtcNow < _tokenExpiry)
            return;

        await _tokenLock.WaitAsync();
        try
        {
            // 双重检查
            if (!string.IsNullOrEmpty(_accessToken) && DateTime.UtcNow < _tokenExpiry)
                return;

            var resp = await QueryTokenAsync();
            if (resp.SuccStat != 0)
                throw new InvalidOperationException($"获取 Token 失败，FailReason={resp.FailReason}");

            _accessToken = resp.AccessToken;
            // 提前 60 秒刷新，避免边界问题
            _tokenExpiry = DateTime.UtcNow.AddSeconds(resp.TokenAvailableTime - 60);
        }
        finally
        {
            _tokenLock.Release();
        }
    }

    // ─────────────────────────────────────────────
    // 内部核心：通用 POST
    // ─────────────────────────────────────────────

    private async Task<TResponse> PostAsync<TRequest, TResponse>(
        string endpoint, TRequest requestData, bool requireToken = true)
        where TResponse : new()
    {
        if (requireToken)
            await EnsureTokenAsync();

        var json = JsonConvert.SerializeObject(requestData);
        var encrypted = _crypto.Encrypt(json);
        var (timestamp, seq) = GenerateTimestampAndSeq();
        var sig = _signature.Sign(_options.OperatorID, encrypted, timestamp, seq);

        var envelope = new Models.ApiRequest
        {
            OperatorID = _options.OperatorID,
            Data = encrypted,
            TimeStamp = timestamp,
            Seq = seq,
            Sig = sig
        };

        var content = new StringContent(
            JsonConvert.SerializeObject(envelope), Encoding.UTF8, "application/json");

        using var message = new HttpRequestMessage(HttpMethod.Post, $"{_options.BaseUrl}/{endpoint}")
        {
            Content = content
        };
        message.Headers.TryAddWithoutValidation("Content-Type", "application/json; charset=utf-8");
        if (requireToken && !string.IsNullOrEmpty(_accessToken))
            message.Headers.TryAddWithoutValidation("Authorization", $"Bearer {_accessToken}");

        var httpResp = await _httpClient.SendAsync(message);
        httpResp.EnsureSuccessStatusCode();

        var body = await httpResp.Content.ReadAsStringAsync();
        var apiResp = JsonConvert.DeserializeObject<Models.ApiResponse>(body);

        if (apiResp?.Data is null or "")
            return new TResponse();

        var decrypted = _crypto.Decrypt(apiResp.Data);
        return JsonConvert.DeserializeObject<TResponse>(decrypted) ?? new TResponse();
    }

    // ─────────────────────────────────────────────
    // 内部：序列号生成（同一秒内递增，跨秒重置）
    // ─────────────────────────────────────────────

    private (string timestamp, string seq) GenerateTimestampAndSeq()
    {
        lock (_seqLock)
        {
            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            if (timestamp == _lastTimestamp)
            {
                _currentSeq++;
                if (_currentSeq > 9999)
                {
                    Thread.Sleep(1000);
                    timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
                    _currentSeq = 1;
                }
            }
            else
            {
                _currentSeq = 1;
                _lastTimestamp = timestamp;
            }
            return (timestamp, _currentSeq.ToString("D4"));
        }
    }
}
