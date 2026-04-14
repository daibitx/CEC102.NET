using CEC102.Core;
using CEC102.Core.Client;
using CEC102.Core.Server;
using Microsoft.Extensions.DependencyInjection;

namespace CEC102.AspNetCore.Extensions;

/// <summary>
/// 在 ASP.NET DI 容器中注册 CEC102 服务端所需服务。
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// 注册 CEC102 服务端（接收回调通知端点）。
    /// </summary>
    public static Cec102Builder AddCec102(
        this IServiceCollection services,
        Action<Cec102Options> configure)
    {
        var options = new Cec102Options();
        configure(options);
        services.AddSingleton(options);
        return new Cec102Builder(services);
    }

    
    public static IHttpClientBuilder AddCec102Client(
        this IServiceCollection services,
        Action<Cec102ClientOptions> configure)
    {
        var options = new Cec102ClientOptions();
        configure(options);
        services.AddSingleton(options);

        return services
            .AddHttpClient<Cec102Client>()
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(10)
            });
    }
}

/// <summary>
/// CEC102 服务注册构建器，用于链式注册 Handler。
/// </summary>
public class Cec102Builder
{
    private readonly IServiceCollection _services;

    internal Cec102Builder(IServiceCollection services)
    {
        _services = services;
    }

    /// <summary>注册自定义 Handler（Scoped 生命周期，推荐）。</summary>
    public Cec102Builder AddHandler<THandler>()
        where THandler : class, ICec102Handler
    {
        _services.AddScoped<ICec102Handler, THandler>();
        return this;
    }

    /// <summary>注册自定义 Handler（单例实例）。</summary>
    public Cec102Builder AddHandler(ICec102Handler handlerInstance)
    {
        _services.AddSingleton<ICec102Handler>(handlerInstance);
        return this;
    }
}
