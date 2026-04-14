using CEC102.AspNetCore.Internal;
using CEC102.Core;
using CEC102.Core.Server;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace CEC102.Hosting;

public sealed class Cec102Server : IAsyncDisposable
{
    private readonly Cec102Options _options;
    private readonly ICec102Handler _handler;
    private WebApplication? _app;

    public Cec102Server(ICec102Handler handler, Cec102Options options)
    {
        _handler = handler ?? throw new ArgumentNullException(nameof(handler));
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <summary>
    /// 启动 HTTP 服务，监听指定端口。
    /// </summary>
    /// <param name="port">监听端口</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task StartAsync(int port, CancellationToken cancellationToken = default)
    {
        if (_app is not null)
            throw new InvalidOperationException("服务器已在运行");

        var builder = WebApplication.CreateBuilder();

        builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
        builder.Services.AddRouting();
        builder.Services.AddCors(cors =>
            cors.AddPolicy("AllowAll", p =>
                p.AllowAnyMethod().SetIsOriginAllowed(_ => true).AllowAnyHeader().AllowCredentials()));

        _app = builder.Build();

        if (_options.IpWhiteList.Count > 0)
        {
            _app.Use(async (ctx, next) =>
            {
                var remote = ctx.Connection.RemoteIpAddress;
                var allowed = _options.IpWhiteList.Any(ip =>
                    remote?.ToString() == ip ||
                    (IPAddress.TryParse(ip, out var parsed) && parsed.Equals(remote?.MapToIPv4())));

                if (!allowed)
                {
                    ctx.Response.StatusCode = 403;
                    await ctx.Response.WriteAsync("Forbidden");
                    return;
                }
                await next();
            });
        }

        _app.UseRouting();
        _app.UseCors("AllowAll");

        _app.Use(async (ctx, next) =>
        {
            try { await next(); }
            catch (Exception ex)
            {
                ctx.Response.StatusCode = 500;
                ctx.Response.ContentType = "application/json; charset=utf-8";
                await ctx.Response.WriteAsJsonAsync(new { code = 500, message = ex.Message });
            }
        });

        Cec102EndpointMapper.Map(_app, _options, _ => _handler);

        await _app.StartAsync(cancellationToken);
    }

    /// <summary>
    /// 停止服务器。
    /// </summary>
    public async Task StopAsync(CancellationToken cancellationToken = default)
    {
        if (_app is not null)
            await _app.StopAsync(cancellationToken);
    }

    /// <summary>
    /// 释放资源（同时停止服务器）。
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (_app is not null)
        {
            await _app.DisposeAsync();
            _app = null;
        }
    }
}
