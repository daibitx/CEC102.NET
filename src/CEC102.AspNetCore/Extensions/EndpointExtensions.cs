using CEC102.AspNetCore.Internal;
using CEC102.Core;
using CEC102.Core.Server;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace CEC102.AspNetCore.Extensions;


public static class EndpointExtensions
{
    public static IEndpointRouteBuilder MapCec102(this IEndpointRouteBuilder endpoints)
    {
        var sp = endpoints.ServiceProvider;
        var options = sp.GetRequiredService<Cec102Options>();

        var group = endpoints.MapGroup("").AddEndpointFilter(async (ctx, next) =>
        {
            if (options.IpWhiteList.Count > 0)
            {
                var remote = ctx.HttpContext.Connection.RemoteIpAddress;
                var allowed = options.IpWhiteList.Any(ip =>
                    remote?.ToString() == ip ||
                    (IPAddress.TryParse(ip, out var parsed) && parsed.Equals(remote?.MapToIPv4())));

                if (!allowed)
                {
                    ctx.HttpContext.Response.StatusCode = 403;
                    await ctx.HttpContext.Response.WriteAsync("Forbidden");
                    return Results.Empty;
                }
            }
            return await next(ctx);
        });

        Cec102EndpointMapper.Map(
            group,
            options,
            ctx => ctx.RequestServices.GetRequiredService<ICec102Handler>());

        return endpoints;
    }
}
