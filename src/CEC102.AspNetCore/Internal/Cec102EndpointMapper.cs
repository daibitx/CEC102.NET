using CEC102.Core;
using CEC102.Core.Models;
using CEC102.Core.Security;
using CEC102.Core.Server;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Newtonsoft.Json;

namespace CEC102.AspNetCore.Internal;

/// <summary>
/// 将所有 T/CEC 102 服务端端点注册到路由。
/// 被 CEC102.AspNetCore（集成模式）和 CEC102.Hosting（独立模式）共用。
/// </summary>
internal static class Cec102EndpointMapper
{
    /// <summary>
    /// 注册全部7个通知端点。
    /// </summary>
    /// <param name="endpoints">路由构建器</param>
    /// <param name="options">服务端配置</param>
    /// <param name="resolveHandler">每次请求时解析 handler 的委托（支持 DI Scope 或固定实例）</param>
    internal static void Map(
        IEndpointRouteBuilder endpoints,
        Cec102Options options,
        Func<HttpContext, ICec102Handler> resolveHandler)
    {
        var crypto = new Cec102Cryptography(options.DataSecret, options.DataSecretIv);
        var sig = new Cec102Signature(options.SigSecret);

        endpoints.MapPost("/query_token", ctx =>
            Handle(ctx, crypto, sig, verifySignature: false, resolveHandler, async (h, env) =>
            {
                var req = Dec<TokenRequest>(crypto, env.Data);
                var resp = await h.OnQueryTokenAsync(req);
                return resp ?? new TokenResponse { OperatorID = req.OperatorID, SuccStat = 1, FailReason = 2 };
            }));

        endpoints.MapPost("/notification_stationStatus", ctx =>
            Handle(ctx, crypto, sig, options.VerifySignature, resolveHandler, async (h, env) =>
                (object)await h.OnStationStatusAsync(Dec<StationStatusNotification>(crypto, env.Data))));

        endpoints.MapPost("/notification_start_charge_result", ctx =>
            Handle(ctx, crypto, sig, options.VerifySignature, resolveHandler, async (h, env) =>
                (object)await h.OnStartChargeResultAsync(Dec<StartChargeResultNotification>(crypto, env.Data))));

        endpoints.MapPost("/notification_equip_charge_status", ctx =>
            Handle(ctx, crypto, sig, options.VerifySignature, resolveHandler, async (h, env) =>
                (object)await h.OnChargeStatusAsync(Dec<EquipChargeStatusInfo>(crypto, env.Data))));

        endpoints.MapPost("/notification_stop_charge_result", ctx =>
            Handle(ctx, crypto, sig, options.VerifySignature, resolveHandler, async (h, env) =>
                (object)await h.OnStopChargeResultAsync(Dec<StopChargeResultNotification>(crypto, env.Data))));

        endpoints.MapPost("/notification_charge_order_info", ctx =>
            Handle(ctx, crypto, sig, options.VerifySignature, resolveHandler, async (h, env) =>
                (object)await h.OnChargeOrderAsync(Dec<ChargeOrderNotification>(crypto, env.Data))));

        endpoints.MapPost("/notification_parkingLock_status", ctx =>
            Handle(ctx, crypto, sig, options.VerifySignature, resolveHandler, async (h, env) =>
                (object)await h.OnParkingLockStatusAsync(Dec<ParkingLockStatusNotification>(crypto, env.Data))));
    }

    private static async Task Handle(
        HttpContext ctx,
        Cec102Cryptography crypto,
        Cec102Signature sig,
        bool verifySignature,
        Func<HttpContext, ICec102Handler> resolveHandler,
        Func<ICec102Handler, ApiRequest, Task<object>> execute)
    {
        ctx.Response.ContentType = "application/json; charset=utf-8";

        ApiRequest? envelope;
        try { envelope = await ctx.Request.ReadFromJsonAsync<ApiRequest>(); }
        catch { envelope = null; }

        if (envelope is null)
        {
            ctx.Response.StatusCode = 400;
            await ctx.Response.WriteAsJsonAsync(Fail("1", "无效的请求格式"));
            return;
        }

        if (verifySignature && !sig.Verify(envelope.OperatorID, envelope.Data, envelope.TimeStamp, envelope.Seq, envelope.Sig))
        {
            ctx.Response.StatusCode = 401;
            await ctx.Response.WriteAsJsonAsync(Fail("2", "签名验证失败"));
            return;
        }

        try
        {
            var handler = resolveHandler(ctx);
            var result = await execute(handler, envelope);
            var resultJson = JsonConvert.SerializeObject(result);
            var encrypted = crypto.Encrypt(resultJson);
            await ctx.Response.WriteAsJsonAsync(new ApiResponse
            {
                Ret = "0", Msg = "成功",
                Data = encrypted,
                Sig = sig.SignResponse("0", "成功", encrypted)
            });
        }
        catch (Exception ex)
        {
            ctx.Response.StatusCode = 500;
            await ctx.Response.WriteAsJsonAsync(Fail("500", ex.Message));
        }
    }

    private static T Dec<T>(Cec102Cryptography crypto, string data) where T : new()
        => JsonConvert.DeserializeObject<T>(crypto.Decrypt(data)) ?? new T();

    private static ApiResponse Fail(string ret, string msg)
        => new() { Ret = ret, Msg = msg };
}
